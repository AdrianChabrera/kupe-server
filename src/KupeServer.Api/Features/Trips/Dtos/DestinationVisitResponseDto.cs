using KupeServer.Api.Features.Trips.Entities;
using KupeServer.Api.Features.Trips.Enums;

namespace KupeServer.Api.Features.Trips.Dtos;

public class DestinationVisitResponseDto
{
    public Guid DestinationId { get; set; }
    public Guid TripId { get; set; }
    public string TripName { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public DestinationStatus Status { get; set; }

    public DestinationVisitResponseDto(TripDestination destination)
    {
        DestinationId = destination.Id;
        TripId = destination.TripId;
        TripName = destination.Trip.Name;
        StartDate = destination.StartDate;
        EndDate = destination.EndDate;
        Status = DatesHelper.GetDestinationStatus(destination);
    }
}