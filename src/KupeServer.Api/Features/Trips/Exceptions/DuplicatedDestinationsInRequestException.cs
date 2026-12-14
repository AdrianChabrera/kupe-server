using KupeServer.Api.Common.Exceptions;

namespace KupeServer.Api.Features.Trips.Exceptions;

public class DuplicatedDestinationsInRequestException : DomainException
{
    public DuplicatedDestinationsInRequestException(string message)
        : base(message, "DUPLICATED_DESTINATIONS_IN_REQUEST") { }
}