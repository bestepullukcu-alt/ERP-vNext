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
                Unique("ux_draft_open_person", new BsonDocument { { "LinkedPersonId", IsText() }, { "IsOpen", true } }, "TenantId", "LinkedPersonId"),
                Search("ix_draft_status_owner", "TenantId", "RequestStatus", "OwnerUserId"),
                Search("ix_draft_work_email", "TenantId", "WorkEmail"),
                Search("ix_draft_date_of_birth_digest", "TenantId", "Protected.DateOfBirthDigest"),
                Search("ix_draft_personal_email_digest", "TenantId", "Protected.PersonalEmailDigest"),
                Search("ix_draft_key_versions", "TenantId", EncryptionVersion, DigestVersion)
            ],
            [HcmCollections.Employees] =
            [
                Unique("ux_employee_number", null, "TenantId", "EmployeeNumber"),
                Search("ix_employee_work_email", "TenantId", "WorkEmail"),
                Search("ix_employee_date_of_birth_digest", "TenantId", "Protected.DateOfBirthDigest"),
                Search("ix_employee_personal_email_digest", "TenantId", "Protected.PersonalEmailDigest"),
                Search("ix_employee_key_versions", "TenantId", EncryptionVersion, DigestVersion)
            ],
            [HcmCollections.EmploymentRecords] =
            [
                Unique("ux_employment_open_employee", new BsonDocument("IsOpen", true), "TenantId", "EmployeeId"),
                Unique("ux_employment_open_position", new BsonDocument("IsOpen", true), "TenantId", "PositionId"),
                Search("ix_employment_status_start", "TenantId", "EmploymentStatus", "StartDate"),
                Search("ix_employment_organization_unit", "TenantId", "OrganizationUnitId")
            ],
            [HcmCollections.ChangeHistory] =
            [
                Search("ix_history_key_version", "TenantId", "EncryptionKeyVersion")
            ],
            [HcmCollections.ProtectionKeys] =
            [
                Unique("ux_protection_key_kind_version", null, "KeyKind", "KeyVersion")
            ]
        };

    private static BsonDocument IsText() => new("$type", "string");

    private static CreateIndexModel<BsonDocument> Search(string name, params string[] fields)
        => new(Keys(fields), new CreateIndexOptions<BsonDocument> { Name = name });

    private static CreateIndexModel<BsonDocument> Unique(string name, BsonDocument? condition, params string[] fields)
        => new(Keys(fields), new CreateIndexOptions<BsonDocument> { Name = name, Unique = true, PartialFilterExpression = condition });

    private static BsonDocument Keys(string[] fields) => new(fields.Select(field => new BsonElement(field, 1)));
}
