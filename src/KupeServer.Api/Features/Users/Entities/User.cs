using KupeServer.Api.Common.Entities;
using KupeServer.Api.Features.Auth.Entities;
using KupeServer.Api.Features.Countries.Entities;
using KupeServer.Api.Features.Users.Enums;

namespace KupeServer.Api.Features.Users.Entities;

public class User : IAuditable
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Username { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PasswordHash { get; set; }
    public UserRole Role { get; set; } = UserRole.User;
    public string? RefreshTokenHash { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Guid? CountryId { get; set; }
    public Country? Country { get; set; }
    public string? TravelStyleCode { get; set; }
    public TravelStyle? TravelStyle { get; set; }
    public ICollection<UserLanguage> Languages { get; set; } = [];
    public ICollection<UserTravelInterest> TravelInterests { get; set; } = [];
    public ICollection<ExternalIdentity> ExternalIdentities { get; set; } = [];
}