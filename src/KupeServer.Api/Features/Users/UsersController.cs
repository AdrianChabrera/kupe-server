using KupeServer.Api.Common.Security;
using KupeServer.Api.Features.Users.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KupeServer.Api.Features.Users;

[Route("api/users")]
[ApiController]
public class UsersController(UsersService usersService, ICurrentUser currentUser) : ControllerBase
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

    [Authorize]
    [HttpGet("me/info")]
    public async Task<ActionResult<ProfileInfoDto>> GetUserProfileInfo(CancellationToken ct)
    {
        var userId = currentUser.Id;

        var profileInfo = await usersService.GetUserProfileInfo(userId, ct);

        return StatusCode(StatusCodes.Status200OK, profileInfo);
    }

    [Authorize]
    [HttpGet("me/stats")]
    public async Task<ActionResult<ProfileStatsDto>> GetUserProfileStats(CancellationToken ct)
    {
        var userId = currentUser.Id;

        var profileStats = await usersService.GetUserProfileStats(userId, ct);

        return StatusCode(StatusCodes.Status200OK, profileStats);
    }

    [Authorize]
    [HttpGet("me/countrydex")]
    public async Task<ActionResult<List<CountrydexEntryDto>>> GetUserCountrydex(
        CancellationToken ct, [FromQuery] string language = "en")
    {
        var userId = currentUser.Id;

        var countrydex = await usersService.GetUserCountrydex(userId, ct, language);

        return StatusCode(StatusCodes.Status200OK, countrydex);
    }

    [Authorize]
    [HttpPut("me")]
    public async Task<IActionResult> EditUserProfile(EditProfileRequestDto request, CancellationToken ct)
    {
        var userId = currentUser.Id;

        await usersService.EditUserProfile(request, userId, ct);
        
        return NoContent();
    }

    [Authorize]
    [HttpDelete("me")]
    public async Task<IActionResult> DeleteUserProfile(CancellationToken ct)
    {
        var userId = currentUser.Id;

        await usersService.DeleteUserProfile(userId, ct);

        return NoContent();
    }

}
