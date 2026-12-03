using System.Reflection;
using System.Text.RegularExpressions;
using Diten.AuthService.Application.Features.Roles;

namespace Diten.AuthService.Application.Tests.Roles;

/// <summary>
/// MOD-0018-FU31 AC-32 (3) — the Platform owner's naming condition (decision 04): every role audit event follows the existing
/// pattern (<c>role_</c> prefix, lower-case words joined by underscores) and is in the forwarded vocabulary. Plus the pin of
/// design record 01: the vocabulary is exactly today's five events and <c>role_provisioning_skipped</c> — the local-only
/// withdrawal (<c>role_permission_retraction_not_applied</c>) never enters it.
/// </summary>
public sealed class RoleAuditEventNamingTests
{
    private static IReadOnlyList<string> Constants() => typeof(RoleAuditEvents)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Where(field => field.IsLiteral && field.FieldType == typeof(string) && field.Name != nameof(RoleAuditEvents.EntityType))
        .Select(field => (string)field.GetRawConstantValue()!)
        .ToList();

    // Sabotage: the event renamed to "RoleProvisioningSkipped" → red (and UserAuditEventLabelGuardTests red).
    [Fact]
    public void Every_role_audit_event_follows_the_role_snake_case_pattern_and_is_in_the_vocabulary()
    {
        var events = Constants();
        Assert.Contains(RoleAuditEvents.ProvisioningSkipped, events);
        Assert.All(events, name =>
        {
            Assert.Matches(new Regex("^role_[a-z]+(_[a-z]+)*$"), name);
            Assert.True(RoleAuditEvents.Operations.ContainsKey(name), name + " is not in RoleAuditEvents.Operations");
        });
        Assert.Equal("role_provisioning_skipped", RoleAuditEvents.ProvisioningSkipped);
    }

    // Design record 01 pin — sabotage: the withdrawal event added to Operations (T-4 sabotage) → red.
    [Fact]
    public void The_forwarded_vocabulary_is_exactly_the_five_role_events_and_the_skip()
    {
        Assert.Equal(
            ["role_created", "role_deleted", "role_permission_granted", "role_permission_revoked", "role_provisioning_skipped", "role_updated"],
            RoleAuditEvents.Operations.Keys.Order(StringComparer.Ordinal).ToArray());
        Assert.Equal(15, RoleAuditEvents.Operations[RoleAuditEvents.ProvisioningSkipped]);
    }
}
