using KupeServer.Api.Common.Security;
using KupeServer.Api.Features.Trips.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KupeServer.Api.Features.Trips;

[Authorize]
[Route("api/trips")]
[ApiController]
public class TripsController(TripsService tripsService, ICurrentUser currentUser) : ControllerBase
{

    [HttpPost]
    public async Task<ActionResult<TripDetailResponseDto>> CreateTrip(TripEditCreateRequestDto request, CancellationToken ct)
    {
        var userId = currentUser.Id;
        var tripResponse = await tripsService.CreateTrip(request, userId, ct);
        return StatusCode(StatusCodes.Status201Created,  tripResponse);
    }

    [HttpPut("{tripId:guid}")]
    public async Task<ActionResult<TripDetailResponseDto>> EditTrip(Guid tripId, TripEditCreateRequestDto request, CancellationToken ct, [FromQuery] string? language = null)
    {
        var userId = currentUser.Id;
        var tripResponse = await tripsService.EditTrip(tripId, request, userId, ct, language);
        return StatusCode(StatusCodes.Status200OK, tripResponse);
    }

    [HttpDelete("{tripId:guid}")]
    public async Task<IActionResult> DeleteTrip(Guid tripId, CancellationToken ct)
    {
        var userId = currentUser.Id;
        await tripsService.DeleteTrip(tripId, userId, ct);
        return StatusCode(StatusCodes.Status204NoContent, null);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TripDetailResponseDto>> GetTrip(Guid id, CancellationToken ct, [FromQuery] string? language = null)
    {
        var userId = currentUser.Id;
        var trip = await tripsService.GetTrip(id, userId, ct, language);
        return StatusCode(StatusCodes.Status200OK, trip);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TripSummaryResponseDto>>> ListTrips(CancellationToken ct)
    {
        var userId = currentUser.Id;
        var trips = await tripsService.ListTrips(userId, ct);
        return StatusCode(StatusCodes.Status200OK, trips);
    }

    [HttpGet("{tripId:guid}/destinations")]
    public async Task<ActionResult<IEnumerable<TripDestinationResponseDto>>> ListTripDestinations(Guid tripId, CancellationToken ct, [FromQuery] string? language = null)
    {
        var userId = currentUser.Id;
        var destinations = await tripsService.ListTripDestinations(tripId, userId, ct, language);
        return StatusCode(StatusCodes.Status200OK, destinations);
    }

    [HttpPost("{tripId:guid}/destinations")]
    public async Task<ActionResult<TripDestinationResponseDto>> AddDestination(Guid tripId, TripDestinationAdditionRequestDto request, CancellationToken ct)
    {
        var userId = currentUser.Id;
        var destinationResponse = await tripsService.AddDestination(tripId,request, userId, ct);
        return StatusCode(StatusCodes.Status201Created, destinationResponse);
    }

    [HttpGet("occupied-dates")]
    public async Task<ActionResult<IEnumerable<OccupiedDatesResponseDto>>> GetOccupiedDates(CancellationToken ct)
    {
        var userId = currentUser.Id;
        var occupiedDates = await tripsService.GetOccupiedDates(userId, ct);
        return StatusCode(StatusCodes.Status200OK, occupiedDates);
    }

    [HttpGet("destinations/visited")]
    public async Task<ActionResult<IEnumerable<VisitedDestinationResponseDto>>> GetVisitedDestinations(CancellationToken ct, [FromQuery] string? language = null)
    {
        var userId = currentUser.Id;
        var visitedDestinations = await tripsService.GetVisitedDestinations(userId, ct, language);
        return StatusCode(StatusCodes.Status200OK, visitedDestinations);

    }

    [HttpGet("destinations/{placeId:guid}/visits")]
    public async Task<ActionResult<IEnumerable<DestinationVisitResponseDto>>> GetDestinationVisits(Guid placeId, CancellationToken ct)
    {
        var userId = currentUser.Id;
        var destinationVisits = await tripsService.GetDestinationVisits(placeId, userId, ct);
        return StatusCode(StatusCodes.Status200OK, destinationVisits);
    }
}
