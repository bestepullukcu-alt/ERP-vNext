using Diten.Platform.Domain.Entities.Leave;
using MongoDB.Driver;

namespace Diten.Platform.Infrastructure.Persistence.Schema;

public static partial class PlatformSchemaManifest
{
    /// <summary>
    /// MOD-0280-FU02 — the leave module's collections. The one index serves both the unique code and the list, which is
    /// ordered by code.
    /// </summary>
    private static SchemaCollection[] LeaveCollections =>
    [
        Collection<LeaveType>(
            SchemaProfile.Leave,
            PlatformCollections.LeaveTypes,
            () => new CreateIndexModel<LeaveType>[]
            {
                // The code is the tenant's own: unique in the tenant, free in another. Live rows only.
                new CreateIndexModel<LeaveType>(
                    Builders<LeaveType>.IndexKeys
                        .Ascending(x => x.TenantId)
                        .Ascending(x => x.Code),
                    new CreateIndexOptions<LeaveType>
                    {
                        Unique = true,
                        Name = "ux_leave_types_tenant_code",
                        PartialFilterExpression = Builders<LeaveType>.Filter.Eq(x => x.IsDeleted, false)
                    })
            })
    ];
}
