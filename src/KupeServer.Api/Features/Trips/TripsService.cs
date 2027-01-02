using KupeServer.Api.Common.Helpers;
using KupeServer.Api.Data;
using KupeServer.Api.Features.Countries.Entities;
using KupeServer.Api.Features.Trips.Dtos;
using KupeServer.Api.Features.Trips.Entities;
using KupeServer.Api.Features.Trips.Enums;
using KupeServer.Api.Features.Trips.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace KupeServer.Api.Features.Trips;

public class TripsService(AppDbContext context, TimeProvider timeProvider)
{
    internal async Task<TripDetailResponseDto> CreateTrip(TripEditCreateRequestDto request, Guid userId, CancellationToken ct)
    {
        await using var tx = await context.Database.BeginTransactionAsync(ct);
        await AcquireUserLockAsync(userId, ct);

        var owner = new Companion
        {
            UserId = userId,
            Role = CompanionRole.Owner
        };

        var trip = new Trip
        {
            Name = request.Name,
            Description = request.Description,
            Visibility = request.Visibility ?? TripVisibility.Private,
        };

        trip.Companions.Add(owner);

        if (request.Destinations is not null)
        {
            await ApplyDestinations(trip, request.Destinations, userId, ct);
        }

        context.Trips.Add(trip);
        await context.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return await GetTrip(trip.Id, userId, ct);
    }

    internal async Task<TripDetailResponseDto> EditTrip(Guid tripId, TripEditCreateRequestDto request, Guid userId, CancellationToken ct, string? language = null)
    {
        await using var tx = await context.Database.BeginTransactionAsync(ct);
        await AcquireUserLockAsync(userId, ct);

        var trip = await FindTripEntity(tripId, userId, ct, track: true);

        CheckIfUserIsOwnerOfTrip(trip, userId);

        trip.Name = request.Name;
        trip.Description = request.Description;
        trip.Visibility = request.Visibility ?? trip.Visibility;
        context.Entry(trip).Property(t => t.UpdatedAt).IsModified = true;

        if (request.Destinations is not null)
        {
            await ApplyDestinations(trip, request.Destinations, userId, ct);
        }

        await context.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        context.ChangeTracker.Clear();

        return await GetTrip(tripId, userId, ct, language);
    }

    private async Task ApplyDestinations(Trip trip, IEnumerable<TripDestinationEditRequestDto> requested, Guid userId, CancellationToken ct)
    {
        var incoming = requested.OrderBy(d => d.StartDate).ThenBy(d => d.EndDate).ToList();

        foreach (var destinationRequest in incoming)
        {
            CheckIfDestinationDatesAreOneAfterAnother(destinationRequest);
        }

        CheckIfRequestHasDuplicatedDestinations(incoming);
        await CheckIfAnyIncomingPlaceDoesNotExist(incoming, ct);
        CheckDestinationsContinuity(incoming);
        await CheckIfDestinationDatesOverlapWithExistingTrips(trip.Id, incoming, userId, ct);

        var normalized = FuseConsecutiveDestinationsWithSamePlaces(incoming);

        SyncTripDestinations(trip, normalized);
    }

    private void SyncTripDestinations(Trip trip, IReadOnlyList<TripDestinationEditRequestDto> normalized)
    {
        var keepIds = normalized
            .Where(d => d.DestinationId.HasValue)
            .Select(d => d.DestinationId!.Value)
            .ToHashSet();

        var toRemove = trip.Destinations
            .Where(d => !keepIds.Contains(d.Id))
            .ToList();

        context.TripDestinations.RemoveRange(toRemove);
        foreach (TripDestination removed in toRemove)
        {
            trip.Destinations.Remove(removed);
        }

        foreach (TripDestinationEditRequestDto destinationRequest in normalized)
        {
            if (destinationRequest.DestinationId.HasValue)
            {
                var existing = trip.Destinations.FirstOrDefault(d => d.Id == destinationRequest.DestinationId.Value)
                    ?? throw new KeyNotFoundException($"Destination with id {destinationRequest.DestinationId} not found in trip {trip.Id}");

                existing.PlaceId = destinationRequest.PlaceId;
                existing.StartDate = destinationRequest.StartDate;
                existing.EndDate = destinationRequest.EndDate;
            }
            else
            {
                trip.Destinations.Add(new TripDestination
                {
                    TripId = trip.Id,
                    PlaceId = destinationRequest.PlaceId,
                    StartDate = destinationRequest.StartDate,
                    EndDate = destinationRequest.EndDate
                });
            }
        }
    }

    internal static List<TripDestinationEditRequestDto> FuseConsecutiveDestinationsWithSamePlaces(IEnumerable<TripDestinationEditRequestDto> incoming)
    {
        var merged = new List<TripDestinationEditRequestDto>();

        foreach (TripDestinationEditRequestDto destination in incoming)
        {
            if (merged.Count > 0 && merged[^1].PlaceId == destination.PlaceId)
            {
                var last = merged[^1];
                merged[^1] = new TripDestinationEditRequestDto
                {
                    DestinationId = last.DestinationId ?? destination.DestinationId,
                    PlaceId = last.PlaceId,
                    StartDate = last.StartDate,
                    EndDate = last.EndDate >= destination.EndDate ? last.EndDate : destination.EndDate
                };
            }
            else
            {
                merged.Add(destination);
            }
        }

        return merged;
    }

    internal async Task DeleteTrip(Guid tripId, Guid userId, CancellationToken ct)
    {
        var trip = await FindTripEntity(tripId, userId, ct, track: true);

        CheckIfUserIsOwnerOfTrip(trip, userId);

        context.Trips.Remove(trip);
        await context.SaveChangesAsync(ct);
    }

    internal async Task<TripDestinationResponseDto> AddDestination(Guid tripId, TripDestinationAdditionRequestDto request, Guid userId, CancellationToken ct)
    {
        await using var tx = await context.Database.BeginTransactionAsync(ct);
        await AcquireUserLockAsync(userId, ct);

        var trip = await FindTripEntity(tripId, userId, ct, track: true);

        CheckIfUserIsOwnerOfTrip(trip, userId);

        var requested = trip.Destinations
            .Select(d => new TripDestinationEditRequestDto
            {
                DestinationId = d.Id,
                PlaceId = d.PlaceId,
                StartDate = d.StartDate,
                EndDate = d.EndDate
            })
            .Append(new TripDestinationEditRequestDto
            {
                PlaceId = request.PlaceId,
                StartDate = request.StartDate,
                EndDate = request.EndDate
            })
            .ToList();

        await ApplyDestinations(trip, requested, userId, ct);
        context.Entry(trip).Property(t => t.UpdatedAt).IsModified = true;

        await context.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        var resultId = trip.Destinations
            .First(d => d.PlaceId == request.PlaceId
                     && d.StartDate <= request.StartDate
                     && d.EndDate >= request.EndDate)
            .Id;

        var saved = await context.TripDestinations.AsNoTracking()
            .Include(d => d.Place).ThenInclude(p => p.Country)
            .Include(d => d.Place).ThenInclude(p => p.Names)
            .FirstAsync(d => d.Id == resultId, ct);

        return new TripDestinationResponseDto(saved);
    }

    private async Task<Trip> FindTripEntity(Guid id, Guid userId, CancellationToken ct, string? language = null, bool track = false)
    {
        var lang = TranslationHelper.NormalizeLanguage(language);

        IQueryable<Trip> query = track ? context.Trips : context.Trips.AsNoTracking();

        query = query
            .AsSplitQuery()
            .Include(t => t.Destinations)
            .ThenInclude(td => td.Place)
            .ThenInclude(p => p.Country)
            .Include(t => t.Companions);

        if (lang is not null)
        {
            query = query
                .Include(t => t.Destinations)
                .ThenInclude(td => td.Place)
                .ThenInclude(p => p.Names.Where(n => n.Language == lang));
        }

        var trip = await query.FirstOrDefaultAsync(t => t.Id == id, ct);

        if (trip is null)
        {
            throw new KeyNotFoundException($"Trip with id {id} not found");
        }

        return trip;
    }

    internal async Task<TripDetailResponseDto> GetTrip(Guid id, Guid userId, CancellationToken ct, string? language = null)
    {
        var trip = await FindTripEntity(id, userId, ct, language);

        CheckIfUserIsCompanionOfTrip(trip, userId);
        
        return new TripDetailResponseDto(trip);
    }

    internal async Task<IEnumerable<TripSummaryResponseDto>> ListTrips(Guid userId, CancellationToken ct)
    {
        var trips = await FindTripEntitiesByUser(userId, ct);
        return trips.Select(t => new TripSummaryResponseDto(t));
    }

    internal IQueryable<Trip> UserTrips(Guid userId)
    {        
        var trips = context.Trips
            .AsNoTracking()
            .Include(t => t.Destinations)
                .ThenInclude(td => td.Place)
                    .ThenInclude(p => p.Country)
            .Include(t => t.Companions)
            .OrderByDescending(t => t.Destinations.Min(td => td.StartDate))
            .Where(t => t.Companions.Any(c => c.UserId == userId));

        return trips;
    }

    private async Task<List<Trip>> FindTripEntitiesByUser(Guid userId, CancellationToken ct) =>
        await UserTrips(userId).ToListAsync(ct);

    internal async Task<IEnumerable<TripDestinationResponseDto>> ListTripDestinations(Guid tripId, Guid userId, CancellationToken ct, string? language = null)
    {
        var tripDestinations = await FindTripDestinationEntitiesByUserAndTrip(userId, tripId, ct, language);
        return tripDestinations.Select(td => new TripDestinationResponseDto(td));
    }

    private async Task<List<TripDestination>> FindTripDestinationEntitiesByUser(Guid userId, CancellationToken ct, string? language = null)
    {
        var query = BuildTripDestinationEntitiesQuery(userId, language);
        return await query.ToListAsync(ct);
    }

    private async Task<List<TripDestination>> FindTripDestinationEntitiesByUserAndTrip(Guid userId, Guid tripId, CancellationToken ct, string? language = null)
    {
        var query = BuildTripDestinationEntitiesQuery(userId, language);
        query = query.Where(td => td.TripId == tripId)
            .OrderBy(td => td.StartDate).ThenBy(td => td.EndDate);

        return await query.ToListAsync(ct);
    }

    private async Task<List<TripDestination>> FindTripDestinationEntitiesByUserAndPlace(Guid userId, Guid placeId, CancellationToken ct, string? language = null)
    {
        var query = BuildTripDestinationEntitiesQuery(userId, language);
        query = query.Where(td => td.PlaceId == placeId)
             .OrderBy(td => td.StartDate).ThenBy(td => td.EndDate);

        return await query.ToListAsync(ct);
    }

    private IQueryable<TripDestination> BuildTripDestinationEntitiesQuery(
        Guid userId, string? language = null)
    {
        var lang = TranslationHelper.NormalizeLanguage(language);

        var query = context.TripDestinations
            .AsNoTracking()
            .AsSplitQuery()
            .Include(td => td.Place)
            .ThenInclude(p => p.Country)
            .Include(td => td.Trip)
            .ThenInclude(t => t.Companions)
            .Where(td => td.Trip.Companions.Any(c => c.UserId == userId));

        if (lang is not null)
        {
            query = query
                .Include(td => td.Place)
                .ThenInclude(p => p.Names.Where(n => n.Language == lang));
        }

        return query;
    }

    internal async Task<IEnumerable<OccupiedDatesResponseDto>> GetOccupiedDates(Guid userId, CancellationToken ct)
    {
        var trips = await context.Trips.AsNoTracking()
            .Include(t => t.Destinations)
            .Where(t => t.Companions.Any(c => c.UserId == userId))
            .ToListAsync(ct);

        return trips
            .Where(t => t.StartDate != null && t.EndDate != null)
            .Select(t =>
                {
                    var startDate = t.StartDate!.Value;
                    var endDate = t.EndDate!.Value;
                    return new OccupiedDatesResponseDto(t.Id, startDate, endDate);
                });
    }

    internal async Task<IEnumerable<VisitedDestinationResponseDto>> GetVisitedDestinations(Guid userId, CancellationToken ct, string? language = null)
    {
        var destinations = await FindTripDestinationEntitiesByUser(userId, ct, language);

        return destinations
            .GroupBy(td => td.PlaceId)
            .Select(g => new VisitedDestinationResponseDto(
                g.First(),
                DatesHelper.GetDestinationStatus(g.First(), timeProvider)
            ));
    }

    internal async Task<List<string>> FindVisitedCountriesIso2Codes(Guid userId, CancellationToken ct)
    {
        var iso2Codes = await UserTrips(userId)
            .SelectMany(t => t.Destinations)
                .Where(d => d.StartDate <= timeProvider.Today())
            .Select(d => d.Place.Country.Iso2)
            .Distinct()
            .OrderBy(iso2 => iso2)
            .ToListAsync(ct);

        return iso2Codes;
    }

    internal async Task<IEnumerable<DestinationVisitResponseDto>> GetDestinationVisits(Guid placeId, Guid userId, CancellationToken ct)
    {
        var destinations = await FindTripDestinationEntitiesByUserAndPlace(userId, placeId, ct, null);

        return destinations.Select(td => new DestinationVisitResponseDto(
            td, DatesHelper.GetDestinationStatus(td, timeProvider)));
    }

    internal Task<List<VisitedStampData>> FindVisitedStampData(
        Guid userId, IQueryable<PlaceName> placeNames, CancellationToken ct)
    {
        var today = timeProvider.Today();

        return UserTrips(userId)
            .SelectMany(t => t.Destinations)
            .Where(d => d.StartDate <= today)
            .OrderBy(d => d.StartDate)
            .Select(d => new VisitedStampData(
                d.Id,
                d.PlaceId,
                d.Place.Country.Iso2,
                placeNames
                    .Where(pn => pn.PlaceId == d.PlaceId)
                    .Select(pn => pn.Name)
                    .FirstOrDefault() ?? d.Place.Name,
                d.StartDate,
                d.EndDate))
            .ToListAsync(ct);
    }

    internal async Task RemoveUserFromAllTrips(Guid userId, CancellationToken ct)
    {
        await AcquireUserLockAsync(userId, ct);

        await context.Trips
            .Where(t => t.Companions.Any(c => c.UserId == userId && c.Role == CompanionRole.Owner))
            .ExecuteDeleteAsync(ct);

        await context.Companions
            .Where(c => c.UserId == userId)
            .ExecuteDeleteAsync(ct);
    }

    private static void CheckIfDestinationDatesAreOneAfterAnother(ITripDestinationRequestDto request)
    {
        if (request.StartDate > request.EndDate)
        {
            throw new InvalidDestinationDatesException($"Destination start date {request.StartDate} cannot be after end date {request.EndDate}");
        }
    }

    internal static void CheckDestinationsContinuity(IReadOnlyList<ITripDestinationRequestDto> destinations)
    {
        for (int i = 1; i < destinations.Count; i++)
        {
            var prev = destinations[i - 1];
            var curr = destinations[i];

            bool isContiguous = curr.StartDate == prev.EndDate || curr.StartDate == prev.EndDate.AddDays(1);
            if (!isContiguous)
            {
                throw new InvalidDestinationDatesException(
                    $"Destination dates {curr.StartDate} - {curr.EndDate} must be contiguous to {prev.StartDate} - {prev.EndDate}");
            }
        }
    }

    private async Task CheckIfDestinationDatesOverlapWithExistingTrips(Guid tripId, IReadOnlyCollection<ITripDestinationRequestDto> destinations, Guid userId, CancellationToken ct)
    {
        if (destinations.Count == 0) return;

        var minStart = destinations.Min(d => d.StartDate);
        var maxEnd = destinations.Max(d => d.EndDate);

        var hasOverlap = await context.Trips.AsNoTracking()
            .Where(t => t.Id != tripId && t.Companions.Any(c => c.UserId == userId))
            .AnyAsync(t => t.Destinations.Any(td =>
                minStart <= td.EndDate && maxEnd >= td.StartDate
            ), ct);

        if (hasOverlap)
        {
            throw new OverlappingTripDatesException($"The trip dates {minStart} - {maxEnd} overlap with existing trips for this user");
        }
    }

    private static void CheckIfUserIsCompanionOfTrip(Trip trip, Guid userId)
    {
        if (trip.Companions.All(c => c.UserId != userId))
        {
            throw new KeyNotFoundException($"Trip with id {trip.Id} not found");
        }
    }

    private static void CheckIfUserIsOwnerOfTrip(Trip trip, Guid userId)
    {
        if (trip.Companions.All(c => c.UserId != userId || c.Role != CompanionRole.Owner))
        {
            throw new KeyNotFoundException($"Trip with id {trip.Id} not found");
        }
    }

    private async Task CheckIfAnyIncomingPlaceDoesNotExist(IEnumerable<ITripDestinationRequestDto> incoming, CancellationToken ct)
    {
        var placeIds = incoming.Select(d => d.PlaceId).Distinct().ToList();
        var existingPlaceIds = await context.Places.AsNoTracking()
            .Where(p => placeIds.Contains(p.Id))
            .Select(p => p.Id)
            .ToListAsync(ct);

        if (existingPlaceIds.Count != placeIds.Count)
        {
            var missing = placeIds.Except(existingPlaceIds).First();
            throw new KeyNotFoundException($"Place with id {missing} not found");
        }
    }

    private static void CheckIfRequestHasDuplicatedDestinations(IEnumerable<TripDestinationEditRequestDto> incoming)
    {
        var ids = incoming
            .Where(d => d.DestinationId.HasValue)
            .Select(d => d.DestinationId!.Value)
            .ToList();

        if (ids.Count != ids.Distinct().Count())
        {
            throw new DuplicatedDestinationsInRequestException("The same destination id appears more than once in the request.");
        }
    }

    private Task AcquireUserLockAsync(Guid userId, CancellationToken ct) =>
        context.Database.ExecuteSqlRawAsync(
            "SELECT pg_advisory_xact_lock(hashtextextended({0}, 0))",
            new object[] { userId.ToString() },
            ct);
}