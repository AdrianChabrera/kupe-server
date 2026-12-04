using KupeServer.Api.Data;
using KupeServer.Api.Features.Countries;
using KupeServer.Api.Features.Trips.Dtos;
using KupeServer.Api.Features.Trips.Entities;
using KupeServer.Api.Features.Trips.Enums;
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

    private async Task<Trip> FindTripEntity(Guid id, Guid userId, CancellationToken ct)
    {
        var trip = await context.Trips.AsNoTracking()
            .Include(t => t.Destinations)
            .ThenInclude(td => td.Place)
            .ThenInclude(p => p.Country)
            .Include(t => t.Companions)
            .FirstOrDefaultAsync(t => t.Id == id, ct);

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

    internal async Task<TripDetailResponseDto> GetTrip(Guid id, Guid userId, CancellationToken ct)
    {
        var trip = await FindTripEntity(id, userId, ct);
        
        return new TripDetailResponseDto(trip);
    }

    internal async Task<TripDestinationAdditionResponseDto> AddDestination(TripDestinationAdditionRequestDto request, Guid userId, CancellationToken ct)
    {
        var trip = await FindTripEntity(request.TripId, userId, ct);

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

    internal async Task<IEnumerable<TripDestinationResponseDto>> ListTripDestinations(Guid? tripId, Guid userId, CancellationToken ct)
    {
        var tripDestinations = await FindTripDestinationEntities(tripId, userId, ct);
        return tripDestinations.Select(td => new TripDestinationResponseDto(td));
    }

    private async Task<IEnumerable<TripDestination>> FindTripDestinationEntities(Guid? tripId, Guid userId, CancellationToken ct)
    {
        var tripDestinationsQuery = context.TripDestinations.AsNoTracking()
            .Include(td => td.Place)
            .ThenInclude(p => p.Country)
            .Include(td => td.Trip)
            .ThenInclude(t => t.Companions)
            .Where(td => td.Trip.Companions.Any(c => c.UserId == userId));

        if (tripId.HasValue)
        {
            tripDestinationsQuery = tripDestinationsQuery.Where(td => td.TripId == tripId.Value);
        }

        var tripDestinations = await tripDestinationsQuery.ToListAsync(ct);
        return tripDestinations;
    }
}