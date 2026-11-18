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

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TripResponseDto>> GetTrip(Guid id, CancellationToken ct)
    {
        var userId = currentUser.Id;
        var trip = await tripsService.GetTrip(id, userId, ct);
        return Ok(trip);
    }

    [HttpPost]
    public async Task<ActionResult<TripResponseDto>> CreateTrip(TripRequestDto request, CancellationToken ct)
    {
        var userId = currentUser.Id;
        var tripResponse = await tripsService.CreateTrip(request, userId, ct);
        return CreatedAtAction(nameof(GetTrip), new { id = tripResponse.Id }, tripResponse);
    }

    [HttpPost("{tripId:guid}/destinations/{destinationId:guid}")]
    public async Task<ActionResult<TripDestinationResponseDto>> AddDestination(Guid tripId, Guid destinationId, CancellationToken ct)
    {
        var userId = currentUser.Id;
        var destinationResponse = await tripsService.AddDestination(tripId, destinationId, userId, ct);
        return CreatedAtAction(nameof(GetTrip), new { id = tripId }, destinationResponse);
    }
}
