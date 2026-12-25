namespace KupeServer.Api.Features.Users.Dtos;

public class CountrydexEntryDto
{
    public int DexNumber { get; set; }
    public Guid CountryId { get; set; }
    public string Iso2 { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Capital { get; set; } = string.Empty;
    public string Continent { get; set; } = string.Empty;
    public long Population { get; set; }
    public string CurrencyCode { get; set; } = string.Empty;
    public bool Visited { get; set; }
}
