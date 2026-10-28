using KupeServer.Api.Common.Exceptions;

namespace KupeServer.Api.Features.Users.Exceptions;

public class TravelStyleNotFoundException : DomainException
{
    public TravelStyleNotFoundException(string code)
        : base($"Travel style '{code}' does not exist.", "TRAVEL_STYLE_NOT_FOUND") { }
}