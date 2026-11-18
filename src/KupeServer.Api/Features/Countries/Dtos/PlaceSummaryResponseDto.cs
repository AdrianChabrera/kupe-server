using KupeServer.Api.Features.Countries.Entities;

namespace KupeServer.Api.Features.Countries.Dtos;

public class PlaceSummaryResponseDto
{
    public Guid Id { get; set; }
    public string TranslatedName { get; set; } = string.Empty;
    public string CountryIso2 { get; set; } = string.Empty;
    public double Lat { get; set; }
    public double Lon { get; set; }

    public PlaceSummaryResponseDto() { }

    public PlaceSummaryResponseDto(Place place, string translatedName)
    {
        Id = place.Id;
        TranslatedName = translatedName;
        CountryIso2 = place.Country.Iso2;
        Lat = place.Lat;
        Lon = place.Lon;
    }
}