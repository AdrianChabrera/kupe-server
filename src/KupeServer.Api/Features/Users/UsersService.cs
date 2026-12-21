using KupeServer.Api.Data;
using KupeServer.Api.Features.Countries;
using KupeServer.Api.Features.Trips;
using KupeServer.Api.Features.Trips.Entities;
using KupeServer.Api.Features.Users.Dtos;
using KupeServer.Api.Features.Users.Entities;
using Microsoft.EntityFrameworkCore;

namespace KupeServer.Api.Features.Users;


public class UsersService(AppDbContext context, TripsService tripsService, CountriesService countriesService, TimeProvider timeProvider)
{
    private readonly DateOnly today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);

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
            PercentageOfWorldExplored = 80.4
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

    internal async Task<User> FindUserEntity(Guid userId, CancellationToken ct)
    {
        var user = await context.Users.AsNoTracking()
            .Include(u => u.Country)
            .Include(u => u.TravelStyle)
            .Include(u => u.TravelInterests)
            .Include(u => u.Languages)
                .ThenInclude(l => l.Language)
            .FirstOrDefaultAsync(u => u.Id.Equals(userId), ct) 
                ?? throw new KeyNotFoundException($"User with id {userId} not found");

        return user;
    }
}