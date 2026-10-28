using KupeServer.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace KupeServer.Api.Features.Users;

public class UsersService(AppDbContext context)
{
    public async Task<List<string>> findAllTravelStyleCodes(CancellationToken ct)
    {
        var travelStyleCodes = await context.TravelStyles
            .AsNoTracking()
            .OrderBy(s => s.Code)
            .Select(s => s.Code)
            .ToListAsync(ct);
        return travelStyleCodes;
    }
}