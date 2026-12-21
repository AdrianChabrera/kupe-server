using KupeServer.Api.Features.Users.Entities;

namespace KupeServer.Api.Features.Users.Dtos;

public class ProfileInfoDto
{
    public string Username { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public DateOnly MemberSince { get; set; }
    public string? CountryCode { get; set; }
    public string? TravelStyleCode { get; set; }
    public ICollection<string> LanguagesCodes { get; set; } = [];
    public ICollection<string> TravelInterestsCodes { get; set; } = [];

    public ProfileInfoDto(User user)
    {
        Username = user.Username;
        Bio = user.Bio;
        MemberSince = DateOnly.FromDateTime(user.CreatedAt);
        CountryCode = user.Country?.Iso2;
        TravelStyleCode = user.TravelStyle?.Code;
        LanguagesCodes = user.Languages.OrderBy(l => l.Position).Select(l => l.Language.Code).ToList();
        TravelInterestsCodes = user.TravelInterests.Select(t => t.TravelInterestCode).ToList();
    }
}
