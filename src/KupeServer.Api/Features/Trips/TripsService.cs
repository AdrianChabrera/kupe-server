using KupeServer.Api.Common.Helpers;
using KupeServer.Api.Data;
using KupeServer.Api.Features.Countries;
using KupeServer.Api.Features.Trips.Dtos;
using KupeServer.Api.Features.Trips.Entities;
using KupeServer.Api.Features.Trips.Enums;
using KupeServer.Api.Features.Trips.Exceptions; 
using Microsoft.EntityFrameworkCore;

namespace KupeServer.Api.Features.Trips;

public class TripsService(AppDbContext context, CountriesService countriesService)
{
    internal async Task<TripCreationResponseDto> CreateTrip(TripCreationRequestDto request, Guid userId, CancellationToken ct)
    {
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

        context.Trips.Add(trip);
        await context.SaveChangesAsync(ct);

        return new TripCreationResponseDto(trip);
    }

    private async Task<Trip> FindTripEntity(Guid id, Guid userId, CancellationToken ct, string? language = null)
    {
        var lang = TranslationHelper.NormalizeLanguage(language);

        IQueryable<Trip> query = context.Trips
            .AsNoTracking()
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

        if (trip.Companions.All(c => c.UserId != userId))
        {
            throw new UnauthorizedAccessException($"User {userId} is not a companion of trip {id}");
        }

        return trip;
    }

    internal async Task<TripDetailResponseDto> GetTrip(Guid id, Guid userId, CancellationToken ct, string? language = null)
    {
        var trip = await FindTripEntity(id, userId, ct, language);
        
        return new TripDetailResponseDto(trip);
    }

    internal async Task<TripDestinationAdditionResponseDto> AddDestination(TripDestinationAdditionRequestDto request, Guid userId, CancellationToken ct)
    {
        var trip = await FindTripEntity(request.TripId, userId, ct);

        if (trip.Destinations.Count > 0)
        {
            CheckIfDestinationDatesAreValid(request, trip.StartDate!.Value, trip.EndDate!.Value);
        }
        await CheckIfDestinationDatesOverlapWithExistingTrips(request, userId, ct);

        var place = await countriesService.FindPlaceEntity(request.PlaceId, ct);

        var tripDestination = new TripDestination
        {
            TripId = request.TripId,
            PlaceId = request.PlaceId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
        };
        
        context.TripDestinations.Add(tripDestination);
        trip.Destinations.Add(tripDestination);
        await context.SaveChangesAsync(ct);

        return new TripDestinationAdditionResponseDto(tripDestination);
    }

    private static void CheckIfDestinationDatesAreValid(TripDestinationAdditionRequestDto request, DateOnly tripCurrentStartDate, DateOnly tripCurrentEndDate)
    {
        if (request.StartDate > request.EndDate)
        {
            throw new InvalidDestinationDatesException($"Destination start date {request.StartDate} cannot be after end date {request.EndDate}");
        }
        if (!(request.StartDate == tripCurrentEndDate.AddDays(1) || 
                request.StartDate == tripCurrentEndDate ||
                request.EndDate == tripCurrentStartDate.AddDays(-1) ||
                request.EndDate == tripCurrentStartDate
        ))
        {
            throw new InvalidDestinationDatesException($"New destinations dates must be next to the current trip dates: {tripCurrentStartDate} - {tripCurrentEndDate}");
        }
    }

    private async Task CheckIfDestinationDatesOverlapWithExistingTrips(TripDestinationAdditionRequestDto request, Guid userId, CancellationToken ct)
    {
        var overlappingTrips = await context.Trips.AsNoTracking()
            .Include(t => t.Destinations)
            .Where(t => t.Companions.Any(c => c.UserId == userId))
            .Where(t => t.Id != request.TripId)
            .Where(t => t.Destinations.Any(td =>
                (request.StartDate >= td.StartDate && request.StartDate <= td.EndDate) ||
                (request.EndDate >= td.StartDate && request.EndDate <= td.EndDate) ||
                (request.StartDate <= td.StartDate && request.EndDate >= td.EndDate)
            ))
            .ToListAsync(ct);

        if (overlappingTrips.Count != 0)
        {
            throw new OverlappingTripDatesException($"The destination dates {request.StartDate} - {request.EndDate} overlap with existing trips for this user");
        }
    }

    internal async Task<IEnumerable<TripSummaryResponseDto>> ListTrips(Guid userId, CancellationToken ct)
    {
        var trips = await FindTripEntities(userId, ct);
        return trips.Select(t => new TripSummaryResponseDto(t));
    }

    private async Task<IEnumerable<Trip>> FindTripEntities(Guid userId, CancellationToken ct)
    {
        var trips = await context.Trips.AsNoTracking()
            .OrderByDescending(t => t.Destinations.Min(td => td.StartDate))
            .Include(t => t.Destinations)
            .ThenInclude(td => td.Place)
            .ThenInclude(p => p.Country)
            .Include(t => t.Companions)
            .Where(t => t.Companions.Any(c => c.UserId == userId))
            .ToListAsync(ct);
        return trips;
    }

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
                DatesHelper.GetDestinationStatus(g.First())
            ));
    }

    internal async Task<IEnumerable<DestinationVisitResponseDto>> GetDestinationVisits(Guid placeId, Guid userId, CancellationToken ct)
    {
        var destinations = await FindTripDestinationEntitiesByUserAndPlace(userId, placeId, ct, null);

        return destinations.Select(td => new DestinationVisitResponseDto(td));
    }
}