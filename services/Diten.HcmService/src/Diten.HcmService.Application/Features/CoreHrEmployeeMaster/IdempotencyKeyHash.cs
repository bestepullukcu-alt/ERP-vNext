using System.Security.Cryptography;
using System.Text;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>A request's idempotency key is stored only as this digest, never as it was sent.</summary>
public static class IdempotencyKeyHash
{
    public static string Compute(string idempotencyKey)
    {
        ArgumentNullException.ThrowIfNull(idempotencyKey);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(idempotencyKey))).ToLowerInvariant();
    }
}
