using KupeServer.Api.Features.Countries.Entities;

namespace KupeServer.Api.Common.Helpers;

public static class TranslationHelper
{
    public static string? NormalizeLanguage(string? language) =>
        string.IsNullOrWhiteSpace(language)
            ? null
            : language.Split('-', '_')[0].Trim().ToLowerInvariant();

    public static string TranslatedName(this Place place) =>
        place.Names
            .OrderByDescending(n => n.IsPreferred)
            .ThenBy(n => n.Name)
            .Select(n => n.Name)
            .FirstOrDefault() ?? place.Name;
}