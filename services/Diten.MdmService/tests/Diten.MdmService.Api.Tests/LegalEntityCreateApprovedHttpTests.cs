using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using MongoDB.Bson;
using Xunit;
using Kit = Diten.MdmService.Api.Tests.LegalEntityApprovalBackfillHttpKit;

namespace Diten.MdmService.Api.Tests;

/// <summary>
/// MOD-0220 §22.4 AC-T12 (MDM-0220-DL1; §22.3 item 4) over HTTP: <c>POST /api/legal-entities</c> answers 201 whatever
/// approvalStatus the body carries (member omitted, JSON null, "APPROVED", "DRAFT", "Rejected", "7"), stores element 3,
/// the detail answer shows APPROVED, and after activation lookup-validation answers APPROVED.
/// </summary>
[Collection(MdmHttpCollection.Name)]
public sealed class LegalEntityCreateApprovedHttpTests(MdmHttpHost host)
{
    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _user = Guid.NewGuid();

    [Theory]
    [InlineData("omitted")]
    [InlineData("null")]
    [InlineData("APPROVED")]
    [InlineData("DRAFT")]
    [InlineData("Rejected")]
    [InlineData("7")]
    public async Task Post_creates_approved_and_lookup_answers_approved(string requestCase)
    {
        var client = host.Client(host.Token(_tenant, _user, Kit.Read, Kit.Create, Kit.Update));
        var body = new JsonObject
        {
            ["code"] = "DL1-K2-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
            ["legalName"] = "Created company",
            ["displayName"] = "Created",
            ["legalFormCode"] = "CORPORATION",
            ["organizationRoleCode"] = "LEGALENTITY",
            ["countryCode"] = "TR",
            ["baseCurrencyCode"] = "TRY",
            ["registeredAddressJson"] = """{"line1":"1 Market St","city":"Istanbul","country":"TR"}"""
        };
        if (requestCase == "null") body["approvalStatus"] = null;
        else if (requestCase != "omitted") body["approvalStatus"] = requestCase;

        var created = await client.PostAsync("/api/legal-entities",
            new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json"));

        Assert.True(created.StatusCode == HttpStatusCode.Created,
            $"{(int)created.StatusCode}: {await created.Content.ReadAsStringAsync()}");
        var id = (await Envelope.ReadAsync(created)).GetProperty("data").GetGuid();
        var raw = await Kit.RawRowAsync(host.Database, id);
        Assert.Equal(BsonType.Int32, raw["ApprovalStatus"].BsonType);
        Assert.Equal(3, raw["ApprovalStatus"].AsInt32);

        var detail = await client.GetAsync($"/api/legal-entities/{id}");
        Assert.Equal(HttpStatusCode.OK, detail.StatusCode);
        Assert.Equal("APPROVED", (await Envelope.ReadAsync(detail)).GetProperty("data").GetProperty("approvalStatus").GetString());

        var activated = await client.PatchAsync($"/api/legal-entities/{id}/activate", null);
        Assert.Equal(HttpStatusCode.NoContent, activated.StatusCode);

        var lookup = await client.GetAsync($"/api/legal-entities/{id}/lookup-validation");
        Assert.Equal(HttpStatusCode.OK, lookup.StatusCode);
        var approval = (await Envelope.ReadAsync(lookup)).GetProperty("data").GetProperty("approvalStatus");
        Assert.Equal(JsonValueKind.String, approval.ValueKind);
        Assert.Equal("APPROVED", approval.GetString());
    }
}
