using KupeServer.Api.Common.Helpers;
using KupeServer.Api.Data;
using KupeServer.Api.Features.Countries;
using KupeServer.Api.Features.Countries.Exceptions;
using KupeServer.Api.Features.Trips;
using KupeServer.Api.Features.Trips.Dtos;
using KupeServer.Api.Features.Trips.Entities;
using KupeServer.Api.Features.Users.Dtos;
using KupeServer.Api.Features.Users.Entities;
using KupeServer.Api.Features.Users.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace KupeServer.Api.Features.Users;

public class UsersService(AppDbContext context, TripsService tripsService, CountriesService countriesService, TimeProvider timeProvider)
{
    private readonly DateOnly today = timeProvider.Today();

    public async Task<List<string>> findAllTravelStyleCodes(CancellationToken ct)
    {
        var travelStyleCodes = await context.TravelStyles
            .AsNoTracking()
            .OrderBy(s => s.Code)
            .Select(s => s.Code)
            .ToListAsync(ct);
        return travelStyleCodes;
    }

    public async Task<List<string>> findAllTravelInterestCodes(CancellationToken ct)
    {
        var travelInterestCodes = await context.TravelInterests
            .AsNoTracking()
            .OrderBy(i => i.Code)
            .Select(i => i.Code)
            .ToListAsync(ct);
        return travelInterestCodes;
    }

    public async Task<List<CountrydexEntryDto>> GetUserCountrydex(Guid userId, CancellationToken ct, string? language)
    {
        var placeNames = countriesService.PlaceNamesByPreference(language);

        var stamps = (await tripsService.FindVisitedStampData(userId, placeNames, ct))
            .ToLookup(s => s.CountryIso2);

        var countrydex = await countriesService.FindAllCountriesEntities()
            .OrderBy(c => c.Iso2)
            .Select(c => new CountrydexEntryDto
            {
                CountryId = c.Id,
                Iso2 = c.Iso2,
                Name = c.Name,
                Capital = c.CapitalPlace == null ? null :
                    placeNames
                        .Where(pn => pn.PlaceId == c.CapitalPlaceId)
                        .Select(pn => pn.Name)
                        .FirstOrDefault() ?? c.CapitalPlace.Name,
                Continent = c.Continent ?? "",
                Population = c.Population ?? 0,
                CurrencyCode = c.CurrencyCode ?? ""
            })
            .ToListAsync(ct);

        AssignCountrydexStamps(countrydex, stamps);
        AssignCountrydexNumbers(countrydex);

        return countrydex;
    }

    private static void AssignCountrydexNumbers(List<CountrydexEntryDto> countrydex)
    {
        for (var i = 0; i < countrydex.Count; i++)
        {
            countrydex[i].DexNumber = i + 1;
        }
    }

    private static void AssignCountrydexStamps(List<CountrydexEntryDto> countrydex, ILookup<string, VisitedStampData> stamps)
    {
        foreach (var entry in countrydex)
        {
            entry.DestinationStamps = stamps[entry.Iso2]
                .OrderByDescending(s => s.StartDate)
                .DistinctBy(s => s.PlaceId)
                .Reverse()
                .Select(s => new DestinationStamp
                {
                    PlaceId = s.PlaceId,
                    PlaceName = s.PlaceName,
                    Year = DatesHelper.GetMajorityYearFromRange(s.StartDate, s.EndDate)
                })
                .ToArray();

            entry.Visited = entry.DestinationStamps.Length > 0;
        }
    }

    public async Task<ProfileInfoDto> GetUserProfileInfo(Guid userId, CancellationToken ct)
    {
        var user = await FindUserEntity(userId, ct);

        return new ProfileInfoDto(user);
    }

    public async Task<ProfileStatsDto> GetUserProfileStats(Guid userId, CancellationToken ct)
    {
        var totalCountries = await countriesService.FindNumberOfCountries(ct);

        var visited = tripsService.UserTrips(userId)
            .SelectMany(t => t.Destinations)
            .Where(d => d.StartDate <= today);

        var numberOfTrips = await visited.Select(d => d.TripId).Distinct().CountAsync(ct);
        var numberOfCountries = await visited.Select(d => d.Place.CountryId).Distinct().CountAsync(ct);
        var totalTravelDays = await CountUserTotalTravelDays(visited, ct);      
        var percentage = totalCountries == 0 ? 0 : Math.Round(numberOfCountries * 100.0 / totalCountries, 1);

        return new ProfileStatsDto
        {
            NumberOfTrips = numberOfTrips,
            NumberOfCountries = numberOfCountries,
            TotalTravelDays = totalTravelDays,
            PercentageOfWorldExplored = percentage
        };
    }

    private async Task<int> CountUserTotalTravelDays(IQueryable<TripDestination> visited, CancellationToken ct)
    {
        var ranges = await visited
            .Select(d => new { d.StartDate, d.EndDate })
            .ToListAsync(ct);

        return ranges.SelectMany(r =>
            {
                var end = r.EndDate < today ? r.EndDate : today;
                return Enumerable.Range(r.StartDate.DayNumber, end.DayNumber - r.StartDate.DayNumber + 1);
            })
            .Distinct()
            .Count();
    }

    internal async Task<User> FindUserEntity(Guid userId, CancellationToken ct, bool track = false)
    {
        IQueryable<User> query = track ? context.Users : context.Users.AsNoTracking();

        var user = await query
            .Include(u => u.Country)
            .Include(u => u.TravelStyle)
            .Include(u => u.TravelInterests)
            .Include(u => u.Languages)
                .ThenInclude(l => l.Language)
            .FirstOrDefaultAsync(u => u.Id.Equals(userId), ct) 
                ?? throw new KeyNotFoundException($"User with id {userId} not found");

        return user;
    }

    internal async Task EditUserProfile(EditProfileRequestDto request, Guid userId, CancellationToken ct)
    {
        var user = await FindUserEntity(userId, ct, track: true);

        var languageIds = request.LanguageIds?.Distinct().ToList() ?? [];
        var travelStyleCode = string.IsNullOrWhiteSpace(request.TravelStyleCode) ? null : request.TravelStyleCode.Trim();
        var travelInterestCodes = NormalizeTravelInterestCodes(request.TravelInterestCodes);

        if (request.Username != user.Username)
        {
            await CheckIfUsernameIsAlreadyInUse(request.Username, ct);
        }

        await EnsureProfileDataIsValid(request.CountryId, languageIds, travelStyleCode, travelInterestCodes, ct);

        user.Username = request.Username;
        user.Bio = request.Bio?.Trim() ?? string.Empty;
        user.CountryId = request.CountryId;
        user.TravelStyleCode = travelStyleCode;
        SyncLanguages(user, languageIds);
        SyncTravelInterests(user, travelInterestCodes);

        if (context.ChangeTracker.HasChanges())
        {
            user.UpdatedAt = timeProvider.GetUtcNow().UtcDateTime;
        }

        await context.SaveChangesAsync(ct);
    }

    private static void SyncLanguages(User user, List<Guid> languageIds)
    {
        var toRemove = user.Languages
            .Where(l => !languageIds.Contains(l.LanguageId))
            .ToList();

        foreach (var language in toRemove)
        {
            user.Languages.Remove(language);
        }

        for (var i = 0; i < languageIds.Count; i++)
        {
            var existing = user.Languages.FirstOrDefault(l => l.LanguageId == languageIds[i]);

            if (existing is null)
            {
                user.Languages.Add(new UserLanguage { UserId = user.Id, LanguageId = languageIds[i], Position = i });
            }
            else
            {
                existing.Position = i;
            }
        }
    }

    private static void SyncTravelInterests(User user, List<string> codes)
    {
        var toRemove = user.TravelInterests
            .Where(ti => !codes.Contains(ti.TravelInterestCode))
            .ToList();

        foreach (var interest in toRemove)
        {
            user.TravelInterests.Remove(interest);
        }

        var currentCodes = user.TravelInterests.Select(ti => ti.TravelInterestCode).ToHashSet();

        foreach (var code in codes.Where(c => !currentCodes.Contains(c)))
        {
            user.TravelInterests.Add(new UserTravelInterest { UserId = user.Id, TravelInterestCode = code });
        }
    }

    internal async Task DeleteUserProfile(Guid userId, CancellationToken ct)
    {
        await using var tx = await context.Database.BeginTransactionAsync(ct);

        await tripsService.RemoveUserFromAllTrips(userId, ct);

        var deleted = await context.Users
            .Where(u => u.Id == userId)
            .ExecuteDeleteAsync(ct);

        if (deleted == 0) throw new KeyNotFoundException($"User with id {userId} not found");

        await tx.CommitAsync(ct);
    }

    internal List<string> NormalizeTravelInterestCodes(IEnumerable<string>? codes) =>
        codes?
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => c.Trim())
            .Distinct()
            .ToList() ?? [];

    internal async Task CheckIfUsernameIsAlreadyInUse(string username, CancellationToken ct)
    {
        if (await context.Users.AnyAsync(u => u.Username == username, ct))
        {
            throw new UsernameAlreadyExistsException(username);
        }
    }

    internal async Task EnsureProfileDataIsValid(
        Guid? countryId,
        List<Guid> languageIds,
        string? travelStyleCode,
        List<string> travelInterestCodes,
        CancellationToken ct)
    {
        if (countryId is { } id && !await context.Countries.AnyAsync(c => c.Id == id, ct))
        {
            throw new CountryNotFoundException(id);
        }

        if (travelStyleCode is not null
            && !await context.TravelStyles.AnyAsync(s => s.Code == travelStyleCode, ct))
        {
            throw new TravelStyleNotFoundException(travelStyleCode);
        }

        if (languageIds.Count > 0)
        {
            var existingLanguageIds = await context.Languages
                .Where(l => languageIds.Contains(l.Id))
                .Select(l => l.Id)
                .ToListAsync(ct);

            var missingLanguageIds = languageIds.Except(existingLanguageIds).ToList();

            if (missingLanguageIds.Count > 0)
            {
                throw new LanguageNotFoundException(missingLanguageIds);
            }
        }

        if (travelInterestCodes.Count > 0)
        {
            var existingTravelInterestCodes = await context.TravelInterests
                .Where(ti => travelInterestCodes.Contains(ti.Code))
                .Select(ti => ti.Code)
                .ToListAsync(ct);

            var missingTravelInterestCodes = travelInterestCodes.Except(existingTravelInterestCodes).ToList();

            if (missingTravelInterestCodes.Count > 0)
            {
                throw new TravelInterestNotFoundException(missingTravelInterestCodes);
            }
        }
    }
}