using System.Net;
using Diten.ProcurementService.Api.Controllers;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.Contracting;

/// <summary>
/// WP-PROC-COMMON-01 DL-3 = MOD-0144 DL-4 on the REAL host + real Mongo: AC-D1 permission matrix (contracts and the
/// clause library), AC-D2 tenant and company isolation (contract: read, list, update, activate, terminate, delete, bulk
/// delete → 404 / not listed / untouched; clause: not listed and not usable in another scope's contract), AC-D3 soft delete.
/// MOD-0144 DL-6 adds the submit and withdraw endpoints to the matrix; their own rules are ContractingDl6HostTests.
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class ContractingHostTests(ProcurementMongoReplicaSet mongo) : ProcurementHostTestsBase(mongo)
{
    private const string Contracts = ContractingIndexConfiguration.ContractCollectionName;
    private const string Clauses = ContractingIndexConfiguration.ClauseCollectionName;

    protected override Type[] Controllers => [typeof(ContractsController)];

    protected override IReadOnlyList<HostEndpoint> Endpoints =>
    [
        new("GET", "api/contracts/clauses", "procurement.clauses.read", async () =>
        {
            await SeedClauseAsync();
            return new HostCall("/api/contracts/clauses", null, HttpStatusCode.OK);
        }),
        new("POST", "api/contracts/clauses", "procurement.clauses.create", () =>
            Task.FromResult(new HostCall("/api/contracts/clauses", new { category = "Payment", title = Next("Clause title"), body = "Net 30." },
                HttpStatusCode.Created, Next("clause-key")))),
        new("POST", "api/contracts", "procurement.contracts.create", async () =>
            new HostCall("/api/contracts", Body(await SeedSupplierAsync()), HttpStatusCode.Created, Next("ctr-key"))),
        new("GET", "api/contracts", "procurement.contracts.read", async () =>
        {
            await SeedAsync();
            return new HostCall("/api/contracts", null, HttpStatusCode.OK);
        }),
        new("GET", "api/contracts/export", "procurement.contracts.read", async () =>
        {
            await SeedAsync();
            return new HostCall("/api/contracts/export?format=csv", null, HttpStatusCode.OK);
        }),
        new("GET", "api/contracts/{contractId}", "procurement.contracts.read", async () =>
            new HostCall($"/api/contracts/{(await SeedAsync()).ContractId}", null, HttpStatusCode.OK)),
        new("POST", "api/contracts/{contractId}/activate", "procurement.contracts.activate", async () =>
            new HostCall($"/api/contracts/{(await SeedAsync()).ContractId}/activate", null, HttpStatusCode.OK, Next("act-key"))),
        new("PATCH", "api/contracts/{contractId}", "procurement.contracts.update", async () =>
        {
            var contract = await SeedAsync();
            return new HostCall($"/api/contracts/{contract.ContractId}", Body(contract.SupplierId, "Renamed frame agreement"), HttpStatusCode.OK);
        }),
        new("POST", "api/contracts/{contractId}/terminate", "procurement.contracts.update", async () =>
            new HostCall($"/api/contracts/{(await SeedAsync(ContractStatus.Active)).ContractId}/terminate", null, HttpStatusCode.OK)),
        // MOD-0144 DL-6 (AC-D1: "DL-6'nın submit ucu kendi diliminde aynı matrise eklenir"; W-5 withdraw) — procurement.contracts.update
        new("POST", "api/contracts/{contractId}/submit", "procurement.contracts.update", async () =>
            new HostCall($"/api/contracts/{(await SeedAsync()).ContractId}/submit", null, HttpStatusCode.OK, Next("sub-key"))),
        new("POST", "api/contracts/{contractId}/withdraw", "procurement.contracts.update", async () =>
            new HostCall($"/api/contracts/{(await SeedAsync(ContractStatus.InReview)).ContractId}/withdraw", null, HttpStatusCode.OK, Next("wd-key"))),
        new("DELETE", "api/contracts/{contractId}", "procurement.contracts.delete", async () =>
            new HostCall($"/api/contracts/{(await SeedAsync()).ContractId}", null, HttpStatusCode.OK)),
        new("DELETE", "api/contracts/bulk", "procurement.contracts.bulk-delete", async () =>
            new HostCall("/api/contracts/bulk", new[] { (await SeedAsync()).ContractId }, HttpStatusCode.OK))
    ];

    private static object Body(string supplierId, string title = "Frame agreement", string[]? clauseIds = null) => new
    {
        supplierId,
        title,
        effectiveFrom = "2026-01-01",
        effectiveTo = "2030-12-31",
        currency = "TRY",
        clauses = (clauseIds ?? []).Select(c => new { clauseId = c }).ToArray()
    };

    private async Task<Contract> SeedAsync(ContractStatus status = ContractStatus.Draft)
    {
        var entity = new Contract
        {
            ContractId = Next("CTR"),
            SupplierId = "SUP-SEEDED",
            Title = "Seeded frame agreement",
            Status = status,
            EffectiveFrom = "2026-01-01",
            EffectiveTo = "2030-12-31",
            Currency = "TRY",
            TenantId = Tenant,
            LegalEntityId = Company
        };
        await Database.GetCollection<Contract>(Contracts).InsertOneAsync(entity);
        return entity;
    }

    private async Task<Clause> SeedClauseAsync()
    {
        var entity = new Clause
        {
            ClauseId = Next("CLS"),
            Category = "Payment",
            Title = Next("Seeded clause"),
            Body = "Net 30.",
            TenantId = Tenant,
            LegalEntityId = Company
        };
        await Database.GetCollection<Clause>(Clauses).InsertOneAsync(entity);
        return entity;
    }

    // ===================================================================================================== AC-D2
    [Fact]
    public async Task Another_tenant_and_another_company_get_404_see_nothing_in_the_lists_and_change_nothing()
    {
        var draft = await SeedAsync();
        var active = await SeedAsync(ContractStatus.Active);
        var clause = await SeedClauseAsync();

        foreach (var (who, client) in Strangers())
        {
            foreach (var record in new[] { draft, active })
            {
                await AssertStatus(await client.GetAsync($"/api/contracts/{record.ContractId}"), HttpStatusCode.NotFound, $"{who} read {record.ContractId}");
                Assert.Equal((false, false), await Listed(client, "/api/contracts", "contractId", record.ContractId));
            }

            await AssertStatus(await Send(client, "PATCH", $"/api/contracts/{draft.ContractId}", Body(draft.SupplierId, "Hijacked")), HttpStatusCode.NotFound, $"{who} update");
            await AssertStatus(await Send(client, "POST", $"/api/contracts/{draft.ContractId}/activate", idempotencyKey: Next("act-key")), HttpStatusCode.NotFound, $"{who} activate");
            await AssertStatus(await Send(client, "POST", $"/api/contracts/{active.ContractId}/terminate"), HttpStatusCode.NotFound, $"{who} terminate");
            await AssertStatus(await Send(client, "DELETE", $"/api/contracts/{draft.ContractId}"), HttpStatusCode.NotFound, $"{who} delete");
            Assert.Equal(0, (await Data(await Send(client, "DELETE", "/api/contracts/bulk", new[] { draft.ContractId }))).GetInt32());

            Assert.DoesNotContain(clause.ClauseId, await ListCodes(await client.GetAsync("/api/contracts/clauses"), "clauseId"));

            await AssertUntouchedAsync(Contracts, draft);
            await AssertUntouchedAsync(Contracts, active);
            var stored = await StoredAsync<Contract>(Contracts, draft.Id);
            Assert.Equal((ContractStatus.Draft, "Seeded frame agreement"), (stored.Status, stored.Title));
            Assert.Equal(ContractStatus.Active, (await StoredAsync<Contract>(Contracts, active.Id)).Status);
        }

        var owner = Operator();
        await AssertStatus(await owner.GetAsync($"/api/contracts/{draft.ContractId}"), HttpStatusCode.OK, "owner read");
        Assert.Equal((true, true), await Listed(owner, "/api/contracts", "contractId", active.ContractId));
        Assert.Contains(clause.ClauseId, await ListCodes(await owner.GetAsync("/api/contracts/clauses"), "clauseId"));
    }

    [Fact]
    public async Task Another_scopes_clause_and_supplier_cannot_be_used_in_a_contract()
    {
        var clause = await SeedClauseAsync();
        foreach (var (tenant, company) in new[] { (OtherTenant, Company), (Tenant, OtherCompany) })
        {
            // the stranger's own supplier, the owner's clause → the clause is not in the stranger's library (422)
            var strangersSupplier = await SeedSupplierAsync(tenant, company);
            var stranger = Factory.ClientFor(tenant, company, Guid.NewGuid(), ModulePermissions);
            await AssertStatus(await Send(stranger, "POST", "/api/contracts", Body(strangersSupplier, clauseIds: [clause.ClauseId]), Next("ctr-key")),
                HttpStatusCode.UnprocessableEntity, "foreign clause");

            // the owner, the stranger's supplier → unknown supplier (404)
            await AssertStatus(await Send(Operator(), "POST", "/api/contracts", Body(strangersSupplier), Next("ctr-key")), HttpStatusCode.NotFound, "foreign supplier");
        }

        Assert.Equal(0, await Database.GetCollection<Contract>(Contracts).CountDocumentsAsync(FilterDefinition<Contract>.Empty));
    }

    // ===================================================================================================== AC-D3
    [Fact]
    public async Task Delete_and_bulk_delete_are_soft_the_contract_leaves_the_list_and_the_read_but_stays_in_the_collection()
    {
        var owner = Operator();
        var created = await Data(await Send(owner, "POST", "/api/contracts", Body(await SeedSupplierAsync()), Next("ctr-key")), HttpStatusCode.Created);
        var first = created.GetProperty("contractId").GetString()!;
        var firstId = (await Database.GetCollection<Contract>(Contracts).Find(x => x.ContractId == first).SingleAsync()).Id;
        var second = await SeedAsync();
        var third = await SeedAsync();

        await AssertStatus(await Send(owner, "DELETE", $"/api/contracts/{first}"), HttpStatusCode.OK, "delete");
        Assert.Equal(2, (await Data(await Send(owner, "DELETE", "/api/contracts/bulk", new[] { second.ContractId, third.ContractId }))).GetInt32());

        foreach (var (code, id) in new[] { (first, firstId), (second.ContractId, second.Id), (third.ContractId, third.Id) })
        {
            await AssertStatus(await owner.GetAsync($"/api/contracts/{code}"), HttpStatusCode.NotFound, $"read deleted {code}");
            Assert.Equal((false, false), await Listed(owner, "/api/contracts", "contractId", code));
            await AssertSoftDeletedAsync<Contract>(Contracts, id);
        }

        await AssertStatus(await Send(owner, "DELETE", $"/api/contracts/{first}"), HttpStatusCode.NotFound, "delete again");
    }
}
