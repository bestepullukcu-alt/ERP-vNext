using System.Net;
using System.Text.Json;
using Xunit;
using Kit = Diten.MdmService.Api.Tests.LegalEntityApprovalBackfillHttpKit;

namespace Diten.MdmService.Api.Tests;

/// <summary>
/// MOD-0220 §22.4 AC-T3 / AC-T4 (MDM WP part) consumer read-form test (MDM-0220-DL1, F-13): the body comes from the real
/// Api over HTTP (the production MVC pipeline with its own JSON settings — Program.cs <c>AddControllers()</c>), never a
/// hand-written JSON and never a serializer configured here. It is read back in the two forms the contract §3 lists:
/// (a) typed, into a record shaped like the consumers' own DTOs (six members, no approvalStatus; unknown members ignored);
/// (b) by name, with the same JsonValueKind as before, and approvalStatus as a non-empty string.
/// </summary>
[Collection(MdmHttpCollection.Name)]
public sealed class LegalEntityLookupConsumerReadFormTests(MdmHttpHost host)
{
    private static readonly JsonSerializerOptions ConsumerOptions = new(JsonSerializerDefaults.Web);

    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _user = Guid.NewGuid();

    [Fact]
    public async Task Lookup_validation_body_reads_in_both_consumer_forms()
    {
        var row = Kit.NewRow(_tenant, 4, 3, displayName: "Consumer display");
        await Kit.InsertAsync(host.Database, row);

        var response = await host.Client(host.Token(_tenant, _user, Kit.Read))
            .GetAsync($"/api/legal-entities/{row.Id}/lookup-validation");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        AssertTyped(JsonSerializer.Deserialize<Envelope<ConsumerLookup>>(body, ConsumerOptions)!.Data, row);
        using var document = JsonDocument.Parse(body);
        AssertByName(document.RootElement.GetProperty("data"), row);
    }

    [Fact]
    public async Task Lookup_list_item_reads_in_both_consumer_forms()
    {
        var tenant = Guid.NewGuid();
        var row = Kit.NewRow(tenant, 4, 3, displayName: "Consumer list display");
        await Kit.InsertAsync(host.Database, row);

        var response = await host.Client(host.Token(tenant, _user, Kit.Read)).GetAsync("/api/legal-entities/lookup");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        var typed = Assert.Single(JsonSerializer.Deserialize<Envelope<List<ConsumerLookup>>>(body, ConsumerOptions)!.Data);
        AssertTyped(typed, row);
        using var document = JsonDocument.Parse(body);
        AssertByName(Assert.Single(document.RootElement.GetProperty("data").EnumerateArray()), row);
    }

    private static void AssertTyped(ConsumerLookup typed, Kit.Row row)
    {
        Assert.Equal(row.Id, typed.LegalEntityId);
        Assert.Equal(row.Code, typed.Code);
        Assert.Equal(row.LegalName, typed.LegalName);
        Assert.Equal(row.DisplayName, typed.DisplayName);
        Assert.Equal("ACTIVE", typed.LifecycleState);
        Assert.True(typed.Referenceable);
    }

    private static void AssertByName(JsonElement data, Kit.Row row)
    {
        Assert.True(data.TryGetProperty("legalEntityId", out var id));
        Assert.Equal(JsonValueKind.String, id.ValueKind);
        Assert.Equal(row.Id, id.GetGuid());
        Assert.True(data.TryGetProperty("code", out var code));
        Assert.Equal(JsonValueKind.String, code.ValueKind);
        Assert.Equal(row.Code, code.GetString());
        Assert.True(data.TryGetProperty("legalName", out var legalName));
        Assert.Equal(JsonValueKind.String, legalName.ValueKind);
        Assert.Equal(row.LegalName, legalName.GetString());
        Assert.True(data.TryGetProperty("displayName", out var displayName));
        Assert.Equal(JsonValueKind.String, displayName.ValueKind);
        Assert.Equal(row.DisplayName, displayName.GetString());
        Assert.True(data.TryGetProperty("lifecycleState", out var lifecycle));
        Assert.Equal(JsonValueKind.String, lifecycle.ValueKind);
        Assert.Equal("ACTIVE", lifecycle.GetString());
        Assert.True(data.TryGetProperty("referenceable", out var referenceable));
        Assert.Equal(JsonValueKind.True, referenceable.ValueKind);
        Assert.True(data.TryGetProperty("approvalStatus", out var approval));
        Assert.Equal(JsonValueKind.String, approval.ValueKind);
        Assert.False(string.IsNullOrEmpty(approval.GetString()));
        Assert.Equal("APPROVED", approval.GetString());
    }

    // The consumers' own shape: the envelope's data and the six existing members only — no approvalStatus.
    private sealed record Envelope<T>(T Data);

    private sealed record ConsumerLookup(
        Guid LegalEntityId, string Code, string LegalName, string? DisplayName, string LifecycleState, bool Referenceable);
}
