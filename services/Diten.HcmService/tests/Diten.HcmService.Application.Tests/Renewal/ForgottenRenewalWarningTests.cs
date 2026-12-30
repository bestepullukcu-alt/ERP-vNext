using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Diten.HcmService.Application.Tests.Renewal;

/// <summary>Ek-5 — after a change of the keys the start says how many records nothing will renew, and the end of a renewal what is left.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class ForgottenRenewalWarningTests(HcmReplicaSetFixture mongo)
{
    [Fact]
    public async Task Records_of_an_older_key_are_counted_at_the_start_while_the_renewal_is_off()
    {
        var world = await new RenewalWorld(mongo, "hcm_forgotten").WriteOlderRecordsAsync();
        // The first start with the new keys records their first use; nothing may be written with them before.
        await using (var first = world.Service(renew: false))
        {
            Assert.Null(first.StartError());
        }

        // This draft is encrypted with the current key; only its digests are older.
        var onlyDigestOlder = new Dictionary<string, string?>(world.NewKeys) { [EmployeeProtectionSettings.CurrentDigestKeyVersion] = "k1" };
        await world.AddDraftsAsync(1, keys: onlyDigestOlder);

        await using var service = world.Service(renew: false);
        Assert.Null(service.StartError());

        var warning = Assert.Single(RenewalWorld.Lines(service.Logs, LogLevel.Warning, RenewalWorld.ForgottenLine));
        // Two drafts of the older key, the deleted one included, and the one with older digests; the history rows of two edits.
        Assert.Contains(
            "hcm_employee_draft_sessions: 3, hcm_employees: 1, hcm_employee_change_history: 2",
            warning.Message,
            StringComparison.Ordinal);
        foreach (var hidden in new[] { world.Tenant.ToString("D"), world.DraftId.ToString("D"), world.EmployeeId.ToString("D"), "k1", "k2", RenewalWorld.Values.PersonalEmail! })
        {
            Assert.DoesNotContain(hidden, warning.Message, StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task There_is_no_warning_without_older_records_or_while_the_renewal_is_on()
    {
        var world = await new RenewalWorld(mongo, "hcm_not_forgotten").WriteOlderRecordsAsync();
        await using (var before = world.Service(renew: false, world.OlderKeys))
        {
            Assert.Null(before.StartError());
            Assert.Empty(RenewalWorld.Lines(before.Logs, LogLevel.Warning, RenewalWorld.ForgottenLine));
        }

        var renewing = await world.RenewAsync();

        Assert.Empty(RenewalWorld.Lines(renewing, LogLevel.Warning, RenewalWorld.ForgottenLine));
        var finished = Assert.Single(RenewalWorld.Lines(renewing, LogLevel.Information, RenewalWorld.FinishLine));
        Assert.Contains("hcm_employee_draft_sessions: 0, hcm_employees: 0, hcm_employee_change_history: 0", finished.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_record_that_was_left_out_is_still_counted_at_the_end()
    {
        var world = await new RenewalWorld(mongo, "hcm_forgotten_broken").WriteOlderRecordsAsync();
        await world.BreakAsync(world.DeletedDraftId);

        var logs = await world.RenewAsync();

        var finished = Assert.Single(RenewalWorld.Lines(logs, LogLevel.Information, RenewalWorld.FinishLine));
        Assert.Contains("hcm_employee_draft_sessions: 1, hcm_employees: 0, hcm_employee_change_history: 0", finished.Message, StringComparison.Ordinal);
    }
}
