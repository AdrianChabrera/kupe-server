using KupeServer.Api.Data;
using KupeServer.Api.Features.Countries;
using KupeServer.Api.Features.Trips.Dtos;
using KupeServer.Api.Features.Trips.Entities;
using KupeServer.Api.Features.Trips.Enums;
using Microsoft.EntityFrameworkCore;

namespace KupeServer.Api.Features.Trips;

public class TripsService(AppDbContext context, CountriesService countriesService)
{
    internal async Task<TripResponseDto> CreateTrip(TripRequestDto request, Guid userId, CancellationToken ct)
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

        return new TripResponseDto(trip);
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

    internal async Task<TripResponseDto?> GetTrip(Guid id, Guid userId, CancellationToken ct)
    {
        var trip = await FindTripEntity(id, userId, ct);
        
        return new TripResponseDto(trip);
    }

    internal async Task<TripDestinationResponseDto> AddDestination(Guid tripId, Guid placeId, Guid userId, CancellationToken ct)
    {
        var trip = await FindTripEntity(tripId, userId, ct);

        var place = await countriesService.FindPlaceEntity(placeId, ct);

        var tripDestination = new TripDestination
        {
            TripId = tripId,
            PlaceId = placeId
        };

        trip.Destinations.Add(tripDestination);
        await context.SaveChangesAsync(ct);

        return new TripDestinationResponseDto(tripDestination);
    }
}