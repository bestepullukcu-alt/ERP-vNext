using System.Security.Claims;
using Diten.AuthService.Domain.Entities;

namespace Diten.AuthService.Application.Common.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(User user, IEnumerable<string> roles, IEnumerable<string> permissions);
    string GenerateAccessToken(User user, IEnumerable<string> roles, IEnumerable<string> permissions, int expiresInMinutes);

    /// <summary>
    /// MOD-0360-FU02 DL-1 (AC-3, SQ-18) — the tenant session's access token: the claims of
    /// <see cref="GenerateAccessToken(User, IEnumerable{string}, IEnumerable{string}, int)"/> unchanged, plus <c>iat</c>
    /// (whole UNIX seconds of <paramref name="issuedAt"/>, rounded down) and <c>sid</c> (= <c>RefreshToken.SessionId</c> of the
    /// session the token belongs to). The Gateway compares <c>iat &lt; ceil(NotBeforeUtc)</c> of a revocation record (DL-2).
    /// No default that silently drops the two claims: an implementation that does not provide it refuses.
    /// </summary>
    string GenerateTenantSessionAccessToken(User user, IEnumerable<string> roles, IEnumerable<string> permissions, int expiresInMinutes, Guid sessionId, DateTimeOffset issuedAt)
        => throw new NotSupportedException("TENANT_SESSION_TOKEN_REQUIRED");
    string GeneratePlatformAccessToken(Guid userId, string email, string? firstName, string? lastName, Guid tenantId, string actorType, IEnumerable<string> roles, IEnumerable<string> permissions);
    string GeneratePlatformAccessToken(Guid userId, string email, string? firstName, string? lastName, Guid tenantId, string actorType, IEnumerable<string> roles, IEnumerable<string> permissions, int expiresInMinutes);
    string GeneratePlatformAccessToken(Guid userId, string email, string? firstName, string? lastName, Guid tenantId, string actorType, IEnumerable<string> roles, IEnumerable<string> permissions, int expiresInMinutes, bool requiresPasswordChange);
    string GenerateRefreshToken();
    ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    ClaimsPrincipal GetPrincipalFromCurrentToken(string token, DateTimeOffset requiredValidThrough)
        => throw new NotSupportedException("CURRENT_TOKEN_VALIDATION_REQUIRED");
}
