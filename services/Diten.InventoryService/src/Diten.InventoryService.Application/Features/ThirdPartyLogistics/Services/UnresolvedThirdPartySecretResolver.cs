using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Ports;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Entities;

namespace Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;

/// <summary>
/// The production <see cref="IThirdPartySecretResolver"/> until DL-5 (CT decision B-3): no command writes a secret reference yet and the
/// resolver over <c>ISecretsProvider</c> arrives with the API channel, so nothing resolves — every channel answers <c>isSet = false</c>.
/// It reads no configuration and returns no value.
/// </summary>
public sealed class UnresolvedThirdPartySecretResolver : IThirdPartySecretResolver
{
    public Task<string?> ResolveAsync(ThirdPartyChannel channel, string secretName, CancellationToken cancellationToken = default)
        => Task.FromResult<string?>(null);
}
