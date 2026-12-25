using Diten.BuildingBlocks.CentralAudit;

namespace Diten.ProcurementService.Application.Features.InvoiceMatch;

/// <summary>
/// MOD-0143 §21 "Audited Events" (BL-501, path b): the central record each marked invoice-match command files. Category
/// <c>MasterData</c> (Platform's <c>AuditCategory</c> has no purchasing value — the MOD-0140 / MOD-0142 choice), source module
/// <c>procurement-invoice-match</c> (the module's permission prefix; no manifest exists for it on <c>main</c> — CT önerisi),
/// entity <c>Invoice</c>. The record never carries the request body, the token or the <c>Idempotency-Key</c> value (AUD-001 §3).
/// The entity id is given by the repository when it enlists the event in the write's own transaction, so the response is not read.
/// </summary>
internal static class InvoiceMatchCentralAudit
{
    public const string Category = "MasterData";
    public const string SourceModule = "procurement-invoice-match";
    public const string InvoiceEntity = "Invoice";

    /// <summary>MOD-0143 DL-7 (§21): the entity of <c>ResolveMatchExceptionCommand</c>'s record.</summary>
    public const string MatchExceptionEntity = "MatchException";

    public static CentralAuditMetadata Of(string operation, string entityType) => new(Category, operation, entityType, SourceModule);
}
