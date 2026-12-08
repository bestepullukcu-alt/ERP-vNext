using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Rules;
using Xunit;

namespace Diten.InventoryService.Tests.Barcode;

/// <summary>
/// MOD-0182 DL-3 — the session gate's pure rules (<see cref="ScanSessionRules"/>; pack §8.7, CCC-79). The same rules through the real MOD-0178
/// / MOD-0181 confirmations are in <c>BarcodeSessionGateTests</c>.
/// </summary>
public sealed class BarcodeSessionRulesTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 7, 10, 0, 0, TimeSpan.Zero);
    private static readonly Guid User = Guid.NewGuid();
    private static readonly Guid Task = Guid.NewGuid();
    private static readonly Guid Bin = Guid.NewGuid();
    private static readonly Guid OtherBin = Guid.NewGuid();

    private static ScanEvent Event(ScanContextKind kind, ScanStep step, ScanOutcome outcome = ScanOutcome.Accepted, string? reason = null, Guid? user = null,
        Guid? refId = null, string? lineRef = null, Guid? bin = null, int minutesAgo = 1)
        => new()
        {
            Id = Guid.NewGuid(),
            UserId = user ?? User,
            Context = new ScanContext { Kind = kind, Step = step, RefId = refId ?? Task, LineRef = lineRef },
            Resolved = new ScanResolved { LocationId = step == ScanStep.Location ? bin ?? Bin : null },
            Outcome = outcome,
            ReasonCode = reason,
            ReceivedAt = Now.AddMinutes(-minutesAgo)
        };

    private static ScanSessionVerdict Evaluate(IEnumerable<ScanEvent> events, ScanSessionTargetKind kind = ScanSessionTargetKind.PutawayConfirmation,
        string? lineRef = null, Guid? bin = null, IReadOnlyDictionary<Guid, ScanOverride>? overrides = null, int maxMinutes = 30)
        => ScanSessionRules.Evaluate(events, overrides ?? new Dictionary<Guid, ScanOverride>(), User, kind, Task, lineRef, bin ?? Bin, Now, maxMinutes);

    private static readonly string Uuid = Guid.NewGuid().ToString("D");

    [Theory]
    [InlineData(false, null, ScanGateEntry.Open)]
    [InlineData(false, "", ScanGateEntry.Open)]
    [InlineData(false, "SCAN-0001", ScanGateEntry.Open)]
    [InlineData(false, "scan-session:abc", ScanGateEntry.Invalid)]
    [InlineData(false, "scan-session:", ScanGateEntry.Invalid)]
    [InlineData(true, null, ScanGateEntry.Required)]
    [InlineData(true, "", ScanGateEntry.Required)]
    [InlineData(true, "   ", ScanGateEntry.Required)]
    [InlineData(true, "SCAN-0001", ScanGateEntry.Invalid)]
    [InlineData(true, "scan-session:abc", ScanGateEntry.Invalid)]
    public void The_entry_rule_follows_the_setting_and_the_prefix_CCC79(bool scanRequired, string? scanRef, ScanGateEntry expected)
        => Assert.Equal(expected, ScanSessionRules.Entry(scanRequired, scanRef));

    [Fact]
    public void A_prefixed_uuid_is_a_session_in_either_mode_and_only_in_the_canonical_form()
    {
        Assert.Equal(ScanGateEntry.Session, ScanSessionRules.Entry(false, "scan-session:" + Uuid));
        Assert.Equal(ScanGateEntry.Session, ScanSessionRules.Entry(true, " scan-session:" + Uuid.ToUpperInvariant() + " "));
        Assert.Equal(ScanGateEntry.Invalid, ScanSessionRules.Entry(true, "scan-session:" + Guid.Parse(Uuid).ToString("N")));
        Assert.Equal(ScanGateEntry.Invalid, ScanSessionRules.Entry(false, "scan-session:{" + Uuid + "}"));
        Assert.True(ScanSessionRules.TryParseSession(ScanSessionRules.ScanRef(Guid.Parse(Uuid)), out var id));
        Assert.Equal(Guid.Parse(Uuid), id);
    }

    [Fact]
    public void A_putaway_session_with_product_and_bin_taken_is_valid_and_counts_only_the_users_events_of_the_task()
    {
        var product = Event(ScanContextKind.Putaway, ScanStep.Product, minutesAgo: 3);
        var bin = Event(ScanContextKind.Putaway, ScanStep.Location, minutesAgo: 2);
        var someoneElse = Event(ScanContextKind.Putaway, ScanStep.Location, ScanOutcome.Rejected, ScanReasonCodes.UnknownBarcode, user: Guid.NewGuid());
        var otherTask = Event(ScanContextKind.Putaway, ScanStep.Location, ScanOutcome.Rejected, ScanReasonCodes.UnknownBarcode, refId: Guid.NewGuid());

        var verdict = Evaluate([product, bin, someoneElse, otherTask]);
        Assert.True(verdict.IsValid);
        Assert.Equal([product.Id, bin.Id], verdict.ScanIds);
        Assert.Null(verdict.LocationOverride);
    }

    [Fact]
    public void No_own_event_a_missing_step_and_a_step_whose_last_event_is_not_taken_are_refused()
    {
        Assert.Equal(ScanSessionFault.NoOwnEvent, Evaluate([Event(ScanContextKind.Putaway, ScanStep.Product, user: Guid.NewGuid())]).Fault);
        Assert.Equal(ScanSessionFault.NoOwnEvent, Evaluate([Event(ScanContextKind.Pick, ScanStep.Product), Event(ScanContextKind.Pick, ScanStep.Location)]).Fault);
        // S-42a: the bin step is required
        Assert.Equal(ScanSessionFault.StepMissing, Evaluate([Event(ScanContextKind.Putaway, ScanStep.Product)]).Fault);
        Assert.Equal(ScanSessionFault.StepMissing, Evaluate([Event(ScanContextKind.Putaway, ScanStep.Location)]).Fault);

        var rejectedLast = Evaluate([Event(ScanContextKind.Putaway, ScanStep.Product, minutesAgo: 3),
            Event(ScanContextKind.Putaway, ScanStep.Location, minutesAgo: 2), Event(ScanContextKind.Putaway, ScanStep.Product, ScanOutcome.Rejected, ScanReasonCodes.WrongProduct)]);
        Assert.Equal(ScanSessionFault.StepNotTaken, rejectedLast.Fault);
        // a re-scan after the rejection is the step's last event
        Assert.True(Evaluate([Event(ScanContextKind.Putaway, ScanStep.Product, ScanOutcome.Rejected, ScanReasonCodes.WrongProduct, minutesAgo: 4),
            Event(ScanContextKind.Putaway, ScanStep.Product, minutesAgo: 3), Event(ScanContextKind.Putaway, ScanStep.Location, minutesAgo: 2)]).IsValid);
        // another scanned step (a lot) whose last event is not taken refuses too
        Assert.Equal(ScanSessionFault.StepNotTaken, Evaluate([Event(ScanContextKind.Putaway, ScanStep.Product, minutesAgo: 3),
            Event(ScanContextKind.Putaway, ScanStep.Location, minutesAgo: 2), Event(ScanContextKind.Putaway, ScanStep.Lot, ScanOutcome.Rejected, ScanReasonCodes.DifferentLot)]).Fault);
    }

    [Fact]
    public void An_overridden_wrong_location_is_taken_and_handed_back_an_open_one_is_not()
    {
        var product = Event(ScanContextKind.Putaway, ScanStep.Product, minutesAgo: 3);
        var wrong = Event(ScanContextKind.Putaway, ScanStep.Location, ScanOutcome.Warning, ScanReasonCodes.WrongLocation, bin: OtherBin, minutesAgo: 2);
        Assert.Equal(ScanSessionFault.StepNotTaken, Evaluate([product, wrong], bin: OtherBin).Fault);

        var approval = new ScanOverride { ScanId = wrong.Id, SupervisorName = "Ayşe Demir", ApprovedAt = Now.AddMinutes(-1) };
        var verdict = Evaluate([product, wrong], bin: OtherBin, overrides: new Dictionary<Guid, ScanOverride> { [wrong.Id] = approval });
        Assert.True(verdict.IsValid);
        Assert.Same(approval, verdict.LocationOverride);
        // S-44b: the confirmation's bin must be the bin that was read
        Assert.Equal(ScanSessionFault.OtherBin, Evaluate([product, wrong], bin: Bin, overrides: new Dictionary<Guid, ScanOverride> { [wrong.Id] = approval }).Fault);
    }

    [Fact]
    public void The_three_code_exception_PRODUCT_NOT_VERIFIABLE_everywhere_and_LOT_EXPIRED_LOT_RECALLED_only_in_a_count()
    {
        // S-44c
        foreach (var kind in new[] { ScanSessionTargetKind.PutawayConfirmation, ScanSessionTargetKind.PickConfirmation, ScanSessionTargetKind.CountEntry })
        {
            var context = ScanSessionRules.ContextOf(kind);
            Assert.True(Evaluate([Event(context, ScanStep.Location, minutesAgo: 3),
                Event(context, ScanStep.Product, ScanOutcome.Warning, ScanReasonCodes.ProductNotVerifiable, minutesAgo: 2)], kind, lineRef: null).IsValid, kind.ToString());
        }

        // S-45b
        foreach (var code in new[] { ScanReasonCodes.LotExpired, ScanReasonCodes.LotRecalled })
        {
            Assert.True(Evaluate([Event(ScanContextKind.Count, ScanStep.Location, minutesAgo: 3),
                Event(ScanContextKind.Count, ScanStep.Product, ScanOutcome.Warning, code, minutesAgo: 2)], ScanSessionTargetKind.CountEntry).IsValid, code);
            Assert.False(Evaluate([Event(ScanContextKind.Pick, ScanStep.Location, minutesAgo: 3),
                Event(ScanContextKind.Pick, ScanStep.Product, ScanOutcome.Warning, code, minutesAgo: 2)], ScanSessionTargetKind.PickConfirmation).IsValid, code);
        }

        // every other warning is not taken
        Assert.Equal(ScanSessionFault.StepNotTaken, Evaluate([Event(ScanContextKind.Count, ScanStep.Location, minutesAgo: 3),
            Event(ScanContextKind.Count, ScanStep.Product, ScanOutcome.Warning, ScanReasonCodes.SerialDuplicate, minutesAgo: 2)], ScanSessionTargetKind.CountEntry).Fault);
    }

    [Fact]
    public void A_count_line_counts_events_of_its_line_or_without_a_line_and_the_newest_event_must_be_fresh()
    {
        var location = Event(ScanContextKind.Count, ScanStep.Location, minutesAgo: 3);
        var product = Event(ScanContextKind.Count, ScanStep.Product, lineRef: "L-1", minutesAgo: 2);
        Assert.True(Evaluate([location, product], ScanSessionTargetKind.CountEntry, lineRef: "l-1").IsValid);
        Assert.Equal(ScanSessionFault.StepMissing, Evaluate([location, product], ScanSessionTargetKind.CountEntry, lineRef: "L-2").Fault);
        // a found line (no line yet) does not count events of an existing line
        Assert.Equal(ScanSessionFault.StepMissing, Evaluate([location, product], ScanSessionTargetKind.CountFoundLine).Fault);

        // S-W2: the newest counted event older than the setting
        Assert.True(Evaluate([Event(ScanContextKind.Putaway, ScanStep.Product, minutesAgo: 50), Event(ScanContextKind.Putaway, ScanStep.Location, minutesAgo: 30)]).IsValid);
        Assert.Equal(ScanSessionFault.TooOld, Evaluate([Event(ScanContextKind.Putaway, ScanStep.Product, minutesAgo: 50),
            Event(ScanContextKind.Putaway, ScanStep.Location, minutesAgo: 31)]).Fault);
        Assert.True(Evaluate([Event(ScanContextKind.Putaway, ScanStep.Product, minutesAgo: 50), Event(ScanContextKind.Putaway, ScanStep.Location, minutesAgo: 31)], maxMinutes: 60).IsValid);
    }
}
