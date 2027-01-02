using KupeServer.Api.Common.Entities;
using KupeServer.Api.Features.Countries.Entities;

namespace KupeServer.Api.Features.Trips.Entities;

public class TripDestination : IAuditable
{
    public Guid Id { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Guid TripId { get; set; }
    public Guid PlaceId { get; set; }

    public Trip Trip { get; set; } = null!;
    public Place Place { get; set; } = null!;
}