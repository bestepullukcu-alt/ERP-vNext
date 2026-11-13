using System.Text.Json.Nodes;
using Diten.InventoryService.Application.Features.Warehouse;
using Xunit;

namespace Diten.InventoryService.Tests.Warehouse;

/// <summary>
/// MOD-0178-FU01 DL-2 (pack §8.7, AC-21 / AC-23) — the additive WMS-BUNDLE / WAREHOUSE-OUTBOUND members and error codes the service writes
/// before the CT contract step publishes them (the CT is the single writer of the contract files; Q-6 / Q-7 come first). Until then:
/// <list type="bullet">
/// <item><see cref="WmsContractHandler"/> validates every warehouse answer against the frozen file after taking out exactly these members — only
/// where they belong (an outbound object / its <c>shipTo</c>) and only as strings, so a JSON null is still a rule-4 violation (S-FU01-21);</item>
/// <item>the error catalogue test expects exactly <see cref="Codes"/> to be the codes the service writes and the catalogue does not list yet.</item>
/// </list>
/// <see cref="WmsContractPendingDl2Tests"/> turns red the day the contract defines any of them: the CT step then empties these lists and the frozen
/// file alone is the measure again.
/// </summary>
public static class WmsContractPendingDl2
{
    /// <summary>Members of an outbound object (<c>OutboundShipmentView</c>, the frozen <c>OutboundShipment</c>).</summary>
    public static readonly string[] OutboundMembers = ["customerRef", "customerAddressId"];

    /// <summary>Members of a <c>shipTo</c> address (pack §4.1a).</summary>
    public static readonly string[] AddressMembers = ["countryName", "cityRef", "district", "districtRef"];

    /// <summary>Members of the create / preview / update request bodies (the Web proxy body test strips them the same way).</summary>
    public static readonly string[] RequestMembers = ["customerRef", "customerAddressId", "removeCustomerRef"];

    /// <summary>The three FU01 codes (r3 F-2 — no <c>WMS_CUSTOMER_DIRECTORY_FORBIDDEN</c>), by their wire value.</summary>
    public static readonly string[] Codes = ["WMS_CUSTOMER_NOT_FOUND", "WMS_CUSTOMER_NOT_ACTIVE", "WMS_CUSTOMER_DIRECTORY_UNAVAILABLE"];

    public static string Strip(string body)
    {
        if (body.Length == 0 || (!body.Contains("\"customer", StringComparison.Ordinal) && !AddressMembers.Any(m => body.Contains($"\"{m}\"", StringComparison.Ordinal))))
            return body;
        JsonNode? root;
        try
        {
            root = JsonNode.Parse(body);
        }
        catch (System.Text.Json.JsonException)
        {
            return body;
        }

        Walk(root);
        return root?.ToJsonString() ?? body;
    }

    private static void Walk(JsonNode? node)
    {
        switch (node)
        {
            case JsonObject o:
                if (o.ContainsKey("outboundId")) Remove(o, OutboundMembers);
                if (o["shipTo"] is JsonObject shipTo) Remove(shipTo, AddressMembers);
                foreach (var child in o.Select(p => p.Value).ToList()) Walk(child);
                break;
            case JsonArray a:
                foreach (var child in a) Walk(child);
                break;
        }
    }

    private static void Remove(JsonObject o, string[] members)
    {
        foreach (var m in members)
        {
            if (o[m] is JsonValue v && v.TryGetValue<string>(out _)) o.Remove(m);
        }
    }
}

public sealed class WmsContractPendingDl2Tests
{
    /// <summary>
    /// The tripwire of the pending lists: none of the DL-2 members is a property anywhere in the frozen WMS-BUNDLE yet, and none of the three codes
    /// is in its catalogue. When the CT step writes them this test fails — empty the lists (and this test) in that same step.
    /// </summary>
    [Fact]
    public void The_contract_does_not_define_the_DL2_members_or_codes_yet()
    {
        var yaml = WmsContract.Yaml;
        var properties = new HashSet<string>(StringComparer.Ordinal);
        Collect(yaml, properties);
        var pending = WmsContractPendingDl2.OutboundMembers.Concat(WmsContractPendingDl2.AddressMembers).Concat(WmsContractPendingDl2.RequestMembers).ToList();
        Assert.All(pending, m => Assert.DoesNotContain(m, properties));
        var catalogue = yaml["components"]!["x-error-codes"]!.AsObject().Select(c => c.Key).ToHashSet(StringComparer.Ordinal);
        Assert.All(WmsContractPendingDl2.Codes, c => Assert.DoesNotContain(c, catalogue));
    }

    /// <summary>The strip removes the named members as strings only; a null member is left in place (rule 4 still bites — S-FU01-21).</summary>
    [Fact]
    public void Strip_takes_out_string_members_only_where_they_belong()
    {
        var stripped = JsonNode.Parse(WmsContractPendingDl2.Strip(
            """{"outboundId":"x","customerRef":"a","customerAddressId":"primary","shipTo":{"name":"n","country":"tr","district":"K","cityRef":"34"},"other":{"customerRef":"keep"}}"""))!;
        Assert.Null(stripped["customerRef"]);
        Assert.Null(stripped["customerAddressId"]);
        Assert.Null(stripped["shipTo"]!["district"]);
        Assert.Null(stripped["shipTo"]!["cityRef"]);
        Assert.Equal("keep", stripped["other"]!["customerRef"]!.GetValue<string>());
        var withNull = JsonNode.Parse(WmsContractPendingDl2.Strip("""{"outboundId":"x","customerRef":null}"""))!.AsObject();
        Assert.True(withNull.ContainsKey("customerRef"));
    }

    private static void Collect(JsonNode? node, HashSet<string> into)
    {
        switch (node)
        {
            case JsonObject o:
                if (o["properties"] is JsonObject props)
                {
                    foreach (var p in props) into.Add(p.Key);
                }

                foreach (var p in o) Collect(p.Value, into);
                break;
            case JsonArray a:
                foreach (var c in a) Collect(c, into);
                break;
        }
    }
}
