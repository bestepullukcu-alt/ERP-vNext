using System.Security.Claims;
using Diten.HcmService.Application.Common;
using Microsoft.AspNetCore.Http;

namespace Diten.HcmService.Infrastructure.Context;

/// <summary>
/// The user of the verified token. The bearer handler renames <c>sub</c> to <see cref="ClaimTypes.NameIdentifier"/> by default,
/// so both names are read.
/// </summary>
public sealed class HttpUserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
{
    public Guid? UserId
    {
        get
        {
            var user = httpContextAccessor.HttpContext?.User;
            if (user?.Identity?.IsAuthenticated != true)
            {
                return null;
            }

            var value = user.FindFirst("sub")?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Guid.TryParse(value, out var userId) && userId != Guid.Empty ? userId : null;
        }
    }

    public string? Email
    {
        get
        {
            var user = httpContextAccessor.HttpContext?.User;
            return user?.Identity?.IsAuthenticated == true
                ? user.FindFirst("email")?.Value ?? user.FindFirst(ClaimTypes.Email)?.Value
                : null;
        }
    }
}
