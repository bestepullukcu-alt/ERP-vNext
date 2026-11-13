namespace Diten.MdmService.Domain.Entities;

// MOD-0049-FU01 §4.4 — the partner's own, append-only trail (collection mdm_business_partner_history). Every write
// leaves exactly one entry in the SAME Mongo transaction as the partner: the central audit hand-over is best effort
// (path b), so it cannot be the only record of who changed a master record. Entries are never updated or deleted.
//
// What an entry may hold (AUD-001 §3): the NAMES of the changed fields, and VALUES only for LegalName, ShortName,
// CountryCode, City, Status and Role. Contact persons, the address line, district, postal code and the tax number are
// never written here as values.
public sealed class BusinessPartnerHistoryEntry : EntityBase
{
    public const string EventCreated = "created";
    public const string EventUpdated = "updated";
    public const string EventDeactivated = "deactivated";
    public const string EventActivated = "activated";

    /// <summary>The only fields whose values an entry may carry.</summary>
    public static readonly IReadOnlyList<string> ValueFields = ["LegalName", "ShortName", "CountryCode", "City", "Status", "Role"];

    public Guid BusinessPartnerId { get; set; }

    public string EventType { get; set; } = string.Empty;

    /// <summary>The JWT subject of whoever made the change (audit identity only).</summary>
    public string? Actor { get; set; }

    /// <summary>UTC. A plain date so the trail sorts by it.</summary>
    public DateTime OccurredAt { get; set; }

    public string CorrelationId { get; set; } = string.Empty;

    /// <summary>Field NAMES only.</summary>
    public List<string> ChangedFields { get; set; } = [];

    public Dictionary<string, string?> ValuesBefore { get; set; } = [];
    public Dictionary<string, string?> ValuesAfter { get; set; } = [];

    /// <summary>The reason of a status change; null on create / update.</summary>
    public string? Reason { get; set; }

    /// <summary>The partner's version after the write — pairs the entry with exactly one stored state.</summary>
    public int ResultVersion { get; set; }
}
