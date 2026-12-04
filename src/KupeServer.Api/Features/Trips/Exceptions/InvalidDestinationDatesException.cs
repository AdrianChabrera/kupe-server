using KupeServer.Api.Common.Exceptions;

namespace KupeServer.Api.Features.Trips.Exceptions;

public class InvalidDestinationDatesException : DomainException
{
    public InvalidDestinationDatesException(string message)
        : base(message, "INVALID_DESTINATION_DATES") { }
}