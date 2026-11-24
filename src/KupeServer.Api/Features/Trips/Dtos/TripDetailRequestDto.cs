using KupeServer.Api.Features.Trips.Entities;

namespace KupeServer.Api.Features.Trips.Dtos;

public class TripDetailResponseDto: TripSummaryResponseDto
{
    public List<TripDestinationResponseDto> Destinations { get; set; } = new List<TripDestinationResponseDto>();
    public List<TripCompanionResponseDto> Companions { get; set; } = new List<TripCompanionResponseDto>();

    public TripDetailResponseDto(Trip trip) : base(trip)
    {
        if (trip.Destinations != null && trip.Destinations.Any())
        {
            Destinations = trip.Destinations
                .Select(d => new TripDestinationResponseDto(d))
                .ToList();
        }

        Companions = trip.Companions
            .Select(c => new TripCompanionResponseDto(c))
            .ToList();
    }
}