using Diten.InventoryService.Domain.ThirdPartyLogistics.Entities;

namespace Diten.InventoryService.Application.Features.ThirdPartyLogistics.Ports;

/// <summary>
/// Resolves a channel's secret reference to its value (pack §8.5, F-10, F-13). The value exists in memory only, for the duration of the
/// caller's use: it is never put in an answer, a log line, an exception text, the central audit record, the idempotency store or a
/// collection. An implementation does NOT trust the stored reference string: it rebuilds the reference from the channel's tenant, id and
/// the secret name and resolves only when the stored one equals it. Null = not resolvable ("not set").
/// <para>DL-1 defines the port and reads it only to answer <c>isSet</c>; the production implementation over <c>ISecretsProvider</c> arrives
/// with DL-5 — until then production registers a resolver that resolves nothing.</para>
/// </summary>
public interface IThirdPartySecretResolver
{
    Task<string?> ResolveAsync(ThirdPartyChannel channel, string secretName, CancellationToken cancellationToken = default);
}
