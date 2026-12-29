using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.HcmService.Persistence;

/// <summary>
/// Every index of the service. All of them start with the tenant, except the one of the key checks, which belong to no tenant.
/// The conditions look at the type of a value: the driver stores an empty id as null, so "the field exists" would be true for it.
/// </summary>
internal static class HcmIndexes
{
    private const string EncryptionVersion = "Protected.EncryptionKeyVersion";
    private const string DigestVersion = "Protected.DigestKeyVersion";

    public static readonly IReadOnlyDictionary<string, IReadOnlyList<CreateIndexModel<BsonDocument>>> All =
        new Dictionary<string, IReadOnlyList<CreateIndexModel<BsonDocument>>>(StringComparer.Ordinal)
        {
            [HcmCollections.DraftSessions] =
            [
                // Drafts written before they had an owner can hold the same key twice; they are outside this rule.
                Unique("ux_draft_owner_create_key", new BsonDocument("OwnerUserId", IsText()), "TenantId", "OwnerUserId", "CreateIdempotencyKeyHash"),
                // An employee without a person record is one person too: one open request for them as well.
                Unique("ux_draft_open_employee", new BsonDocument { { "LinkedEmployeeId", IsText() }, { "IsOpen", true } }, "TenantId", "LinkedEmployeeId"),
                Unique("ux_draft_open_person", new BsonDocument { { "LinkedPersonId", IsText() }, { "IsOpen", true } }, "TenantId", "LinkedPersonId"),
                ListInTurkish("ix_draft_list_tr"),
                Search("ix_draft_status_owner", "TenantId", "RequestStatus", "OwnerUserId"),
                Search("ix_draft_work_email", "TenantId", "WorkEmail"),
                Search("ix_draft_date_of_birth_digest", "TenantId", "Protected.DateOfBirthDigest"),
                Search("ix_draft_personal_email_digest", "TenantId", "Protected.PersonalEmailDigest"),
                Search("ix_draft_key_versions", "TenantId", EncryptionVersion, DigestVersion),
                // The unique indexes above are partial, so a search for closed or unmarked requests cannot use them.
                Search("ix_draft_linked_employee", "TenantId", "LinkedEmployeeId", "IsDeleted"),
                Search("ix_draft_linked_person", "TenantId", "LinkedPersonId", "IsDeleted")
            ],
            [HcmCollections.Employees] =
            [
                Unique("ux_employee_number", null, "TenantId", "EmployeeNumber"),
                ListInTurkish("ix_employee_list_tr"),
                Search("ix_employee_work_email", "TenantId", "WorkEmail"),
                Search("ix_employee_date_of_birth_digest", "TenantId", "Protected.DateOfBirthDigest"),
                Search("ix_employee_personal_email_digest", "TenantId", "Protected.PersonalEmailDigest"),
                Search("ix_employee_key_versions", "TenantId", EncryptionVersion, DigestVersion),
                Search("ix_employee_person", "TenantId", "PersonId", "IsDeleted")
            ],
            [HcmCollections.EmploymentRecords] =
            [
                Unique("ux_employment_open_employee", new BsonDocument("IsOpen", true), "TenantId", "EmployeeId"),
                Unique("ux_employment_open_position", new BsonDocument("IsOpen", true), "TenantId", "PositionId"),
                ListInTurkish("ix_employment_list_tr"),
                Search("ix_employment_status_start", "TenantId", "EmploymentStatus", "StartDate"),
                Search("ix_employment_organization_unit", "TenantId", "OrganizationUnitId"),
                Search("ix_employment_employee", "TenantId", "EmployeeId", "IsDeleted"),
                Search("ix_employment_position", "TenantId", "PositionId", "IsDeleted")
            ],
            [HcmCollections.ChangeHistory] =
            [
                Search("ix_history_key_version", "TenantId", "EncryptionKeyVersion"),
                // The time is stored as ticks and offset, and the history is read by the ticks.
                Search("ix_history_employee_time", "TenantId", "EmployeeId", "OccurredAtUtc.0"),
                Search("ix_history_draft_time", "TenantId", "DraftSessionId", "OccurredAtUtc.0")
            ],
            [HcmCollections.ProtectionKeys] =
            [
                Unique("ux_protection_key_kind_version", null, "KeyKind", "KeyVersion")
            ]
        };

    /// <summary>
    /// The list sorted by name runs in the Turkish collation as a whole, and only an index of the same collation can serve
    /// its conditions on text; without one, every tenant's records would be read.
    /// </summary>
    private static CreateIndexModel<BsonDocument> ListInTurkish(string name)
        => new(Keys(["TenantId", "IsDeleted"]), new CreateIndexOptions<BsonDocument> { Name = name, Collation = new Collation("tr") });

    private static BsonDocument IsText() => new("$type", "string");

    private static CreateIndexModel<BsonDocument> Search(string name, params string[] fields)
        => new(Keys(fields), new CreateIndexOptions<BsonDocument> { Name = name });

    private static CreateIndexModel<BsonDocument> Unique(string name, BsonDocument? condition, params string[] fields)
        => new(Keys(fields), new CreateIndexOptions<BsonDocument> { Name = name, Unique = true, PartialFilterExpression = condition });

    private static BsonDocument Keys(string[] fields) => new(fields.Select(field => new BsonElement(field, 1)));
}
