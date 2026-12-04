using KupeServer.Api.Features.Trips.Entities;
using KupeServer.Api.Features.Trips.Enums;

namespace KupeServer.Api.Features.Trips.Dtos;

public class TripSummaryResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public TripVisibility? Visibility { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int DestinationsCount { get; set; } = 0;
    public List<string>? CountryCodes { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public int DaysCount => StartDate.HasValue && EndDate.HasValue ? (EndDate.Value - StartDate.Value).Days + 1 : 0;

    public TripSummaryResponseDto(Trip trip)
    {
        Id = trip.Id;
        Name = trip.Name;
        Visibility = trip.Visibility;
        if (trip.Destinations != null && trip.Destinations.Count != 0)
        {
            StartDate = trip.Destinations.Min(d => d.StartDate.ToDateTime(TimeOnly.MinValue));
            EndDate = trip.Destinations.Max(d => d.EndDate.ToDateTime(TimeOnly.MaxValue));
            DestinationsCount = trip.Destinations.Count;
            CountryCodes = trip.Destinations
                .OrderBy(d => d.StartDate)
                .Select(d => d.Place.Country.Iso2)
                .Distinct()
                .ToList();
        }
        CreatedAt = trip.CreatedAt;
        UpdatedAt = trip.UpdatedAt;
    }
}
