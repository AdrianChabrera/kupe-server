namespace KupeServer.Api.Features.Trips.Dtos;

public class OccupiedDatesResponseDto
{
    public Guid TripId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public OccupiedDatesResponseDto(Guid tripId, DateOnly startDate, DateOnly endDate)
    {
        TripId = tripId;
        StartDate = startDate;
        EndDate = endDate;
    }
}