using System.Security.Claims;

namespace KupeServer.Api.Common.Security;

public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public Guid Id => Guid.Parse(
        accessor.HttpContext!.User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException());
}