using KupeServer.Api.Features.Trips.Entities;

namespace KupeServer.Api.Features.Trips.Dtos;

public class TripDetailResponseDto: TripSummaryResponseDto
{
    public string? Description { get; set; }
    public List<TripDestinationResponseDto> Destinations { get; set; } = new List<TripDestinationResponseDto>();
    public List<TripCompanionResponseDto> Companions { get; set; } = new List<TripCompanionResponseDto>();

    public TripDetailResponseDto(Trip trip) : base(trip)
    {
        Description = trip.Description;
        if (trip.Destinations != null && trip.Destinations.Any())
        {
            Destinations = trip.Destinations
                .OrderBy(d => d.StartDate)
                .Select(d => new TripDestinationResponseDto(d))
                .ToList();
        }

        Companions = trip.Companions
            .Select(c => new TripCompanionResponseDto(c))
            .ToList();
    }
}