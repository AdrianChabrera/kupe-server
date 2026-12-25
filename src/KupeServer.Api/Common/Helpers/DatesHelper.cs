using KupeServer.Api.Features.Trips.Entities;
using KupeServer.Api.Features.Trips.Enums;

namespace KupeServer.Api.Common.Helpers;

public static class DatesHelper
{
    public static DateOnly Today(this TimeProvider timeProvider) =>
        DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);

    public static DestinationStatus GetDestinationStatus(TripDestination destination, TimeProvider timeProvider) =>
        destination.StartDate <= DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime) ? DestinationStatus.Visited : DestinationStatus.Upcoming;
}