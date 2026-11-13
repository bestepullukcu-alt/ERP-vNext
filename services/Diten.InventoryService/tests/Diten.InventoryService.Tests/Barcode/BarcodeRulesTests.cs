using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Rules;
using Xunit;

namespace Diten.InventoryService.Tests.Barcode;

/// <summary>
/// MOD-0182 DL-1 — the pure rules (pack §17 "Birim"): the device state machine, the context comparison table of §8.4 row by row, the
/// overridability matrix (only Putaway × WRONG_LOCATION × Warning), the PIN weakness rules, the health computation and the setting ranges.
/// </summary>
public sealed class BarcodeRulesTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 13, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public void The_device_state_machine_is_pending_active_blocked_active_and_nothing_else()
    {
        Assert.True(ScanDeviceRules.CanActivate(ScanDeviceStatus.Pending));
        Assert.True(ScanDeviceRules.CanActivate(ScanDeviceStatus.Blocked));
        Assert.False(ScanDeviceRules.CanActivate(ScanDeviceStatus.Active));
        Assert.True(ScanDeviceRules.CanDeactivate(ScanDeviceStatus.Active));
        Assert.False(ScanDeviceRules.CanDeactivate(ScanDeviceStatus.Pending));
        Assert.False(ScanDeviceRules.CanDeactivate(ScanDeviceStatus.Blocked));
        Assert.True(ScanDeviceRules.IsReactivation(ScanDeviceStatus.Blocked));
        Assert.False(ScanDeviceRules.IsReactivation(ScanDeviceStatus.Pending));
        Assert.True(ScanDeviceRules.CanPair(ScanDeviceStatus.Pending));
        Assert.True(ScanDeviceRules.CanPair(ScanDeviceStatus.Active));
        Assert.False(ScanDeviceRules.CanPair(ScanDeviceStatus.Blocked));

        Assert.Equal("Raf 7", ScanDeviceRules.Name("  Raf 7 "));
        Assert.Null(ScanDeviceRules.Name("A"));
        Assert.Null(ScanDeviceRules.Name(new string('x', 81)));
        Assert.True(ScanDeviceRules.IsInstallationId("a1b2-c3d4_e5.f6:g7"));
        Assert.False(ScanDeviceRules.IsInstallationId("short"));
        Assert.False(ScanDeviceRules.IsInstallationId("has space 123"));
        Assert.Null(ScanDeviceRules.Reason("kisa"));
        Assert.Equal("on karakterlik", ScanDeviceRules.Reason(" on karakterlik "));
    }

    [Fact]
    public void Only_a_putaway_wrong_location_warning_is_overridable()
    {
        foreach (var kind in Enum.GetValues<ScanContextKind>())
        foreach (var outcome in Enum.GetValues<ScanOutcome>())
        foreach (var reason in ScanReasonCodes.All.Append(null))
        {
            var expected = kind == ScanContextKind.Putaway && outcome == ScanOutcome.Warning && reason == ScanReasonCodes.WrongLocation;
            Assert.Equal(expected, ScanContextRules.IsOverridable(kind, outcome, reason));
        }
    }

    [Fact]
    public void The_context_table_of_pack_8_4_row_by_row()
    {
        var suggested = Guid.NewGuid();
        var other = Guid.NewGuid();

        // Putaway — with a suggestion
        Assert.Equal(ScanVerdict.Accepted, ScanContextRules.PutawayLocation(suggested, suggested, true));
        Assert.Equal(new ScanVerdict(ScanOutcome.Warning, ScanReasonCodes.WrongLocation, true), ScanContextRules.PutawayLocation(suggested, other, true));
        Assert.Equal(new ScanVerdict(ScanOutcome.Rejected, ScanReasonCodes.WrongLocation, false), ScanContextRules.PutawayLocation(suggested, other, false));
        Assert.Equal(new ScanVerdict(ScanOutcome.Rejected, ScanReasonCodes.WrongLocation, false), ScanContextRules.PutawayLocation(suggested, suggested, false));
        // Putaway — without a suggestion: no warning exists
        Assert.Equal(ScanVerdict.Accepted, ScanContextRules.PutawayLocation(null, other, true));
        Assert.Equal(new ScanVerdict(ScanOutcome.Rejected, ScanReasonCodes.WrongLocation, false), ScanContextRules.PutawayLocation(null, other, false));

        // Pick and Count: another bin is rejected, never overridable
        Assert.Equal(ScanVerdict.Accepted, ScanContextRules.PickLocation(suggested, suggested));
        Assert.Equal(new ScanVerdict(ScanOutcome.Rejected, ScanReasonCodes.WrongLocation, false), ScanContextRules.PickLocation(suggested, other));
        Assert.Equal(ScanVerdict.Accepted, ScanContextRules.CountLocation(true));
        Assert.Equal(new ScanVerdict(ScanOutcome.Rejected, ScanReasonCodes.WrongLocation, false), ScanContextRules.CountLocation(false));

        // Product
        foreach (var kind in Enum.GetValues<ScanContextKind>())
        {
            Assert.Equal(ScanVerdict.Accepted, ScanContextRules.Product(kind, "G", "G"));
            Assert.Equal(new ScanVerdict(ScanOutcome.Rejected, ScanReasonCodes.WrongProduct, false), ScanContextRules.Product(kind, "G", "H"));
            Assert.Equal(new ScanVerdict(ScanOutcome.Warning, ScanReasonCodes.ProductNotVerifiable, false), ScanContextRules.Product(kind, "G", null));
            Assert.Equal(new ScanVerdict(ScanOutcome.Rejected, ScanReasonCodes.ProductNotVerifiable, false), ScanContextRules.Product(kind, null, "G"));

            // Lot: recall → expiry → data mismatch → the context's lot; none overridable
            Assert.Equal(ScanReasonCodes.LotRecalled, ScanContextRules.Lot(kind, true, true, true, false).ReasonCode);
            Assert.Equal(ScanReasonCodes.LotExpired, ScanContextRules.Lot(kind, false, true, true, false).ReasonCode);
            Assert.Equal(ScanReasonCodes.LotDataMismatch, ScanContextRules.Lot(kind, false, false, true, false).ReasonCode);
            Assert.Equal(new ScanVerdict(ScanOutcome.Rejected, ScanReasonCodes.DifferentLot, false), ScanContextRules.Lot(kind, false, false, false, false));
            Assert.Equal(ScanVerdict.Accepted, ScanContextRules.Lot(kind, false, false, false, true));

            Assert.Equal(new ScanVerdict(ScanOutcome.Warning, ScanReasonCodes.SerialDuplicate, false), ScanContextRules.Serial(kind, true));
            Assert.Equal(ScanVerdict.Accepted, ScanContextRules.Serial(kind, false));
        }

        // the device's state as a scan result
        var warehouse = Guid.NewGuid();
        Assert.Null(ScanContextRules.Device(ScanContextKind.Pick, ScanDeviceStatus.Active, null, warehouse));
        Assert.Null(ScanContextRules.Device(ScanContextKind.Pick, ScanDeviceStatus.Active, warehouse, warehouse));
        Assert.Equal(ScanReasonCodes.DevicePending, ScanContextRules.Device(ScanContextKind.Pick, ScanDeviceStatus.Pending, null, warehouse)!.ReasonCode);
        Assert.Equal(ScanReasonCodes.DeviceBlocked, ScanContextRules.Device(ScanContextKind.Pick, ScanDeviceStatus.Blocked, null, warehouse)!.ReasonCode);
        Assert.Equal(ScanReasonCodes.DeviceWrongWarehouse, ScanContextRules.Device(ScanContextKind.Pick, ScanDeviceStatus.Active, Guid.NewGuid(), warehouse)!.ReasonCode);

        // steps and the raw value
        Assert.True(ScanContextRules.IsStepOf(ScanContextKind.Putaway, ScanStep.Location));
        Assert.False(ScanContextRules.IsStepOf(ScanContextKind.Putaway, ScanStep.Serial));
        Assert.False(ScanContextRules.IsStepOf(ScanContextKind.Count, ScanStep.Package));
        Assert.True(ScanContextRules.IsRawValue("]d2" + "X" + ScanContextRules.GroupSeparator + "Y"));
        Assert.False(ScanContextRules.IsRawValue(""));
        Assert.False(ScanContextRules.IsRawValue("A\tB"));
        Assert.False(ScanContextRules.IsRawValue(new string('9', 501)));
        Assert.False(ScanContextRules.IsManualNote(ManualReasonCode.Other, null));
        Assert.False(ScanContextRules.IsManualNote(ManualReasonCode.Other, "kisa"));
        Assert.True(ScanContextRules.IsManualNote(ManualReasonCode.Other, "etiket yirtik, okunmuyor"));
        Assert.True(ScanContextRules.IsManualNote(ManualReasonCode.NoLabel, null));
    }

    [Theory]
    [InlineData("4827", true)]
    [InlineData("86429753", true)]
    [InlineData("1111", false)]
    [InlineData("00000000", false)]
    [InlineData("1234", false)]
    [InlineData("456789", false)]
    [InlineData("4321", false)]
    [InlineData("987654", false)]
    [InlineData("123", false)]
    [InlineData("123456789", false)]
    [InlineData("12a4", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void A_pin_is_four_to_eight_digits_and_not_a_repeated_digit_or_a_run(string? pin, bool acceptable)
        => Assert.Equal(acceptable, SupervisorPinRules.IsAcceptable(pin));

    [Fact]
    public void A_pin_hash_is_a_salted_pbkdf2_of_at_least_one_hundred_thousand_rounds_and_verifies_only_its_own_pin()
    {
        Assert.True(SupervisorPinRules.Iterations >= SupervisorPinRules.MinIterations);
        Assert.Equal(100_000, SupervisorPinRules.MinIterations);
        var first = SupervisorPinHasher.Hash("4827");
        var second = SupervisorPinHasher.Hash("4827");
        Assert.NotEqual(first.Hash, second.Hash); // salted
        Assert.True(first.Iterations >= 100_000);
        var record = new SupervisorPin { PinHash = first.Hash, Salt = first.Salt, Iterations = first.Iterations };
        Assert.True(SupervisorPinHasher.Verify(record, "4827"));
        Assert.False(SupervisorPinHasher.Verify(record, "4828"));
        Assert.True(SupervisorPinRules.IsValidAt(Now.AddSeconds(1), Now));
        Assert.False(SupervisorPinRules.IsValidAt(Now, Now));
        Assert.True(SupervisorPinRules.IsLockedAt(Now.AddSeconds(1), Now));
        Assert.False(SupervisorPinRules.IsLockedAt(Now, Now));
        Assert.False(SupervisorPinRules.IsLockedAt(null, Now));

        var secret = BarcodeSecrets.New();
        Assert.True(BarcodeSecrets.IsShaped(secret));
        Assert.True(BarcodeSecrets.Matches(BarcodeSecrets.Hash(secret), secret));
        Assert.False(BarcodeSecrets.Matches(BarcodeSecrets.Hash(secret), BarcodeSecrets.New()));
        Assert.False(BarcodeSecrets.Matches(null, secret)); // a device without a key accepts none
    }

    [Fact]
    public void Health_is_silence_low_battery_and_a_recent_pin_lock_against_the_thresholds()
    {
        var device = new ScanDevice { LastSeenAt = Now.AddHours(-25), BatteryPercent = 15, BatteryReportedAt = Now.AddHours(-1) };
        Assert.Equal(new ScanDeviceHealth(true, true, false), ScanDeviceRules.Health(device, 24, 20, null, Now));
        Assert.Equal(new ScanDeviceHealth(false, true, false), ScanDeviceRules.Health(device, 48, 20, null, Now));
        Assert.Equal(new ScanDeviceHealth(false, false, false), ScanDeviceRules.Health(device, 48, 15, null, Now));
        Assert.Equal(new ScanDeviceHealth(false, false, true), ScanDeviceRules.Health(device, 48, 15, Now.AddHours(-47), Now));
        Assert.Equal(new ScanDeviceHealth(false, false, false), ScanDeviceRules.Health(device, 48, 15, Now.AddHours(-49), Now));
        // never seen: not silent
        Assert.Equal(new ScanDeviceHealth(false, false, false), ScanDeviceRules.Health(new ScanDevice(), 24, 20, null, Now));
        // an old battery report is no low battery
        var stale = new ScanDevice { LastSeenAt = Now, BatteryPercent = 5, BatteryReportedAt = Now.AddHours(-30) };
        Assert.False(ScanDeviceRules.Health(stale, 24, 20, null, Now).LowBattery);
    }

    [Fact]
    public void The_setting_defaults_and_ranges_are_pack_4_4()
    {
        var d = BarcodeSettingsRules.Defaults();
        Assert.Equal((24, 20, 3, 5, 90, 30, 0), (d.SilentDeviceHours, d.LowBatteryPercent, d.PinMaxAttempts, d.PinLockMinutes, d.PinValidityDays, d.ScanSessionMaxMinutes, d.Version));
        Assert.Null(BarcodeSettingsRules.RangeError(1, 1, 1, 1, 1, 1));
        Assert.Null(BarcodeSettingsRules.RangeError(720, 90, 10, 1440, 365, 480));
        Assert.Contains("silentDeviceHours", BarcodeSettingsRules.RangeError(721, 90, 10, 1440, 365, 480));
        Assert.Contains("lowBatteryPercent", BarcodeSettingsRules.RangeError(720, 0, 10, 1440, 365, 480));
        Assert.Contains("pinMaxAttempts", BarcodeSettingsRules.RangeError(720, 90, 11, 1440, 365, 480));
        Assert.Contains("pinLockMinutes", BarcodeSettingsRules.RangeError(720, 90, 10, 0, 365, 480));
        Assert.Contains("pinValidityDays", BarcodeSettingsRules.RangeError(720, 90, 10, 1440, 366, 480));
        Assert.Contains("scanSessionMaxMinutes", BarcodeSettingsRules.RangeError(720, 90, 10, 1440, 365, 0));
    }
}
