using KupeServer.Api.Common.Helpers;
using KupeServer.Api.Data;
using KupeServer.Api.Features.Countries.Dtos;
using KupeServer.Api.Features.Countries.Entities;
using Microsoft.EntityFrameworkCore;

namespace KupeServer.Api.Features.Countries;

public class CountriesService(AppDbContext context)
{
    public IQueryable<Country> FindAllCountriesEntities()
    {
        return context.Countries
            .AsNoTracking();
    }

    public async Task<List<CountryResponseDto>> GetAllCountries(CancellationToken ct)
    {
        var countries = await FindAllCountriesEntities()
            .OrderBy(c => c.Name)
            .Select(c => new CountryResponseDto(c.Id, c.Iso2, c.Name))
            .ToListAsync(ct);

        return countries;
    }

    public async Task<List<LanguageResponseDto>> findAllLanguages(CancellationToken ct)
    {
        var languages = await context.Languages
            .AsNoTracking()
            .OrderBy(l => l.Name ?? l.Code)
            .Select(l => new LanguageResponseDto(l.Id, l.Code, l.Name))
            .ToListAsync(ct);
        return languages;
    }

    public async Task<List<LanguageResponseDto>> findCountryLanguages(Guid countryId, CancellationToken ct)
    {
        var languages = await context.CountryLanguages
            .AsNoTracking()
            .Where(cl => cl.CountryId == countryId)
            .OrderBy(cl => cl.Position)
            .Select(cl => new LanguageResponseDto(cl.Language.Id, cl.Language.Code, cl.Language.Name))
            .ToListAsync(ct);
        return languages;
    }

    internal async Task<Place> FindPlaceEntity(Guid id, CancellationToken ct)
    {
        var place = await context.Places.AsNoTracking()
            .Include(p => p.Country)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

        if (place is null)
        {
            throw new KeyNotFoundException($"Place with id {id} not found");
        }

        return place;
    }

    internal async Task<PlaceDetailResponseDto> GetPlace(Guid id, string? language, CancellationToken ct)
    {
        var place = await FindPlaceEntity(id, ct);

        var name = place.Name;

        if (!string.IsNullOrWhiteSpace(language)) 
        {
            name = await FindPlaceTranslatedName(place, language, ct);
        }

        return new PlaceDetailResponseDto(place, name);
    }

    internal async Task<string> FindPlaceTranslatedName(Place place, string? language, CancellationToken ct)
    {
        var localized = await PlaceNamesByPreference(language)
            .Where(pn => pn.PlaceId == place.Id)
            .Select(pn => pn.Name)
            .FirstOrDefaultAsync(ct);

        return localized ?? place.Name;
    }

    internal IQueryable<PlaceName> PlaceNamesByPreference(string? language)
    {
        var lang = TranslationHelper.NormalizeLanguage(language);

        return context.PlaceNames.AsNoTracking()
            .Where(pn => pn.Language == lang)
            .OrderByDescending(pn => pn.IsPreferred)
            .ThenBy(pn => pn.Name);
    }

    private const string LikeEscape = "\\";

    internal async Task<PlacePageResponseDto> ListPlaces(
        PlaceSearchRequestDto request, CancellationToken ct)
    {
        var term = SearchHelper.EscapeLike(request.Query.Trim());

        var contains = $"%{term}%";
        var prefix = $"{term}%";

        var lang = TranslationHelper.NormalizeLanguage(request.Language) ?? string.Empty;

        var matchingIds = context.Places
            .Where(p => EF.Functions.ILike(p.Name, contains, LikeEscape)
                    || EF.Functions.ILike(p.AsciiName, contains, LikeEscape))
            .Select(p => p.Id)
            .Union(context.PlaceNames
                .Where(n => EF.Functions.ILike(n.Name, contains, LikeEscape))
                .Select(n => n.PlaceId));

        var places = await context.Places
            .AsNoTracking()
            .Where(p => matchingIds.Contains(p.Id))
            .OrderBy(p =>
                p.Names.Any(n => n.Language == lang
                    && EF.Functions.ILike(n.Name, prefix, LikeEscape)) ? 0 :
                p.Names.Any(n => n.Language == lang
                    && EF.Functions.ILike(n.Name, contains, LikeEscape)) ? 1 :
                EF.Functions.ILike(p.Name, prefix, LikeEscape)
                    || EF.Functions.ILike(p.AsciiName, prefix, LikeEscape) ? 2 :
                EF.Functions.ILike(p.Name, contains, LikeEscape)
                    || EF.Functions.ILike(p.AsciiName, contains, LikeEscape) ? 3 :
                4)
            .ThenByDescending(p => p.Population)
            .ThenBy(p => p.Id)
            .Skip(request.Offset)
            .Take(request.Limit + 1)
            .Select(p => new PlaceSummaryResponseDto
            {
                Id = p.Id,
                TranslatedName = p.Names
                    .Where(n => n.Language == lang)
                    .OrderByDescending(n => n.IsPreferred)
                    .ThenBy(n => n.Name)
                    .Select(n => n.Name)
                    .FirstOrDefault() ?? p.Name,
                CountryIso2 = p.Country.Iso2,
                Lat = p.Lat,
                Lon = p.Lon
            })
            .ToListAsync(ct);

        return new PlacePageResponseDto(
            places.Take(request.Limit).ToList(),
            places.Count > request.Limit);
    }

    internal async Task<int> FindNumberOfCountries(CancellationToken ct)
    {
        var countriesCount = await context.Countries.AsNoTracking().CountAsync(ct);

        return countriesCount;
    }
}