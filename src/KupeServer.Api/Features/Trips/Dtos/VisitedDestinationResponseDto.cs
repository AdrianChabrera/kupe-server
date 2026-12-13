using KupeServer.Api.Common.Helpers;
using KupeServer.Api.Features.Trips.Entities;
using KupeServer.Api.Features.Trips.Enums;

namespace KupeServer.Api.Features.Trips.Dtos;

public class VisitedDestinationResponseDto
{
    public Guid PlaceId { get; set; }
    public string Name { get; set; }
    public string CountryCode { get; set; }
    public double Lat { get; set; }
    public double Lon { get; set; }
    public DestinationStatus Status { get; set; }

    public VisitedDestinationResponseDto(TripDestination destination, DestinationStatus status)
    {
        PlaceId = destination.PlaceId;
        Name = destination.Place.TranslatedName();
        CountryCode = destination.Place.Country.Iso2;
        Lat = destination.Place.Lat;
        Lon = destination.Place.Lon;
        Status = status;
    }
}