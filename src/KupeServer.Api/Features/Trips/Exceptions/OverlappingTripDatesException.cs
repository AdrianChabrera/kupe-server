using KupeServer.Api.Common.Exceptions;

namespace KupeServer.Api.Features.Trips.Exceptions;

public class OverlappingTripDatesException : DomainException
{
    public OverlappingTripDatesException(string message)
        : base(message, "DESTINATION_DATES_OVERLAP") { }
}