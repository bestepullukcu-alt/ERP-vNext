using System.Text.Json;
using Diten.MdmService.Application.Features.LegalEntity;
using Diten.MdmService.Application.Features.LegalEntity.Handlers.QueryHandlers;
using Diten.MdmService.Application.Features.LegalEntity.Queries;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Enums;
using Xunit;

namespace Diten.MdmService.Application.Tests;

/// <summary>
/// MOD-0220 §22.4 AC-T1…AC-T3 (MDM-0220-DL1), handler branch: the lookup answer carries approvalStatus in upper case; the
/// 404 decision, Referenceable and LifecycleState do not read it. InMemoryLegalEntityRepository serves the handler branch
/// only (it does not measure the production Mongo filter — the HTTP tests do).
/// </summary>
public sealed class LegalEntityLookupApprovalStatusTests
{
    [Theory]
    [InlineData(LegalEntityApprovalStatus.Draft, "DRAFT")]
    [InlineData(LegalEntityApprovalStatus.Submitted, "SUBMITTED")]
    [InlineData(LegalEntityApprovalStatus.Approved, "APPROVED")]
    [InlineData(LegalEntityApprovalStatus.Rejected, "REJECTED")]
    public async Task Active_entity_returns_approval_status_in_upper_case(LegalEntityApprovalStatus status, string expected)
    {
        var tenantId = Guid.NewGuid();
        var entity = Entity(tenantId, LegalEntityOperationalStatus.Active, status);
        var repository = new InMemoryLegalEntityRepository(tenantId, [entity]);

        var single = await new ValidateLegalEntityReferenceHandler(repository)
            .Handle(new ValidateLegalEntityReferenceQuery(entity.Id), CancellationToken.None);
        var list = await new GetLegalEntitiesLookupHandler(repository)
            .Handle(new GetLegalEntitiesLookupQuery(), CancellationToken.None);

        Assert.True(single.IsSuccessful);
        Assert.Equal(expected, single.Data!.ApprovalStatus);
        var item = Assert.Single(list.Data!);
        Assert.Equal(expected, item.ApprovalStatus);
        Assert.Equal(single.Data.ApprovalStatus, item.ApprovalStatus);
    }

    [Theory]
    [InlineData(LegalEntityOperationalStatus.Draft)]
    [InlineData(LegalEntityOperationalStatus.InReview)]
    [InlineData(LegalEntityOperationalStatus.Approved)]
    [InlineData(LegalEntityOperationalStatus.Suspended)]
    [InlineData(LegalEntityOperationalStatus.Archived)]
    public async Task Non_active_entity_is_404_even_when_approved(LegalEntityOperationalStatus status)
    {
        var tenantId = Guid.NewGuid();
        var entity = Entity(tenantId, status, LegalEntityApprovalStatus.Approved);

        var response = await new ValidateLegalEntityReferenceHandler(new InMemoryLegalEntityRepository(tenantId, [entity]))
            .Handle(new ValidateLegalEntityReferenceQuery(entity.Id), CancellationToken.None);

        Assert.False(response.IsSuccessful);
        Assert.Equal(404, response.StatusCode);
        Assert.Equal("Legal Entity is not referenceable.", Assert.Single(response.Errors));
        Assert.Null(response.Data);
    }

    [Fact]
    public async Task Active_rejected_entity_is_200_and_referenceable()
    {
        var tenantId = Guid.NewGuid();
        var entity = Entity(tenantId, LegalEntityOperationalStatus.Active, LegalEntityApprovalStatus.Rejected);

        var response = await new ValidateLegalEntityReferenceHandler(new InMemoryLegalEntityRepository(tenantId, [entity]))
            .Handle(new ValidateLegalEntityReferenceQuery(entity.Id), CancellationToken.None);

        Assert.True(response.IsSuccessful);
        Assert.Equal(200, response.StatusCode);
        Assert.True(response.Data!.Referenceable);
        Assert.Equal("ACTIVE", response.Data.LifecycleState);
        Assert.Equal("REJECTED", response.Data.ApprovalStatus);
    }

    [Fact]
    public void Contract_example_deserializes_unchanged()
    {
        // docs/analysis/contracts/drafts/legal-entity-lookup-validation-v1.1-proposal.md §4 — the data object, verbatim.
        const string example = """
            { "data": { "legalEntityId": "6f1c2a3b-4d5e-4f60-8a71-92b3c4d5e6f7", "code": "GMG-CH",
                        "legalName": "GMG Example AG", "displayName": null,
                        "lifecycleState": "ACTIVE", "referenceable": true, "approvalStatus": "APPROVED" } }
            """;
        using var document = JsonDocument.Parse(example);
        var data = document.RootElement.GetProperty("data").GetRawText();

        var dto = JsonSerializer.Deserialize<LegalEntityLookupDto>(data, new JsonSerializerOptions(JsonSerializerDefaults.Web));

        Assert.NotNull(dto);
        Assert.Equal(Guid.Parse("6f1c2a3b-4d5e-4f60-8a71-92b3c4d5e6f7"), dto!.LegalEntityId);
        Assert.Equal("GMG-CH", dto.Code);
        Assert.Equal("GMG Example AG", dto.LegalName);
        Assert.Null(dto.DisplayName);
        Assert.Equal("ACTIVE", dto.LifecycleState);
        Assert.True(dto.Referenceable);
        Assert.Equal("APPROVED", dto.ApprovalStatus);
    }

    private static LegalEntity Entity(Guid tenantId, LegalEntityOperationalStatus operational, LegalEntityApprovalStatus approval) =>
        new()
        {
            TenantId = tenantId,
            Code = "LE-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
            LegalName = "Lookup company",
            LegalFormCode = "CORPORATION",
            OrganizationRoleCode = "LEGALENTITY",
            CountryCode = "TR",
            BaseCurrencyCode = "TRY",
            OperationalStatus = operational,
            ApprovalStatus = approval
        };
}
