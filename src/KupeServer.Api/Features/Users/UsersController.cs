using Microsoft.AspNetCore.Mvc;

namespace KupeServer.Api.Features.Users;

[Route("api/users")]
[ApiController]
public class UsersController(UsersService usersService) : ControllerBase
{
    [HttpGet("travel-styles")]
    public async Task<ActionResult<List<string>>> GetAllTravelStyles(CancellationToken ct)
    {
        var travelStyleCodes = await usersService.findAllTravelStyleCodes(ct);
        return Ok(travelStyleCodes);
    }

    [HttpGet("travel-interests")]
    public async Task<ActionResult<List<string>>> GetAllTravelInterests(CancellationToken ct)
    {
        var travelInterestCodes = await usersService.findAllTravelInterestCodes(ct);
        return Ok(travelInterestCodes);
    }

}
