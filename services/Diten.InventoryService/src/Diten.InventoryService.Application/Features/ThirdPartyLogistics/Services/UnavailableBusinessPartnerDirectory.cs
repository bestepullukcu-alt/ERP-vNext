using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Ports;

namespace Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;

/// <summary>
/// The production <see cref="IBusinessPartnerDirectory"/> until DL-4 (CT decision B-2): MOD-0049-FU01's read API is not on <c>main</c> yet,
/// so every read reports the master data as unavailable — linking a partner answers 503 <c>TPL_MDM_UNAVAILABLE</c> and a partner's detail
/// shows its code with the "master data unavailable" badge. It never invents a business partner. DL-4 replaces this registration with the
/// FU01 HTTP client.
/// </summary>
public sealed class UnavailableBusinessPartnerDirectory : IBusinessPartnerDirectory
{
    private const string Message = "The MOD-0049-FU01 business-partner read API is not connected yet (MOD-0179 DL-4).";

    public Task<IReadOnlyList<BusinessPartnerView>> ListAsync(string role, string status, CancellationToken cancellationToken = default)
        => throw new BusinessPartnerDirectoryUnavailableException(Message);

    public Task<BusinessPartnerView?> GetAsync(Guid businessPartnerId, CancellationToken cancellationToken = default)
        => throw new BusinessPartnerDirectoryUnavailableException(Message);
}
