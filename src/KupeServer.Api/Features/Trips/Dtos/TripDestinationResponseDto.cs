using KupeServer.Api.Common.Helpers;
using KupeServer.Api.Features.Trips.Entities;

namespace KupeServer.Api.Features.Trips.Dtos;

public class TripDestinationResponseDto
{
    public Guid Id { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid TripId { get; set; }
    public Guid PlaceId { get; set; }
    public string PlaceName { get; set; } = string.Empty;
    public string PlaceCountryName { get; set; } = string.Empty;
    public string PlaceCountryCode { get; set; } = string.Empty;
    public double PlaceLat { get; set; }
    public double PlaceLon { get; set; }

    public TripDestinationResponseDto(TripDestination destination)
    {
        Id = destination.Id;
        StartDate = destination.StartDate;
        EndDate = destination.EndDate;
        CreatedAt = destination.CreatedAt;
        TripId = destination.TripId;
        PlaceId = destination.PlaceId;
        PlaceName = destination.Place.TranslatedName();
        PlaceCountryName = destination.Place.Country.Name;
        PlaceCountryCode = destination.Place.Country.Iso2;
        PlaceLat = destination.Place.Lat;
        PlaceLon = destination.Place.Lon;
    }
}
