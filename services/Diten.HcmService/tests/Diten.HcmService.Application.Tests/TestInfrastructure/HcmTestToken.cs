using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Diten.HcmService.Application.Tests.TestInfrastructure;

/// <summary>A really signed token with the claim names AuthService writes.</summary>
internal static class HcmTestToken
{
    private const string Issuer = "diten-auth-service";
    private const string Audience = "diten-erp";

    public static string Create(string signingKey, Guid tenantId, Guid userId, params string[] permissions)
        => Create(signingKey,
        [
            new Claim("sub", userId.ToString("D")),
            new Claim("tenant_id", tenantId.ToString("D")),
            .. permissions.Select(permission => new Claim("permission", permission))
        ]);

    public static string Create(string signingKey, IEnumerable<Claim> claims)
    {
        var token = new JwtSecurityToken(
            Issuer,
            Audience,
            claims,
            notBefore: DateTime.UtcNow.AddMinutes(-1),
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
                SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
