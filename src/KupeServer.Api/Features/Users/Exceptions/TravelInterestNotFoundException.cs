using KupeServer.Api.Common.Exceptions;

namespace KupeServer.Api.Features.Users.Exceptions;

public class TravelInterestNotFoundException : DomainException
{
    public TravelInterestNotFoundException(List<string> codes)
        : base($"Travel interests '{string.Join(", ", codes)}' do not exist.", "TRAVEL_INTEREST_NOT_FOUND") { }
}