using KupeServer.Api.Features.Trips.Entities;
using KupeServer.Api.Features.Trips.Enums;

public class DatesHelper
{
    public static DestinationStatus GetDestinationStatus(TripDestination destination) =>
        destination.StartDate <= DateOnly.FromDateTime(DateTime.UtcNow) ? DestinationStatus.Visited : DestinationStatus.Upcoming;
}