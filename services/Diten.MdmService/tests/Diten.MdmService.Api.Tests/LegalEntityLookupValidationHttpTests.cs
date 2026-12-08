using System.Net;
using System.Text.Json;
using Xunit;
using Kit = Diten.MdmService.Api.Tests.LegalEntityApprovalBackfillHttpKit;

namespace Diten.MdmService.Api.Tests;

/// <summary>
/// MOD-0220 §22.4 AC-T1…AC-T3 (MDM-0220-DL1) over HTTP — the real Api (Program.cs as shipped, JWT, tenant resolution,
/// [HasPermission("mdm.legal-entities.read")], the production repository on the host's own mongod). Bodies are read by
/// name only.
/// </summary>
[Collection(MdmHttpCollection.Name)]
public sealed class LegalEntityLookupValidationHttpTests(MdmHttpHost host)
{
    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _user = Guid.NewGuid();

    private HttpClient Reader(Guid? tenant = null) => host.Client(host.Token(tenant ?? _tenant, _user, Kit.Read));

    [Theory]
    [InlineData(1, "DRAFT")]
    [InlineData(2, "SUBMITTED")]
    [InlineData(3, "APPROVED")]
    [InlineData(4, "REJECTED")]
    public async Task Lookup_validation_carries_approval_status_over_http(int approval, string expected)
    {
        var row = Kit.NewRow(_tenant, 4, approval);
        await Kit.InsertAsync(host.Database, row);

        var response = await Reader().GetAsync($"/api/legal-entities/{row.Id}/lookup-validation");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await Envelope.ReadAsync(response)).GetProperty("data");
        Assert.True(data.TryGetProperty("approvalStatus", out var value), "approvalStatus is missing");
        Assert.Equal(JsonValueKind.String, value.ValueKind);
        Assert.Equal(expected, value.GetString());
    }

    [Fact]
    public async Task Not_found_answers_are_unchanged_for_missing_deleted_other_tenant_and_non_active_approved()
    {
        // The reference answer: an id that has no row at all.
        var reference = await Reader().GetAsync($"/api/legal-entities/{Guid.NewGuid()}/lookup-validation");
        Assert.Equal(HttpStatusCode.NotFound, reference.StatusCode);
        var referenceBody = await reference.Content.ReadAsStringAsync();

        var otherTenant = Guid.NewGuid();
        var cases = new List<(string Name, Guid Id)> { ("missing", Guid.NewGuid()) };
        var deleted = Kit.NewRow(_tenant, 4, 3, deleted: true);
        await Kit.InsertAsync(host.Database, deleted);
        cases.Add(("deleted", deleted.Id));
        var foreign = Kit.NewRow(otherTenant, 4, 3);
        await Kit.InsertAsync(host.Database, foreign);
        cases.Add(("other tenant", foreign.Id));
        foreach (var operational in new[] { 1, 2, 3, 5, 6 }) // Draft, InReview, Approved, Suspended, Archived
        {
            var row = Kit.NewRow(_tenant, operational, 3);
            await Kit.InsertAsync(host.Database, row);
            cases.Add(($"operational {operational} approved", row.Id));
        }

        foreach (var (name, id) in cases)
        {
            var response = await Reader().GetAsync($"/api/legal-entities/{id}/lookup-validation");
            Assert.True(response.StatusCode == HttpStatusCode.NotFound, $"{name}: {(int)response.StatusCode}");
            // The body carries no time or trace field (measured): it is compared whole.
            Assert.Equal(referenceBody, await response.Content.ReadAsStringAsync());
        }
    }

    [Fact]
    public async Task Active_rejected_is_200_and_referenceable_over_http()
    {
        var row = Kit.NewRow(_tenant, 4, 4);
        await Kit.InsertAsync(host.Database, row);

        var response = await Reader().GetAsync($"/api/legal-entities/{row.Id}/lookup-validation");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await Envelope.ReadAsync(response)).GetProperty("data");
        Assert.Equal(JsonValueKind.True, data.GetProperty("referenceable").ValueKind);
        Assert.Equal("ACTIVE", data.GetProperty("lifecycleState").GetString());
        Assert.Equal("REJECTED", data.GetProperty("approvalStatus").GetString());
    }

    [Fact]
    public async Task Lookup_validation_json_has_exactly_seven_properties()
    {
        var row = Kit.NewRow(_tenant, 4, 3, displayName: "Display");
        await Kit.InsertAsync(host.Database, row);

        var response = await Reader().GetAsync($"/api/legal-entities/{row.Id}/lookup-validation");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await Envelope.ReadAsync(response)).GetProperty("data");
        Kit.AssertSevenProperties(data);
        Assert.Equal(row.Id, data.GetProperty("legalEntityId").GetGuid());
        Assert.Equal(row.Code, data.GetProperty("code").GetString());
        Assert.Equal(row.LegalName, data.GetProperty("legalName").GetString());
        Assert.Equal("Display", data.GetProperty("displayName").GetString());
        Assert.Equal("APPROVED", data.GetProperty("approvalStatus").GetString());
    }

    [Fact]
    public async Task Lookup_list_items_have_the_same_seven_properties()
    {
        var tenant = Guid.NewGuid();
        var row = Kit.NewRow(tenant, 4, 1);
        await Kit.InsertAsync(host.Database, row);

        var response = await Reader(tenant).GetAsync("/api/legal-entities/lookup");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var items = (await Envelope.ReadAsync(response)).GetProperty("data");
        Assert.Equal(JsonValueKind.Array, items.ValueKind);
        var item = Assert.Single(items.EnumerateArray());
        Kit.AssertSevenProperties(item);
        Assert.Equal(row.Id, item.GetProperty("legalEntityId").GetGuid());
        Assert.Equal("DRAFT", item.GetProperty("approvalStatus").GetString());
    }
}
