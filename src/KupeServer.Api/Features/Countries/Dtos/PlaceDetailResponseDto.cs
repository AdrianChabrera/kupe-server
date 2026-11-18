using KupeServer.Api.Features.Countries.Entities;

namespace KupeServer.Api.Features.Countries.Dtos;

public class PlaceDetailResponseDto : PlaceSummaryResponseDto
{
    public long Population { get; set; }
    public string? Timezone { get; set; }
    public int? Elevation { get; set; }
    public string? WikidataId { get; set; }
    public string? CurrencyCode { get; set; }

    public PlaceDetailResponseDto() { }

    public PlaceDetailResponseDto(Place place, string name) : base(place, name)
    {
        Population = place.Population;
        Timezone = place.Timezone;
        Elevation = place.Elevation;
        WikidataId = place.WikidataId;
        CurrencyCode = place.Country.CurrencyCode;
    }
}