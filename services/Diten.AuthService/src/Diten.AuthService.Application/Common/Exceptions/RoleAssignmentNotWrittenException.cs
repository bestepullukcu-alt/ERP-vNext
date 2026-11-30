namespace Diten.AuthService.Application.Common.Exceptions;

/// <summary>
/// WP-0018-FIX-01 (F-1) — a user-role grant the store REFUSED and that is not there. Thrown by
/// <c>UserRoleRepository.AssignAsync</c> when a unique index refused the write and the (user, role, tenant) row it asked for
/// does not exist — i.e. it was not a concurrent grant of the same row (that stays a success, BL-521 FIX5 4(c)) but some
/// other unique index (measured on dev: one the code does not define). Before, every such refusal was taken for "already
/// granted": the caller said success and the user had no role. A caller answers it by <see cref="Code"/>; nothing in it
/// carries an address, a token or a password.
/// </summary>
public sealed class RoleAssignmentNotWrittenException : Exception
{
    /// <summary>The stable refusal code the doors answer with (409).</summary>
    public const string Code = "ROLE_GRANT_FAILED";

    public RoleAssignmentNotWrittenException(Guid userId, Guid roleId, Guid tenantId, string? indexName, Exception? inner)
        : base($"The role assignment was refused by the store and is not there. UserId={userId} RoleId={roleId} TenantId={tenantId} Index={indexName ?? "unknown"}", inner)
    {
        UserId = userId;
        RoleId = roleId;
        TenantId = tenantId;
        IndexName = indexName;
    }

    public Guid UserId { get; }
    public Guid RoleId { get; }
    public Guid TenantId { get; }

    /// <summary>The unique index that refused the write, as the server named it (null when it could not be read).</summary>
    public string? IndexName { get; }
}
