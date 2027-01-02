using KupeServer.Api.Common.Entities;
using KupeServer.Api.Features.Trips.Enums;
using KupeServer.Api.Features.Users.Entities;

namespace KupeServer.Api.Features.Trips.Entities;

public class Companion : IAuditable
{
    public Guid Id { get; set; }
    public CompanionRole Role { get; set; } = CompanionRole.Viewer;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Guid TripId { get; set; }
    public Guid UserId { get; set; }


    public Trip Trip { get; set; } = null!;
    public User User { get; set; } = null!;
}