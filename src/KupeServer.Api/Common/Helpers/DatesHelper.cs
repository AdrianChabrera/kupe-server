using KupeServer.Api.Features.Trips.Entities;
using KupeServer.Api.Features.Trips.Enums;

namespace KupeServer.Api.Common.Helpers;

public static class DatesHelper
{
    public static DateOnly Today(this TimeProvider timeProvider) =>
        DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);

    public static DestinationStatus GetDestinationStatus(TripDestination destination, TimeProvider timeProvider) =>
        destination.StartDate <= DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime) ? DestinationStatus.Visited : DestinationStatus.Upcoming;

    public static int GetMajorityYearFromRange(DateOnly firstDate, DateOnly secondDate)
    {
        var (startDate, endDate) = firstDate <= secondDate
            ? (firstDate, secondDate)
            : (secondDate, firstDate);

        var majorityYear = startDate.Year;
        var maxDays = 0;

        for (var year = startDate.Year; year <= endDate.Year; year++)
        {
            var from = year == startDate.Year ? startDate : new DateOnly(year, 1, 1);
            var to = year == endDate.Year ? endDate : new DateOnly(year, 12, 31);
            var days = to.DayNumber - from.DayNumber + 1;

            if (days > maxDays)
            {
                maxDays = days;
                majorityYear = year;
            }
        }

        return majorityYear;
    }
}