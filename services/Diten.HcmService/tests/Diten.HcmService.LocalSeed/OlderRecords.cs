using Diten.HcmService.Persistence;
using MongoDB.Bson;

namespace Diten.HcmService.LocalSeed;

/// <summary>Records in the form the service wrote before drafts had an owner and employments had a state of their own.</summary>
public static class OlderRecords
{
    public static IEnumerable<(string Collection, BsonDocument Document)> For(Guid tenantId)
    {
        var tenant = tenantId.ToString("D");
        var employee = Guid.NewGuid().ToString("D");

        yield return (HcmCollections.DraftSessions, Record(tenant, Guid.NewGuid().ToString("D"), new BsonDocument
        {
            { "DraftSchemaVersion", "employee-create-wizard.v1" },
            { "CurrentStep", "draft-created" },
            { "Steps", new BsonDocument() },
            { "CreateIdempotencyKeyHash", "older-artificial-draft" }
        }));
        yield return (HcmCollections.Employees, Record(tenant, employee, new BsonDocument
        {
            { "PersonId", Guid.NewGuid().ToString("D") },
            { "EmployeeNumber", "LS-ESKI-0001" },
            { "LegalFirstName", "Deneme" },
            { "LegalLastName", "Eski" },
            { "EmployeeStatus", "active" },
            { "WorkerType", "employee" },
            { "EmploymentType", "full_time" },
            { "SensitivityLevel", "standard" }
        }));
        yield return (HcmCollections.EmploymentRecords, Record(tenant, Guid.NewGuid().ToString("D"), new BsonDocument
        {
            { "EmployeeId", employee },
            { "LegalEntityId", Guid.NewGuid().ToString("D") },
            { "OrganizationUnitId", Guid.NewGuid().ToString("D") },
            { "PositionId", Guid.NewGuid().ToString("D") },
            { "ContractType", "permanent" },
            { "EmploymentStatus", "active" }
        }));
    }

    private static BsonDocument Record(string tenant, string id, BsonDocument fields)
        => new BsonDocument
        {
            { "_id", id },
            { "TenantId", tenant },
            { "Version", 1 },
            { "ETag", "\"1\"" },
            { "IsDeleted", false }
        }.Merge(fields);
}
