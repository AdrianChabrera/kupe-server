using KupeServer.Api.Features.Trips.Enums;

namespace KupeServer.Api.Features.Trips.Entities;

    public class Trip
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public TripVisibility Visibility { get; set; } = TripVisibility.Private;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        
        public ICollection<Companion> Companions { get; set; } = new List<Companion>();
        public ICollection<TripDestination> Destinations { get; set; } = new List<TripDestination>();
    }