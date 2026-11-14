namespace Diten.InventoryService.Application.Features.ThirdPartyLogistics.Ports;

/// <summary>
/// What MOD-0179 reads of a MOD-0049-FU01 business partner (pack §4.10). MOD-0179 keeps the id and the code only; the rest is read for
/// display and for the linking rule (active + role <c>ThirdPartyLogistics</c>).
/// </summary>
public sealed record BusinessPartnerView(Guid Id, string Code, string DisplayName, string Status, IReadOnlyList<string> Roles, string? ContactSummary);

/// <summary>The business-partner master data could not be read (503 <c>TPL_MDM_UNAVAILABLE</c>; nothing is written).</summary>
public sealed class BusinessPartnerDirectoryUnavailableException(string message, Exception? inner = null) : Exception(message, inner);

/// <summary>
/// READ-ONLY port to the MOD-0049-FU01 business partners (pack §4.10, Q-10): MOD-0179 never writes to MDM — this interface has no write
/// member. The real HTTP client arrives with DL-4 (gate: the FU01 read API on <c>main</c>); until then production registers an
/// implementation that always reports the master data as unavailable, and tests register a fake. An unknown id (or another tenant's) is
/// null; an unreachable master throws <see cref="BusinessPartnerDirectoryUnavailableException"/>.
/// </summary>
public interface IBusinessPartnerDirectory
{
    Task<IReadOnlyList<BusinessPartnerView>> ListAsync(string role, string status, CancellationToken cancellationToken = default);

    Task<BusinessPartnerView?> GetAsync(Guid businessPartnerId, CancellationToken cancellationToken = default);
}
