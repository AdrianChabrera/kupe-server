using KupeServer.Api.Common.Entities;
using KupeServer.Api.Features.Trips.Enums;

namespace KupeServer.Api.Features.Trips.Entities;

    public class Trip  : IAuditable
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public TripVisibility Visibility { get; set; } = TripVisibility.Private;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        
        public ICollection<Companion> Companions { get; set; } = new List<Companion>();
        public ICollection<TripDestination> Destinations { get; set; } = new List<TripDestination>();

        public DateOnly? StartDate => Destinations.Count > 0 ? Destinations.Min(d => d.StartDate) : null;
        public DateOnly? EndDate => Destinations.Count > 0 ? Destinations.Max(d => d.EndDate) : null;
    }