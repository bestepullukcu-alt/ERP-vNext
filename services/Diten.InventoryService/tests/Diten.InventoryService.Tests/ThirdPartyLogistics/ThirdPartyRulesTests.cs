using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;
using Xunit;

namespace Diten.InventoryService.Tests.ThirdPartyLogistics;

/// <summary>
/// MOD-0179 DL-1 — the pure rules (pack §4.1.1, §4.2, §4.3, §8.2, §8.10.1, §12): the state machines, the reason, the thresholds and their
/// Q-6 defaults, the v1.0 channel-type gate, the outbound URL (SSRF shape, WP B-7) and the single stock location rule.
/// </summary>
public sealed class ThirdPartyRulesTests
{
    // ── AC-4: state machines and the reason ──────────────────────────────────────────────────────────────

    [Fact]
    public void AC4_the_partner_goes_Active_to_Suspended_and_back_and_nowhere_else()
    {
        Assert.True(ThirdPartyPartnerRules.CanSuspend(ThirdPartyPartnerStatus.Active));
        Assert.False(ThirdPartyPartnerRules.CanSuspend(ThirdPartyPartnerStatus.Suspended));
        Assert.True(ThirdPartyPartnerRules.CanActivate(ThirdPartyPartnerStatus.Suspended));
        Assert.False(ThirdPartyPartnerRules.CanActivate(ThirdPartyPartnerStatus.Active));
        Assert.Equal(["Active", "Suspended"], Enum.GetNames<ThirdPartyPartnerStatus>()); // no Deleted state
    }

    [Fact]
    public void AC4_the_channel_goes_Open_to_Closed_and_back_and_nowhere_else()
    {
        Assert.True(ThirdPartyChannelRules.CanClose(ThirdPartyChannelStatus.Open));
        Assert.False(ThirdPartyChannelRules.CanClose(ThirdPartyChannelStatus.Closed));
        Assert.True(ThirdPartyChannelRules.CanOpen(ThirdPartyChannelStatus.Closed));
        Assert.False(ThirdPartyChannelRules.CanOpen(ThirdPartyChannelStatus.Open));
        Assert.Equal(["Open", "Closed"], Enum.GetNames<ThirdPartyChannelStatus>());
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("         ", false)]
    [InlineData("123456789", false)]
    [InlineData("1234567890", true)]
    [InlineData("  1234567890  ", true)]
    public void AC4_a_reason_is_10_to_500_characters_after_trim(string? raw, bool accepted)
    {
        Assert.Equal(accepted, ThirdPartyPartnerRules.Reason(raw) is not null);
        Assert.NotNull(ThirdPartyPartnerRules.Reason(new string('x', 500)));
        Assert.Null(ThirdPartyPartnerRules.Reason(new string('x', 501)));
        Assert.Equal("1234567890", ThirdPartyPartnerRules.Reason("  1234567890  "));
    }

    [Fact]
    public void AC4_v1_0_creates_API_channels_only()
    {
        Assert.True(ThirdPartyChannelRules.IsEnabled(ThirdPartyChannelType.Api));
        Assert.False(ThirdPartyChannelRules.IsEnabled(ThirdPartyChannelType.File));
        Assert.False(ThirdPartyChannelRules.IsEnabled(ThirdPartyChannelType.Edi));
    }

    // ── AC-19: thresholds ────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC19_the_defaults_are_the_owner_decision_Q6()
    {
        var defaults = ThirdPartyThresholdRules.Defaults();
        Assert.Equal(120, defaults.ShipmentConfirmMaxMinutes);
        Assert.Equal(240, defaults.ReceiptConfirmMaxMinutes);
        Assert.Equal(26, defaults.StockReportMaxAgeHours);
        Assert.Null(defaults.StockReportExpectedLocalTime);
        Assert.Equal(1.0m, defaults.ErrorRateTargetPercent);
        Assert.Null(ThirdPartyThresholdRules.Error(defaults.ShipmentConfirmMaxMinutes, defaults.ReceiptConfirmMaxMinutes, defaults.StockReportMaxAgeHours,
            defaults.StockReportExpectedLocalTime, defaults.ErrorRateTargetPercent));
    }

    [Theory]
    [InlineData(5, 5, 1, null, 0, true)]
    [InlineData(2880, 10080, 168, "23:59", 100, true)]
    [InlineData(120, 240, 26, "06:30", 2.5, true)]
    [InlineData(4, 240, 26, null, 1, false)]
    [InlineData(2881, 240, 26, null, 1, false)]
    [InlineData(120, 4, 26, null, 1, false)]
    [InlineData(120, 10081, 26, null, 1, false)]
    [InlineData(120, 240, 0, null, 1, false)]
    [InlineData(120, 240, 169, null, 1, false)]
    [InlineData(120, 240, 26, "24:00", 1, false)]
    [InlineData(120, 240, 26, "6:30", 1, false)]
    [InlineData(120, 240, 26, null, -0.1, false)]
    [InlineData(120, 240, 26, null, 100.1, false)]
    [InlineData(120, 240, 26, null, 1.25, false)]
    public void AC19_every_threshold_has_its_range(int shipment, int receipt, int reportHours, string? localTime, double errorRate, bool accepted)
        => Assert.Equal(accepted, ThirdPartyThresholdRules.Error(shipment, receipt, reportHours, localTime, (decimal)errorRate) is null);

    // ── AC-61: exactly one active stockable location ─────────────────────────────────────────────────────

    [Theory]
    [InlineData(0, ThirdPartyLocationRuleState.NoStockLocation)]
    [InlineData(1, ThirdPartyLocationRuleState.Valid)]
    [InlineData(2, ThirdPartyLocationRuleState.MultipleStockLocations)]
    [InlineData(7, ThirdPartyLocationRuleState.MultipleStockLocations)]
    public void AC61_a_3PL_warehouse_has_exactly_one_active_stockable_location(int count, ThirdPartyLocationRuleState expected)
    {
        Assert.Equal(expected, ThirdPartyLocationRule.Evaluate(count));
        Assert.Equal(count == 1, ThirdPartyLocationRule.IsValid(count));
    }

    // ── channel settings ─────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("https://api.partner.example/tpl", true)]
    [InlineData("https://api.partner.example:8443/v1/", true)]
    [InlineData("https://8.8.8.8/tpl", true)]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("api.partner.example", false)]
    [InlineData("http://api.partner.example/tpl", false)]
    [InlineData("ftp://api.partner.example/tpl", false)]
    [InlineData("HTTPS://api.partner.example/tpl", false)]
    [InlineData("https://user:pw@api.partner.example/", false)]
    [InlineData("https://api.partner.example/#frag", false)]
    [InlineData("https://localhost/tpl", false)]
    [InlineData("https://LOCALHOST:5067/", false)]
    [InlineData("https://inventory.localhost/", false)]
    [InlineData("https://127.0.0.1/", false)]
    [InlineData("https://127.8.9.10:5000/", false)]
    [InlineData("https://10.0.0.5/", false)]
    [InlineData("https://172.16.0.1/", false)]
    [InlineData("https://172.31.255.254/", false)]
    [InlineData("https://192.168.1.10/", false)]
    [InlineData("https://169.254.169.254/latest/meta-data", false)]
    [InlineData("https://100.64.0.1/", false)]
    [InlineData("https://0.0.0.0/", false)]
    [InlineData("https://[::1]/", false)]
    [InlineData("https://[fe80::1]/", false)]
    [InlineData("https://[fd00::1]/", false)]
    [InlineData("https://[::ffff:10.0.0.1]/", false)]
    public void B7_the_outbound_url_is_https_and_never_a_private_or_local_address(string? url, bool accepted)
        => Assert.Equal(accepted, ThirdPartyChannelRules.OutboundUrlError(url) is null);

    [Fact]
    public void A_public_address_next_to_the_private_ranges_is_accepted()
    {
        Assert.Null(ThirdPartyChannelRules.OutboundUrlError("https://172.32.0.1/"));
        Assert.Null(ThirdPartyChannelRules.OutboundUrlError("https://11.0.0.1/"));
        Assert.Null(ThirdPartyChannelRules.OutboundUrlError("https://[2001:4860:4860::8888]/"));
        Assert.NotNull(ThirdPartyChannelRules.OutboundUrlError("https://" + new string('a', 500) + ".example/"));
    }

    [Fact]
    public void Channel_names_timeouts_secret_names_and_the_inbound_key_shape()
    {
        Assert.Null(ThirdPartyChannelRules.Name(" a "));
        Assert.Equal("ab", ThirdPartyChannelRules.Name(" ab "));
        Assert.NotNull(ThirdPartyChannelRules.Name(new string('n', 80)));
        Assert.Null(ThirdPartyChannelRules.Name(new string('n', 81)));

        Assert.False(ThirdPartyChannelRules.IsTimeout(4));
        Assert.True(ThirdPartyChannelRules.IsTimeout(5));
        Assert.True(ThirdPartyChannelRules.IsTimeout(120));
        Assert.False(ThirdPartyChannelRules.IsTimeout(121));

        Assert.Equal(["ApiKey", "InboundSigningSecret"], ThirdPartyChannelRules.SecretNames(ThirdPartyChannelType.Api, ThirdPartyAuthType.ApiKey));
        Assert.Equal(["OAuthClientSecret", "InboundSigningSecret"], ThirdPartyChannelRules.SecretNames(ThirdPartyChannelType.Api, ThirdPartyAuthType.OAuthClientCredentials));
        Assert.Empty(ThirdPartyChannelRules.SecretNames(ThirdPartyChannelType.File, null));

        Assert.True(ThirdPartyChannelRules.IsInboundKeyId("0123456789ABCDEFGHJKMNPQRS"));
        Assert.False(ThirdPartyChannelRules.IsInboundKeyId("0123456789ABCDEFGHJKMNPQR"));  // 25
        Assert.False(ThirdPartyChannelRules.IsInboundKeyId("0123456789ABCDEFGHIJKLMNOP")); // I, L, O are not in the alphabet
    }

    // ── mappings ─────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC11_a_partner_value_is_1_to_64_characters_and_an_inactive_mapping_is_final()
    {
        Assert.Null(ThirdPartyMappingRules.PartnerValue("  "));
        Assert.Equal("X", ThirdPartyMappingRules.PartnerValue(" X "));
        Assert.NotNull(ThirdPartyMappingRules.PartnerValue(new string('v', 64)));
        Assert.Null(ThirdPartyMappingRules.PartnerValue(new string('v', 65)));

        Assert.True(ThirdPartyMappingRules.CanChange(ThirdPartyMappingStatus.Active));
        Assert.False(ThirdPartyMappingRules.CanChange(ThirdPartyMappingStatus.Inactive));

        Assert.True(ThirdPartyMappingRules.IsStockStatus("Quarantine"));
        Assert.False(ThirdPartyMappingRules.IsStockStatus("quarantine"));
        Assert.Equal(["Available", "QualityInspection", "Quarantine", "Blocked", "InTransit", "Damaged", "Expired"], ThirdPartyMappingRules.StockStatuses);
    }

    [Fact]
    public void Warehouse_lists_are_1_to_20_distinct_ids()
    {
        Assert.False(ThirdPartyPartnerRules.AreWarehouseIds(null));
        Assert.False(ThirdPartyPartnerRules.AreWarehouseIds([]));
        Assert.False(ThirdPartyPartnerRules.AreWarehouseIds([Guid.Empty]));
        var id = Guid.NewGuid();
        Assert.False(ThirdPartyPartnerRules.AreWarehouseIds([id, id]));
        Assert.True(ThirdPartyPartnerRules.AreWarehouseIds([id]));
        Assert.True(ThirdPartyPartnerRules.AreWarehouseIds(Enumerable.Range(0, 20).Select(_ => Guid.NewGuid()).ToList()));
        Assert.False(ThirdPartyPartnerRules.AreWarehouseIds(Enumerable.Range(0, 21).Select(_ => Guid.NewGuid()).ToList()));
    }
}
