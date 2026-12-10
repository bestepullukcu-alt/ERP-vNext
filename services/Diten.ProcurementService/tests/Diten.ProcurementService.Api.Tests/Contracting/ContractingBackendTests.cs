using Diten.ProcurementService.Api.Tests.Sourcing;
using Diten.ProcurementService.Api.Tests.Suppliers;
using Diten.ProcurementService.Application.Features.Clause.Commands;
using Diten.ProcurementService.Application.Features.Clause.Handlers.CommandHandlers;
using Diten.ProcurementService.Application.Features.Clause.Handlers.QueryHandlers;
using Diten.ProcurementService.Application.Features.Clause.Queries;
using Diten.ProcurementService.Application.Features.Contract;
using Diten.ProcurementService.Application.Features.Contract.Commands;
using Diten.ProcurementService.Application.Features.Contract.Handlers.CommandHandlers;
using Diten.ProcurementService.Application.Features.Contract.Handlers.QueryHandlers;
using Diten.ProcurementService.Application.Features.Contract.Queries;
using Diten.ProcurementService.Application.Features.Contract.Validators;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Domain.Repositories;
using Xunit;
using BidEntity = Diten.ProcurementService.Domain.Entities.Bid;
using ClauseEntity = Diten.ProcurementService.Domain.Entities.Clause;
using ContractEntity = Diten.ProcurementService.Domain.Entities.Contract;
using RfxEntity = Diten.ProcurementService.Domain.Entities.RfxEvent;
using SupplierEntity = Diten.ProcurementService.Domain.Entities.Supplier;

namespace Diten.ProcurementService.Api.Tests.Contracting;

/// <summary>
/// MOD-0144 Contracting &amp; Clause Library backend behaviour tests — the FINAL P2P slice. Each pins a contract/pack
/// rule against PRODUCTION handlers/validators over the tenant+LE-scoped FakeContractingRepository and the CONSUMED
/// SUPPLIER (MOD-0140) / SOURCING award (MOD-0145) seams (fail-closed). Central rules: supplier/rfx are CONSUMED not
/// owned (unknown → 404 UNKNOWN_REFERENCE); the lifecycle state machine gates activate (Draft/InReview→Active only,
/// else 409 INVALID_STATE); clause library is duplicate-guarded (Category+Title → 409 DUPLICATE_CLAUSE) and IMMUTABLE
/// (no update/delete); document BINARY is never stored (only evidenceRef references). The Mongo filter is pinned in
/// ContractingRepository.cs.
/// </summary>
public sealed class ContractingBackendTests
{
    private static readonly Guid TenantA = Guid.NewGuid();
    private static readonly Guid LeA = Guid.NewGuid();
    private static readonly Guid LeB = Guid.NewGuid();

    private const string Sup1 = "SUP-1";
    private const string Rfx1 = "RFX-1";

    private sealed class Fixture
    {
        public List<ContractEntity> ContractStore = new();
        public List<ClauseEntity> ClauseStore = new();
        public List<SupplierEntity> SupplierStore = new();
        public List<RfxEntity> RfxStore = new();
        public List<BidEntity> BidStore = new();
        public required IContractingRepository Contracting;
        public required ISupplierRepository Suppliers;
        public required IRfxRepository Rfx;

        // MOD-0144 DL-6: a fixed clock (2026-12-09 12:00Z) — the date rules (W-4, X-2) never depend on the day the suite runs.
        public FixedClock Clock = new(new DateTimeOffset(2026, 12, 9, 12, 0, 0, TimeSpan.Zero));

        public CreateContractHandler Create() => new(Contracting, Suppliers, Rfx, Clock);
        public UpdateContractHandler Update() => new(Contracting, Rfx, Clock);
        public TerminateContractHandler Terminate() => new(Contracting, Clock);
        public ActivateContractHandler Activate() => new(Contracting, Clock);
        public SubmitContractHandler Submit() => new(Contracting, Clock);
        public WithdrawContractHandler Withdraw() => new(Contracting, Clock);
        public DeleteContractHandler Delete() => new(Contracting);
        public BulkDeleteContractHandler BulkDelete() => new(Contracting);
        public GetContractByIdHandler Get() => new(Contracting, Clock);
        public ListContractsHandler ListContracts() => new(Contracting, Clock);
        public CreateClauseHandler CreateClause() => new(Contracting);
        public ListClauseLibraryHandler ListClauses() => new(Contracting);
    }

    private static Fixture NewFixture(Guid? le = null)
    {
        var legalEntity = le ?? LeA;
        var contractStore = new List<ContractEntity>();
        var clauseStore = new List<ClauseEntity>();
        var supplierStore = new List<SupplierEntity>();
        var rfxStore = new List<RfxEntity>();
        var bidStore = new List<BidEntity>();
        return new Fixture
        {
            ContractStore = contractStore,
            ClauseStore = clauseStore,
            SupplierStore = supplierStore,
            RfxStore = rfxStore,
            BidStore = bidStore,
            Contracting = new FakeContractingRepository(contractStore, clauseStore, TenantA, legalEntity),
            Suppliers = new FakeSupplierRepository(supplierStore, TenantA, legalEntity),
            Rfx = new FakeRfxRepository(rfxStore, bidStore, TenantA, legalEntity)
        };
    }

    private static async Task SeedSupplier(Fixture f)
        => await f.Suppliers.CreateAsync(new SupplierEntity { SupplierId = Sup1 }, default);

    // MOD-0144 DL-6 (D-02, J-4): the seeded RFx is Awarded to Sup1 — the only RFx a contract of Sup1 may link to.
    private static async Task SeedRfx(Fixture f, RfxStatus status = RfxStatus.Awarded, string awardedTo = Sup1, string rfxId = Rfx1)
        => await f.Rfx.CreateAsync(new RfxEntity
        {
            RfxId = rfxId,
            Status = status,
            Award = status is RfxStatus.Awarded or RfxStatus.Closed
                ? new AwardDecision { AwardedBidId = "BID-1", AwardedSupplierId = awardedTo }
                : null
        }, default);

    private static async Task<string> SeedClause(Fixture f, string clauseId = "CL-PAY", string category = "Payment", string title = "Net 30")
    {
        await f.Contracting.CreateClauseAsync(new ClauseEntity { ClauseId = clauseId, Category = category, Title = title, Body = "payment terms" }, default);
        return clauseId;
    }

    private static CreateContractCommand NewCreate(
        string supplierId = Sup1,
        string? rfxId = null,
        string title = "2026 Framework",
        string effectiveFrom = "2026-10-01",
        string? effectiveTo = "2027-09-30",
        string? currency = "TRY",
        List<ClauseRefInput>? clauses = null,
        List<string>? evidenceRefs = null,
        string? idem = null)
        => new(supplierId, rfxId, title, effectiveFrom, effectiveTo, currency, clauses, evidenceRefs, idem);

    private static async Task<string> CreateAsync(Fixture f, CreateContractCommand? cmd = null)
    {
        var result = await f.Create().Handle(cmd ?? NewCreate(), default);
        Assert.Equal(201, result.StatusCode);
        return result.Data!.ContractId;
    }

    // ══ CREATE ═══════════════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task Create_happy_path_is_201_draft()
    {
        var f = NewFixture();
        await SeedSupplier(f);

        var result = await f.Create().Handle(NewCreate(idem: "c-1"), default);

        Assert.True(result.IsSuccessful);
        Assert.Equal(201, result.StatusCode);
        Assert.Equal(ContractStatus.Draft, result.Data!.Status);
        Assert.StartsWith("CTR-", result.Data.ContractId);
        Assert.Null(result.Data.WorkflowInstanceId); // approval trail not started until activate
        Assert.Single(f.ContractStore);
    }

    [Fact]
    public async Task Create_unknown_supplier_is_404_fail_closed()
    {
        var f = NewFixture(); // supplier NOT seeded

        var result = await f.Create().Handle(NewCreate(), default);
        Assert.False(result.IsSuccessful);
        Assert.Equal(404, result.StatusCode);
        Assert.Contains("UNKNOWN_REFERENCE", result.Errors);
        Assert.Empty(f.ContractStore); // fail-closed: nothing written

        // Vacuity control: once the supplier exists, the same create succeeds.
        await SeedSupplier(f);
        var ok = await f.Create().Handle(NewCreate(), default);
        Assert.Equal(201, ok.StatusCode);
    }

    [Fact]
    public async Task Create_unknown_rfx_is_404_fail_closed()
    {
        var f = NewFixture();
        await SeedSupplier(f); // supplier exists but RFX NOT seeded

        var result = await f.Create().Handle(NewCreate(rfxId: Rfx1), default);
        Assert.False(result.IsSuccessful);
        Assert.Equal(404, result.StatusCode);
        Assert.Contains("UNKNOWN_REFERENCE", result.Errors);
        Assert.Empty(f.ContractStore);

        // Vacuity control: once the award/rfx exists, the same create succeeds and the link is kept.
        await SeedRfx(f);
        var ok = await f.Create().Handle(NewCreate(rfxId: Rfx1), default);
        Assert.Equal(201, ok.StatusCode);
        Assert.Equal(Rfx1, ok.Data!.RfxId);
    }

    [Fact]
    public async Task Create_with_unknown_clause_reference_is_422()
    {
        var f = NewFixture();
        await SeedSupplier(f);

        var result = await f.Create().Handle(
            NewCreate(clauses: new List<ClauseRefInput> { new("CL-NONE", null, null) }), default);
        Assert.False(result.IsSuccessful);
        Assert.Equal(422, result.StatusCode);
        Assert.Contains("VALIDATION_FAILED", result.Errors);
        Assert.Empty(f.ContractStore);
    }

    [Fact]
    public async Task Create_captures_clause_deviation()
    {
        var f = NewFixture();
        await SeedSupplier(f);
        var clauseId = await SeedClause(f);

        var result = await f.Create().Handle(NewCreate(clauses: new List<ClauseRefInput>
        {
            new(clauseId, true, "supplier-specific carve-out")
        }), default);

        Assert.Equal(201, result.StatusCode);
        var clause = Assert.Single(result.Data!.Clauses);
        Assert.Equal(clauseId, clause.ClauseId);
        Assert.True(clause.Deviation);
        Assert.Equal("supplier-specific carve-out", clause.DeviationText);
    }

    [Fact]
    public async Task Create_stores_evidence_refs_only_no_binary()
    {
        var f = NewFixture();
        await SeedSupplier(f);

        var result = await f.Create().Handle(
            NewCreate(evidenceRefs: new List<string> { "EVR-0029-001", "EVR-0031-002" }), default);

        Assert.Equal(201, result.StatusCode);
        Assert.Equal(new[] { "EVR-0029-001", "EVR-0031-002" }, result.Data!.EvidenceRefs);

        // The stored entity holds only string references (MOD-0029/0031) — no binary/blob field exists on Contract.
        var stored = Assert.Single(f.ContractStore);
        Assert.Equal(2, stored.EvidenceRefs.Count);
        Assert.All(stored.EvidenceRefs, r => Assert.IsType<string>(r));
    }

    // MOD-0144 DL-6 AC-17 (1/2) — rewritten, not deleted: the server default is gone (sahip kararı M-4); an empty currency
    // (absent, empty text, blank) is 422 VALIDATION_FAILED and nothing is written. Was: Create_empty_currency_defaults_to_server_base.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Create_empty_currency_is_422_and_writes_nothing(string? currency)
    {
        var f = NewFixture();
        await SeedSupplier(f);

        var result = await f.Create().Handle(NewCreate(currency: currency), default);
        Assert.Equal(422, result.StatusCode);
        Assert.Equal("VALIDATION_FAILED", Assert.Single(result.Errors));
        Assert.Empty(f.ContractStore);

        // Vacuity control: the same request with a currency succeeds and keeps it (trimmed).
        var ok = await f.Create().Handle(NewCreate(currency: " EUR "), default);
        Assert.Equal(201, ok.StatusCode);
        Assert.Equal("EUR", ok.Data!.Currency);
    }

    [Fact]
    public async Task Create_is_idempotent_no_duplicate()
    {
        var f = NewFixture();
        await SeedSupplier(f);

        var first = await f.Create().Handle(NewCreate(idem: "c-x"), default);
        var replay = await f.Create().Handle(NewCreate(idem: "c-x"), default);

        Assert.Equal(first.Data!.ContractId, replay.Data!.ContractId);
        Assert.Single(f.ContractStore); // replay wrote nothing new
    }

    [Fact]
    public void Validator_rejects_missing_fields_and_bad_dates()
    {
        var v = new CreateContractValidator();

        Assert.False(v.Validate(NewCreate(supplierId: "")).IsValid);
        Assert.False(v.Validate(NewCreate(title: "")).IsValid);
        Assert.False(v.Validate(NewCreate(title: new string('x', 201))).IsValid); // max 200
        Assert.False(v.Validate(NewCreate(effectiveFrom: "")).IsValid);
        Assert.False(v.Validate(NewCreate(effectiveFrom: "01/10/2026")).IsValid);  // wrong format
        Assert.False(v.Validate(NewCreate(effectiveFrom: "2026-10-01", effectiveTo: "2026-09-30")).IsValid); // to < from

        // Vacuity control (K3): a well-formed command passes.
        Assert.True(v.Validate(NewCreate()).IsValid);
    }

    [Fact]
    public async Task Create_effective_to_before_from_is_422()
    {
        var f = NewFixture();
        await SeedSupplier(f);

        var result = await f.Create().Handle(
            NewCreate(effectiveFrom: "2026-10-01", effectiveTo: "2026-09-30"), default);
        Assert.Equal(422, result.StatusCode);
        Assert.Contains("VALIDATION_FAILED", result.Errors);
        Assert.Empty(f.ContractStore);
    }

    // ══ ACTIVATE (lifecycle state machine) ═════════════════════════════════════════════════════════

    // MOD-0144 DL-6 AC-17 (2/2) — rewritten, not deleted (sahip kararı V-8): activation is the module's own single step until
    // MOD-0023 is wired; no workflow id is invented — workflowInstanceId stays empty in the answer and in the record.
    // Was: Activate_draft_transitions_to_active_with_approval_trail.
    [Fact]
    public async Task Activate_draft_transitions_to_active_without_a_workflow_instance_id()
    {
        var f = NewFixture();
        await SeedSupplier(f);
        var contractId = await CreateAsync(f);

        var result = await f.Activate().Handle(new ActivateContractCommand(contractId, "a-1"), default);

        Assert.True(result.IsSuccessful);
        Assert.Equal(ContractStatus.Active, result.Data!.Status);
        Assert.Null(result.Data.WorkflowInstanceId);
        Assert.Null(f.ContractStore.Single().WorkflowInstanceId);
        Assert.Equal("a-1", f.ContractStore.Single().ActivateIdempotencyKey);

        var read = await f.Get().Handle(new GetContractByIdQuery(contractId), default);
        Assert.Equal(ContractStatus.Active, read.Data!.Status);
        Assert.Null(read.Data.WorkflowInstanceId);
    }

    [Fact]
    public async Task Activate_from_in_review_transitions_to_active()
    {
        var f = NewFixture();
        await SeedSupplier(f);
        var contractId = await CreateAsync(f);
        // MOD-0144 DL-6 AC-2: InReview is reached by the real transition (SubmitContract), not seeded.
        var submitted = await f.Submit().Handle(new SubmitContractCommand(contractId, "s-1"), default);
        Assert.Equal(ContractStatus.InReview, submitted.Data!.Status);

        var result = await f.Activate().Handle(new ActivateContractCommand(contractId, null), default);
        Assert.True(result.IsSuccessful);
        Assert.Equal(ContractStatus.Active, result.Data!.Status);
    }

    [Fact]
    public async Task Activate_already_active_is_409_state_conflict()
    {
        var f = NewFixture();
        await SeedSupplier(f);
        var contractId = await CreateAsync(f);

        var first = await f.Activate().Handle(new ActivateContractCommand(contractId, null), default);
        Assert.Equal(ContractStatus.Active, first.Data!.Status);

        var again = await f.Activate().Handle(new ActivateContractCommand(contractId, null), default);
        Assert.False(again.IsSuccessful);
        Assert.Equal(409, again.StatusCode);
        Assert.Contains("INVALID_STATE", again.Errors);
    }

    [Fact]
    public async Task Activate_terminated_contract_is_409()
    {
        var f = NewFixture();
        await SeedSupplier(f);
        var contractId = await CreateAsync(f);
        f.ContractStore.Single().Status = ContractStatus.Terminated;

        var result = await f.Activate().Handle(new ActivateContractCommand(contractId, null), default);
        Assert.False(result.IsSuccessful);
        Assert.Equal(409, result.StatusCode);
        Assert.Contains("INVALID_STATE", result.Errors);
    }

    [Fact]
    public async Task Activate_unknown_contract_is_404()
    {
        var f = NewFixture();
        var result = await f.Activate().Handle(new ActivateContractCommand("CTR-NONE", null), default);
        Assert.False(result.IsSuccessful);
        Assert.Equal(404, result.StatusCode);
        Assert.Contains("NOT_FOUND", result.Errors);
    }

    [Fact]
    public async Task Activate_is_idempotent_replay_no_second_transition()
    {
        var f = NewFixture();
        await SeedSupplier(f);
        var contractId = await CreateAsync(f);

        var first = await f.Activate().Handle(new ActivateContractCommand(contractId, "a-9"), default);
        var replay = await f.Activate().Handle(new ActivateContractCommand(contractId, "a-9"), default);

        Assert.True(first.IsSuccessful);
        Assert.True(replay.IsSuccessful); // replay returns the same active contract, not a 409
        Assert.Equal(first.Data!.WorkflowInstanceId, replay.Data!.WorkflowInstanceId);
        Assert.Equal(ContractStatus.Active, replay.Data.Status);
    }

    // ══ CLAUSE LIBRARY ═════════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task CreateClause_happy_path_is_201()
    {
        var f = NewFixture();

        var result = await f.CreateClause().Handle(new CreateClauseCommand("Payment", "Net 30", "Ödeme 30 gün", "cl-1"), default);
        Assert.True(result.IsSuccessful);
        Assert.Equal(201, result.StatusCode);
        Assert.StartsWith("CL-", result.Data!.ClauseId);
        Assert.Single(f.ClauseStore);
    }

    [Fact]
    public async Task CreateClause_duplicate_category_plus_title_is_409()
    {
        var f = NewFixture();

        var first = await f.CreateClause().Handle(new CreateClauseCommand("Payment", "Net 30", "body-1", null), default);
        Assert.Equal(201, first.StatusCode);

        var dup = await f.CreateClause().Handle(new CreateClauseCommand("Payment", "Net 30", "body-2", null), default);
        Assert.False(dup.IsSuccessful);
        Assert.Equal(409, dup.StatusCode);
        Assert.Contains("DUPLICATE_CLAUSE", dup.Errors);
        Assert.Single(f.ClauseStore); // no second record

        // Vacuity control: a different title under the same category is allowed.
        var ok = await f.CreateClause().Handle(new CreateClauseCommand("Payment", "Net 60", "body-3", null), default);
        Assert.Equal(201, ok.StatusCode);
    }

    [Fact]
    public async Task CreateClause_is_idempotent_no_duplicate()
    {
        var f = NewFixture();

        var first = await f.CreateClause().Handle(new CreateClauseCommand("Delivery", "Incoterms", "DAP", "cl-x"), default);
        var replay = await f.CreateClause().Handle(new CreateClauseCommand("Delivery", "Incoterms", "DAP", "cl-x"), default);

        Assert.Equal(first.Data!.ClauseId, replay.Data!.ClauseId);
        Assert.Single(f.ClauseStore);
    }

    [Fact]
    public async Task ListClauseLibrary_filters_by_category()
    {
        var f = NewFixture();
        await f.CreateClause().Handle(new CreateClauseCommand("Payment", "Net 30", "b", null), default);
        await f.CreateClause().Handle(new CreateClauseCommand("Delivery", "Incoterms", "b", null), default);

        var all = await f.ListClauses().Handle(new ListClauseLibraryQuery(), default);
        Assert.Equal(2, all.Data!.Items.Count);

        var payment = await f.ListClauses().Handle(new ListClauseLibraryQuery("Payment"), default);
        Assert.Single(payment.Data!.Items);
        Assert.Equal("Payment", payment.Data.Items[0].Category);
    }

    // ══ LIST CONTRACTS ═════════════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task ListContracts_filters_by_supplier_and_status()
    {
        var f = NewFixture();
        await SeedSupplier(f);
        await f.Suppliers.CreateAsync(new SupplierEntity { SupplierId = "SUP-2" }, default);

        var c1 = await CreateAsync(f, NewCreate(supplierId: Sup1));
        await CreateAsync(f, NewCreate(supplierId: "SUP-2"));
        await f.Activate().Handle(new ActivateContractCommand(c1, null), default);

        var bySupplier = await f.ListContracts().Handle(new ListContractsQuery(SupplierId: Sup1), default);
        Assert.Single(bySupplier.Data!.Items);

        var active = await f.ListContracts().Handle(new ListContractsQuery(Status: ContractStatus.Active), default);
        Assert.Single(active.Data!.Items);
        Assert.Equal(c1, active.Data.Items[0].ContractId);

        var draft = await f.ListContracts().Handle(new ListContractsQuery(Status: ContractStatus.Draft), default);
        Assert.Single(draft.Data!.Items);
    }

    // ══ TENANT + LE ISOLATION + SOFT DELETE ═══════════════════════════════════════════════════════

    [Fact]
    public async Task Cross_legal_entity_read_returns_404()
    {
        var contractStore = new List<ContractEntity>();
        var clauseStore = new List<ClauseEntity>();
        var supplierStore = new List<SupplierEntity>();
        var rfxStore = new List<RfxEntity>();
        var bidStore = new List<BidEntity>();

        var repoA = new FakeContractingRepository(contractStore, clauseStore, TenantA, LeA);
        var repoB = new FakeContractingRepository(contractStore, clauseStore, TenantA, LeB);
        var suppliersA = new FakeSupplierRepository(supplierStore, TenantA, LeA);
        var rfxA = new FakeRfxRepository(rfxStore, bidStore, TenantA, LeA);

        await suppliersA.CreateAsync(new SupplierEntity { SupplierId = Sup1 }, default);

        var created = await new CreateContractHandler(repoA, suppliersA, rfxA).Handle(NewCreate(), default);
        var contractId = created.Data!.ContractId;

        // Same store, same tenant, DIFFERENT legal entity → invisible.
        var readB = await new GetContractByIdHandler(repoB).Handle(new GetContractByIdQuery(contractId), default);
        Assert.False(readB.IsSuccessful);
        Assert.Equal(404, readB.StatusCode);

        // Control: the owning LE can read it.
        var readA = await new GetContractByIdHandler(repoA).Handle(new GetContractByIdQuery(contractId), default);
        Assert.True(readA.IsSuccessful);
    }

    [Fact]
    public async Task Cross_legal_entity_activate_returns_404()
    {
        var contractStore = new List<ContractEntity>();
        var clauseStore = new List<ClauseEntity>();
        var supplierStore = new List<SupplierEntity>();
        var rfxStore = new List<RfxEntity>();
        var bidStore = new List<BidEntity>();

        var repoA = new FakeContractingRepository(contractStore, clauseStore, TenantA, LeA);
        var repoB = new FakeContractingRepository(contractStore, clauseStore, TenantA, LeB);
        var suppliersA = new FakeSupplierRepository(supplierStore, TenantA, LeA);
        var rfxA = new FakeRfxRepository(rfxStore, bidStore, TenantA, LeA);

        await suppliersA.CreateAsync(new SupplierEntity { SupplierId = Sup1 }, default);
        var created = await new CreateContractHandler(repoA, suppliersA, rfxA).Handle(NewCreate(), default);

        var activateB = await new ActivateContractHandler(repoB).Handle(new ActivateContractCommand(created.Data!.ContractId, null), default);
        Assert.False(activateB.IsSuccessful);
        Assert.Equal(404, activateB.StatusCode);
    }

    [Fact]
    public async Task Delete_draft_soft_deletes_but_active_is_409()
    {
        var f = NewFixture();
        await SeedSupplier(f);

        // A Draft contract soft-deletes and becomes invisible.
        var draft = await CreateAsync(f, NewCreate());
        var del = await f.Delete().Handle(new DeleteContractCommand(draft), default);
        Assert.True(del.IsSuccessful);
        var read = await f.Get().Handle(new GetContractByIdQuery(draft), default);
        Assert.Equal(404, read.StatusCode);

        // An Active contract cannot be deleted (approval trail is durable) → 409.
        var active = await CreateAsync(f, NewCreate());
        await f.Activate().Handle(new ActivateContractCommand(active, null), default);
        var delActive = await f.Delete().Handle(new DeleteContractCommand(active), default);
        Assert.False(delActive.IsSuccessful);
        Assert.Equal(409, delActive.StatusCode);
        Assert.Contains("INVALID_STATE", delActive.Errors);
    }

    [Fact]
    public async Task BulkDelete_removes_only_draft_contracts()
    {
        var f = NewFixture();
        await SeedSupplier(f);

        var draft = await CreateAsync(f, NewCreate());
        var active = await CreateAsync(f, NewCreate());
        await f.Activate().Handle(new ActivateContractCommand(active, null), default);

        var result = await f.BulkDelete().Handle(new BulkDeleteContractCommand(new List<string> { draft, active }), default);
        Assert.True(result.IsSuccessful);
        Assert.Equal(1, result.Data); // only the Draft one deleted

        Assert.Equal(404, (await f.Get().Handle(new GetContractByIdQuery(draft), default)).StatusCode);
        Assert.True((await f.Get().Handle(new GetContractByIdQuery(active), default)).IsSuccessful);
    }

    [Fact]
    public async Task Delete_unknown_contract_is_404()
    {
        var f = NewFixture();
        var result = await f.Delete().Handle(new DeleteContractCommand("CTR-NONE"), default);
        Assert.Equal(404, result.StatusCode);
        Assert.Contains("NOT_FOUND", result.Errors);
    }

    // ══ UPDATE + TERMINATE (additive; ASSUMPTION-0144-01/02) ═══════════════════════════════════════

    private static UpdateContractCommand NewUpdate(
        string contractId,
        string? rfxId = null,
        string title = "2026 Framework (rev)",
        string effectiveFrom = "2026-10-01",
        string? effectiveTo = "2027-09-30",
        string? currency = "TRY",
        List<ClauseRefInput>? clauses = null,
        List<string>? evidenceRefs = null)
        => new(contractId, rfxId, title, effectiveFrom, effectiveTo, currency, clauses, evidenceRefs);

    [Fact]
    public async Task Update_draft_applies_changes()
    {
        var f = NewFixture();
        await SeedSupplier(f);
        var contractId = await CreateAsync(f);

        var result = await f.Update().Handle(NewUpdate(contractId, title: "Yeni Başlık"), default);
        Assert.True(result.IsSuccessful);
        Assert.Equal("Yeni Başlık", result.Data!.Title);
        Assert.Equal(ContractStatus.Draft, result.Data.Status);

        var read = await f.Get().Handle(new GetContractByIdQuery(contractId), default);
        Assert.Equal("Yeni Başlık", read.Data!.Title);
    }

    [Fact]
    public async Task Update_active_contract_is_409()
    {
        var f = NewFixture();
        await SeedSupplier(f);
        var contractId = await CreateAsync(f);
        await f.Activate().Handle(new ActivateContractCommand(contractId, null), default);

        var result = await f.Update().Handle(NewUpdate(contractId), default);
        Assert.False(result.IsSuccessful);
        Assert.Equal(409, result.StatusCode);
        Assert.Contains("INVALID_STATE", result.Errors);
    }

    [Fact]
    public async Task Update_unknown_rfx_is_404_fail_closed()
    {
        var f = NewFixture();
        await SeedSupplier(f);
        var contractId = await CreateAsync(f);

        var result = await f.Update().Handle(NewUpdate(contractId, rfxId: "RFX-NONE"), default);
        Assert.Equal(404, result.StatusCode);
        Assert.Contains("UNKNOWN_REFERENCE", result.Errors);
    }

    [Fact]
    public async Task Terminate_active_transitions_to_terminated()
    {
        var f = NewFixture();
        await SeedSupplier(f);
        var contractId = await CreateAsync(f);
        await f.Activate().Handle(new ActivateContractCommand(contractId, null), default);

        var result = await f.Terminate().Handle(new TerminateContractCommand(contractId), default);
        Assert.True(result.IsSuccessful);
        Assert.Equal(ContractStatus.Terminated, result.Data!.Status);
    }

    [Fact]
    public async Task Terminate_draft_contract_is_409()
    {
        var f = NewFixture();
        await SeedSupplier(f);
        var contractId = await CreateAsync(f);

        var result = await f.Terminate().Handle(new TerminateContractCommand(contractId), default);
        Assert.False(result.IsSuccessful);
        Assert.Equal(409, result.StatusCode);
        Assert.Contains("INVALID_STATE", result.Errors);
    }

    // ══ MOD-0140 DL-6 (AC-DL6-1, AC-DL6-2): relationship not Active → 422 SUPPLIER_NOT_TRANSACTABLE, nothing written ══
    [Theory]
    [InlineData(SupplierStatus.OnHold)]
    [InlineData(SupplierStatus.Blocked)]
    [InlineData(SupplierStatus.Inactive)]
    public async Task Dl6_create_with_a_not_active_supplier_is_422_not_transactable_and_writes_nothing(SupplierStatus status)
    {
        var f = NewFixture();
        await f.Suppliers.CreateAsync(new SupplierEntity { SupplierId = Sup1, Status = status }, default);

        var refused = await f.Create().Handle(NewCreate(), default);
        Assert.False(refused.IsSuccessful);
        Assert.Equal(422, refused.StatusCode);
        Assert.Equal("SUPPLIER_NOT_TRANSACTABLE", Assert.Single(refused.Errors));
        Assert.Empty(f.ContractStore);

        // Vacuity control: the same request with the relationship Active succeeds.
        f.SupplierStore.Single(s => s.SupplierId == Sup1).Status = SupplierStatus.Active;
        Assert.Equal(201, (await f.Create().Handle(NewCreate(), default)).StatusCode);
    }

    [Fact]
    public async Task Dl6_replay_after_the_supplier_closes_returns_the_existing_contract()
    {
        var f = NewFixture();
        await SeedSupplier(f);
        var first = await f.Create().Handle(NewCreate(idem: "ctr-dl6"), default);
        Assert.Equal(201, first.StatusCode);

        f.SupplierStore.Single(s => s.SupplierId == Sup1).Status = SupplierStatus.Blocked;
        var replay = await f.Create().Handle(NewCreate(idem: "ctr-dl6"), default);
        Assert.Equal(201, replay.StatusCode);
        Assert.Equal(first.Data!.ContractId, replay.Data!.ContractId);
        Assert.Single(f.ContractStore);
    }

    // ══════════════════════════════════════════════════════════════════════════════════════════════
    // MOD-0144 DL-6 — handler rules over the fake repository and a fixed clock (2026-12-09 12:00Z). The real host + real
    // Mongo half (permissions, isolation, the Mongo status filter, central-audit rows) is ContractingDl6HostTests.
    // ══════════════════════════════════════════════════════════════════════════════════════════════

    private const string Today = "2026-12-09";
    private const string Yesterday = "2026-12-08";

    private static async Task<ContractEntity> SeedContract(
        Fixture f, ContractStatus status, string? effectiveTo = "2027-09-30", string? submitKey = null, string? withdrawKey = null,
        string? activateKey = null, string? workflowInstanceId = null)
        => await f.Contracting.CreateAsync(new ContractEntity
        {
            ContractId = "CTR-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
            SupplierId = Sup1,
            Title = "Seeded",
            Status = status,
            EffectiveFrom = "2026-01-01",
            EffectiveTo = effectiveTo,
            Currency = "TRY",
            SubmitIdempotencyKey = submitKey,
            WithdrawIdempotencyKey = withdrawKey,
            ActivateIdempotencyKey = activateKey,
            WorkflowInstanceId = workflowInstanceId
        }, default);

    private static void AssertRefused<T>(Diten.Shared.Core.Response<T> response, int status, string code)
    {
        Assert.False(response.IsSuccessful);
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, Assert.Single(response.Errors));
    }

    // ── AC-1: submit ───────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Dl6_submit_moves_a_draft_to_in_review_and_keeps_the_key_on_the_record_only()
    {
        var f = NewFixture();
        var draft = await SeedContract(f, ContractStatus.Draft);

        var result = await f.Submit().Handle(new SubmitContractCommand(draft.ContractId, "s-1"), default);

        Assert.Equal(200, result.StatusCode);
        Assert.Equal(ContractStatus.InReview, result.Data!.Status);
        var stored = f.ContractStore.Single();
        Assert.Equal((ContractStatus.InReview, "s-1", 1), (stored.Status, stored.SubmitIdempotencyKey, stored.Version));
        Assert.DoesNotContain(typeof(ContractDto).GetProperties(), p => p.Name.Contains("Idempotency", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(ContractStatus.InReview, "2027-09-30")]
    [InlineData(ContractStatus.Active, "2027-09-30")]
    [InlineData(ContractStatus.Active, Yesterday)]      // seen as Expired
    [InlineData(ContractStatus.Terminated, "2027-09-30")]
    public async Task Dl6_submit_of_a_contract_that_is_not_a_draft_is_409_and_changes_nothing(ContractStatus status, string effectiveTo)
    {
        var f = NewFixture();
        var record = await SeedContract(f, status, effectiveTo);

        AssertRefused(await f.Submit().Handle(new SubmitContractCommand(record.ContractId, "s-1"), default), 409, "INVALID_STATE");
        var stored = f.ContractStore.Single();
        Assert.Equal((status, 0, (string?)null), (stored.Status, stored.Version, stored.SubmitIdempotencyKey));
    }

    [Fact]
    public async Task Dl6_submit_replay_with_the_same_key_returns_the_record_without_a_second_transition()
    {
        var f = NewFixture();
        var draft = await SeedContract(f, ContractStatus.Draft);
        Assert.Equal(200, (await f.Submit().Handle(new SubmitContractCommand(draft.ContractId, "s-1"), default)).StatusCode);

        var replay = await f.Submit().Handle(new SubmitContractCommand(draft.ContractId, "s-1"), default);
        Assert.Equal(200, replay.StatusCode);
        Assert.Equal(ContractStatus.InReview, replay.Data!.Status);
        Assert.Equal(1, f.ContractStore.Single().Version); // no second write

        // another key on the same InReview contract is not a replay → 409
        AssertRefused(await f.Submit().Handle(new SubmitContractCommand(draft.ContractId, "s-2"), default), 409, "INVALID_STATE");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Dl6_submit_without_an_idempotency_key_follows_404_409_422(string? key)
    {
        var f = NewFixture();
        var draft = await SeedContract(f, ContractStatus.Draft);
        var active = await SeedContract(f, ContractStatus.Active);

        AssertRefused(await f.Submit().Handle(new SubmitContractCommand("CTR-NONE", key), default), 404, "NOT_FOUND");
        AssertRefused(await f.Submit().Handle(new SubmitContractCommand(active.ContractId, key), default), 409, "INVALID_STATE");
        AssertRefused(await f.Submit().Handle(new SubmitContractCommand(draft.ContractId, key), default), 422, "VALIDATION_FAILED");
        Assert.All(f.ContractStore, c => Assert.Equal(0, c.Version));
        Assert.Equal(ContractStatus.Draft, f.ContractStore.Single(c => c.Id == draft.Id).Status);
    }

    [Fact]
    public async Task Dl6_submit_on_another_company_is_404()
    {
        var a = NewFixture(LeA);
        var draft = await SeedContract(a, ContractStatus.Draft);
        var b = new FakeContractingRepository(a.ContractStore, a.ClauseStore, TenantA, LeB);

        AssertRefused(await new SubmitContractHandler(b, a.Clock).Handle(new SubmitContractCommand(draft.ContractId, "s-1"), default), 404, "NOT_FOUND");
        Assert.Equal(ContractStatus.Draft, a.ContractStore.Single().Status);
    }

    // ── W-5: withdraw ──────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Dl6_withdraw_returns_an_in_review_contract_to_draft_which_can_then_be_updated_resubmitted_and_deleted()
    {
        var f = NewFixture();
        await SeedSupplier(f);
        var contractId = await CreateAsync(f);
        f.ContractStore.Single().WorkflowInstanceId = "LEGACY-ID"; // a pre-DL-6 value stays untouched
        Assert.Equal(200, (await f.Submit().Handle(new SubmitContractCommand(contractId, "s-1"), default)).StatusCode);

        var withdrawn = await f.Withdraw().Handle(new WithdrawContractCommand(contractId, "w-1"), default);
        Assert.Equal(200, withdrawn.StatusCode);
        Assert.Equal(ContractStatus.Draft, withdrawn.Data!.Status);
        Assert.Equal(("w-1", "LEGACY-ID"), (f.ContractStore.Single().WithdrawIdempotencyKey, f.ContractStore.Single().WorkflowInstanceId));

        // replay → the record, no second transition
        var versionAfter = f.ContractStore.Single().Version;
        Assert.Equal(200, (await f.Withdraw().Handle(new WithdrawContractCommand(contractId, "w-1"), default)).StatusCode);
        Assert.Equal(versionAfter, f.ContractStore.Single().Version);

        // Draft again: update works; the OLD submit key is 409, a NEW key submits
        Assert.Equal(200, (await f.Update().Handle(NewUpdate(contractId, title: "After withdraw"), default)).StatusCode);
        AssertRefused(await f.Submit().Handle(new SubmitContractCommand(contractId, "s-1"), default), 409, "INVALID_STATE");
        Assert.Equal(ContractStatus.InReview, (await f.Submit().Handle(new SubmitContractCommand(contractId, "s-2"), default)).Data!.Status);

        // the old withdraw key on the re-submitted contract is not a replay → 409
        AssertRefused(await f.Withdraw().Handle(new WithdrawContractCommand(contractId, "w-1"), default), 409, "INVALID_STATE");
        Assert.Equal(200, (await f.Withdraw().Handle(new WithdrawContractCommand(contractId, "w-2"), default)).StatusCode);
        Assert.True((await f.Delete().Handle(new DeleteContractCommand(contractId), default)).IsSuccessful);
        Assert.True(f.ContractStore.Single().IsDeleted);
    }

    [Theory]
    [InlineData(ContractStatus.Draft, "2027-09-30")]
    [InlineData(ContractStatus.Active, "2027-09-30")]
    [InlineData(ContractStatus.Active, Yesterday)]      // seen as Expired
    [InlineData(ContractStatus.Terminated, "2027-09-30")]
    public async Task Dl6_withdraw_of_a_contract_that_is_not_in_review_is_409_and_changes_nothing(ContractStatus status, string effectiveTo)
    {
        var f = NewFixture();
        var record = await SeedContract(f, status, effectiveTo);

        AssertRefused(await f.Withdraw().Handle(new WithdrawContractCommand(record.ContractId, "w-1"), default), 409, "INVALID_STATE");
        var stored = f.ContractStore.Single();
        Assert.Equal((status, 0, (string?)null), (stored.Status, stored.Version, stored.WithdrawIdempotencyKey));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Dl6_withdraw_without_an_idempotency_key_follows_404_409_422(string? key)
    {
        var f = NewFixture();
        var inReview = await SeedContract(f, ContractStatus.InReview);
        var active = await SeedContract(f, ContractStatus.Active);

        AssertRefused(await f.Withdraw().Handle(new WithdrawContractCommand("CTR-NONE", key), default), 404, "NOT_FOUND");
        AssertRefused(await f.Withdraw().Handle(new WithdrawContractCommand(active.ContractId, key), default), 409, "INVALID_STATE");
        AssertRefused(await f.Withdraw().Handle(new WithdrawContractCommand(inReview.ContractId, key), default), 422, "VALIDATION_FAILED");
        Assert.Equal((ContractStatus.InReview, 0), (f.ContractStore.Single(c => c.Id == inReview.Id).Status, f.ContractStore.Single(c => c.Id == inReview.Id).Version));
    }

    // ── AC-3 / W-4: Expired is derived at read time (UTC day; the EffectiveTo day is still valid) ─────────────

    [Theory]
    [InlineData(ContractStatus.Active, Yesterday, ContractStatus.Expired)]
    [InlineData(ContractStatus.Active, Today, ContractStatus.Active)]
    [InlineData(ContractStatus.Active, null, ContractStatus.Active)]
    [InlineData(ContractStatus.Draft, Yesterday, ContractStatus.Draft)]
    [InlineData(ContractStatus.InReview, Yesterday, ContractStatus.InReview)]
    [InlineData(ContractStatus.Terminated, Yesterday, ContractStatus.Terminated)]
    public async Task Dl6_read_shows_the_derived_status(ContractStatus stored, string? effectiveTo, ContractStatus seen)
    {
        var f = NewFixture();
        var record = await SeedContract(f, stored, effectiveTo);

        Assert.Equal(seen, (await f.Get().Handle(new GetContractByIdQuery(record.ContractId), default)).Data!.Status);
        Assert.Equal(seen, (await f.ListContracts().Handle(new ListContractsQuery(), default)).Data!.Items.Single().Status);
        Assert.Equal(stored, f.ContractStore.Single().Status); // nothing written
    }

    [Fact]
    public async Task Dl6_the_day_boundary_is_UTC_even_when_the_local_date_is_already_the_next_day()
    {
        var f = NewFixture();
        f.Clock = new FixedClock(new DateTimeOffset(2026, 12, 1, 22, 30, 0, TimeSpan.Zero), FixedClock.UtcPlus3); // local 2026-12-02 01:30
        var record = await SeedContract(f, ContractStatus.Active, "2026-12-01");

        Assert.Equal(ContractStatus.Active, (await f.Get().Handle(new GetContractByIdQuery(record.ContractId), default)).Data!.Status);

        f.Clock.UtcNow = new DateTimeOffset(2026, 12, 2, 0, 30, 0, TimeSpan.Zero);
        Assert.Equal(ContractStatus.Expired, (await f.Get().Handle(new GetContractByIdQuery(record.ContractId), default)).Data!.Status);
    }

    [Fact]
    public async Task Dl6_the_list_status_filter_uses_the_derived_status()
    {
        var f = NewFixture();
        var expired = await SeedContract(f, ContractStatus.Active, Yesterday);
        var active = await SeedContract(f, ContractStatus.Active, Today);

        var onlyExpired = (await f.ListContracts().Handle(new ListContractsQuery(Status: ContractStatus.Expired), default)).Data!.Items;
        Assert.Equal([expired.ContractId], onlyExpired.Select(c => c.ContractId));
        var onlyActive = (await f.ListContracts().Handle(new ListContractsQuery(Status: ContractStatus.Active), default)).Data!.Items;
        Assert.Equal([active.ContractId], onlyActive.Select(c => c.ContractId));
    }

    // ── AC-4 / W-5: an Expired (stored Active) contract can be terminated ───────────────────────────

    [Fact]
    public async Task Dl6_a_contract_seen_as_expired_is_terminated()
    {
        var f = NewFixture();
        var record = await SeedContract(f, ContractStatus.Active, Yesterday);
        Assert.Equal(ContractStatus.Expired, (await f.Get().Handle(new GetContractByIdQuery(record.ContractId), default)).Data!.Status);

        var result = await f.Terminate().Handle(new TerminateContractCommand(record.ContractId), default);
        Assert.Equal(200, result.StatusCode);
        Assert.Equal(ContractStatus.Terminated, result.Data!.Status);
        Assert.Equal(ContractStatus.Terminated, (await f.Get().Handle(new GetContractByIdQuery(record.ContractId), default)).Data!.Status);
    }

    // ── X-2: activation with a past EffectiveTo is 422 CONTRACT_EFFECTIVE_TO_PAST ─────────────────────────

    [Theory]
    [InlineData(ContractStatus.Draft)]
    [InlineData(ContractStatus.InReview)]
    public async Task Dl6_activating_with_a_past_effective_to_is_422_and_writes_nothing(ContractStatus status)
    {
        var f = NewFixture();
        var record = await SeedContract(f, status, Yesterday);

        AssertRefused(await f.Activate().Handle(new ActivateContractCommand(record.ContractId, "a-1"), default), 422, "CONTRACT_EFFECTIVE_TO_PAST");
        var stored = f.ContractStore.Single();
        Assert.Equal((status, 0, (string?)null, (string?)null), (stored.Status, stored.Version, stored.ActivateIdempotencyKey, stored.WorkflowInstanceId));
    }

    [Theory]
    [InlineData(Today)]
    [InlineData(null)]
    public async Task Dl6_activating_on_the_effective_to_day_or_without_an_end_is_200(string? effectiveTo)
    {
        var f = NewFixture();
        var record = await SeedContract(f, ContractStatus.Draft, effectiveTo);

        var result = await f.Activate().Handle(new ActivateContractCommand(record.ContractId, "a-1"), default);
        Assert.Equal(200, result.StatusCode);
        Assert.Equal(ContractStatus.Active, result.Data!.Status);
        Assert.Null(result.Data.WorkflowInstanceId);
    }

    [Fact]
    public async Task Dl6_activation_reads_the_UTC_day_late_evening_passes_and_after_midnight_is_refused()
    {
        var f = NewFixture();
        f.Clock = new FixedClock(new DateTimeOffset(2026, 12, 1, 23, 30, 0, TimeSpan.Zero), FixedClock.UtcPlus3); // local 2026-12-02 02:30
        var first = await SeedContract(f, ContractStatus.Draft, "2026-12-01");
        var second = await SeedContract(f, ContractStatus.Draft, "2026-12-01");

        Assert.Equal(200, (await f.Activate().Handle(new ActivateContractCommand(first.ContractId, "a-1"), default)).StatusCode);

        f.Clock.UtcNow = new DateTimeOffset(2026, 12, 2, 0, 30, 0, TimeSpan.Zero);
        AssertRefused(await f.Activate().Handle(new ActivateContractCommand(second.ContractId, "a-2"), default), 422, "CONTRACT_EFFECTIVE_TO_PAST");
    }

    [Fact]
    public async Task Dl6_activation_order_404_then_replay_then_409_then_422()
    {
        var f = NewFixture();
        var terminated = await SeedContract(f, ContractStatus.Terminated, Yesterday);
        var alreadyActive = await SeedContract(f, ContractStatus.Active, Yesterday, activateKey: "a-1");

        AssertRefused(await f.Activate().Handle(new ActivateContractCommand("CTR-NONE", "a-1"), default), 404, "NOT_FOUND");
        AssertRefused(await f.Activate().Handle(new ActivateContractCommand(terminated.ContractId, "a-1"), default), 409, "INVALID_STATE");
        var replay = await f.Activate().Handle(new ActivateContractCommand(alreadyActive.ContractId, "a-1"), default);
        Assert.Equal(200, replay.StatusCode);                       // the replay comes before the date rule
        Assert.Equal(ContractStatus.Expired, replay.Data!.Status);  // and reads as it is
        Assert.All(f.ContractStore, c => Assert.Equal(0, c.Version));
    }

    // ── AC-5 / M-4: update with an empty currency ───────────────────────────────────────────────────

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Dl6_update_with_an_empty_currency_follows_404_409_422_and_changes_nothing(string? currency)
    {
        var f = NewFixture();
        var draft = await SeedContract(f, ContractStatus.Draft);
        var active = await SeedContract(f, ContractStatus.Active);

        AssertRefused(await f.Update().Handle(NewUpdate("CTR-NONE", currency: currency), default), 404, "NOT_FOUND");
        AssertRefused(await f.Update().Handle(NewUpdate(active.ContractId, currency: currency), default), 409, "INVALID_STATE");
        AssertRefused(await f.Update().Handle(NewUpdate(draft.ContractId, currency: currency), default), 422, "VALIDATION_FAILED");
        var stored = f.ContractStore.Single(c => c.Id == draft.Id);
        Assert.Equal(("TRY", "Seeded", 0), (stored.Currency, stored.Title, stored.Version));
    }

    [Fact]
    public void Dl6_the_validators_carry_no_currency_rule_the_handlers_do()
    {
        // The pipeline validator answers 400; the currency rule must answer 422 (pack §8 Revizyon 3) — so it is not there.
        Assert.True(new CreateContractValidator().Validate(NewCreate(currency: null)).IsValid);
        Assert.True(new UpdateContractValidator().Validate(NewUpdate("CTR-1", currency: "")).IsValid);
        foreach (var file in new[] { "CreateContractValidator.cs", "UpdateContractValidator.cs" })
        {
            var text = Diten.ProcurementService.Api.Tests.Suppliers.Contract.SupplierContractChecks.Read(
                "services/Diten.ProcurementService/src/Diten.ProcurementService.Application/Features/Contract/Validators/" + file);
            Assert.DoesNotContain("Currency", text, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Dl6_no_fixed_currency_and_no_invented_workflow_id_remain_in_the_contract_feature()
    {
        var root = Path.Combine(Diten.ProcurementService.Api.Tests.Suppliers.Contract.SupplierContractChecks.RepoRoot,
            "services/Diten.ProcurementService/src/Diten.ProcurementService.Application/Features/Contract");
        var files = Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories).ToList();
        Assert.NotEmpty(files);
        var hits = files.SelectMany(file => File.ReadAllLines(file)
                .Select((line, i) => (file, line, i))
                .Where(x => x.line.Contains("\"USD\"", StringComparison.Ordinal) || x.line.Contains("\"WF-\"", StringComparison.Ordinal)))
            .Select(x => $"{Path.GetFileName(x.file)}:{x.i + 1}: {x.line.Trim()}")
            .ToList();
        Assert.True(hits.Count == 0, string.Join(Environment.NewLine, hits));
    }

    // ── D-02 / J-4: a contract links only an Awarded RFx whose award went to its supplier ──────────────────

    [Fact]
    public async Task Dl6_create_with_an_rfx_awarded_to_the_supplier_is_201_and_without_rfx_too()
    {
        var f = NewFixture();
        await SeedSupplier(f);
        await SeedRfx(f);

        Assert.Equal(Rfx1, (await f.Create().Handle(NewCreate(rfxId: Rfx1), default)).Data!.RfxId);
        Assert.Equal(201, (await f.Create().Handle(NewCreate(rfxId: null), default)).StatusCode);
    }

    [Theory]
    [InlineData(RfxStatus.Draft, Sup1)]
    [InlineData(RfxStatus.Published, Sup1)]
    [InlineData(RfxStatus.Evaluating, Sup1)]
    [InlineData(RfxStatus.Cancelled, Sup1)]
    [InlineData(RfxStatus.Closed, Sup1)]          // J-4: closed after the award, even to the same supplier
    [InlineData(RfxStatus.Awarded, "SUP-OTHER")]  // awarded to another supplier
    public async Task Dl6_create_with_an_rfx_not_awarded_to_the_supplier_is_422_and_writes_nothing(RfxStatus status, string awardedTo)
    {
        var f = NewFixture();
        await SeedSupplier(f);
        await SeedRfx(f, status, awardedTo);

        AssertRefused(await f.Create().Handle(NewCreate(rfxId: Rfx1), default), 422, "CONTRACT_RFX_NOT_AWARDED_TO_SUPPLIER");
        Assert.Empty(f.ContractStore);
    }

    [Theory]
    [InlineData(RfxStatus.Published, Sup1)]
    [InlineData(RfxStatus.Awarded, "SUP-OTHER")]
    public async Task Dl6_update_with_an_rfx_not_awarded_to_the_contracts_supplier_is_422_and_changes_nothing(RfxStatus status, string awardedTo)
    {
        var f = NewFixture();
        var draft = await SeedContract(f, ContractStatus.Draft);
        await SeedRfx(f, status, awardedTo);

        AssertRefused(await f.Update().Handle(NewUpdate(draft.ContractId, rfxId: Rfx1), default), 422, "CONTRACT_RFX_NOT_AWARDED_TO_SUPPLIER");
        var stored = f.ContractStore.Single();
        Assert.Equal(((string?)null, 0), (stored.RfxId, stored.Version));

        await SeedRfx(f, rfxId: "RFX-OK");
        Assert.Equal("RFX-OK", (await f.Update().Handle(NewUpdate(draft.ContractId, rfxId: "RFX-OK"), default)).Data!.RfxId);
    }

    [Fact]
    public async Task Dl6_rfx_rule_order_unknown_rfx_404_supplier_first_then_rfx_rule_then_clause()
    {
        var f = NewFixture();
        await SeedRfx(f, RfxStatus.Published);

        // unknown supplier + un-awarded RFx → the supplier's 404
        AssertRefused(await f.Create().Handle(NewCreate(rfxId: Rfx1), default), 404, "UNKNOWN_REFERENCE");

        // not-transactable supplier + un-awarded RFx → the supplier rule (MOD-0140 DL-6) first
        await f.Suppliers.CreateAsync(new SupplierEntity { SupplierId = Sup1, Status = SupplierStatus.Blocked }, default);
        AssertRefused(await f.Create().Handle(NewCreate(rfxId: Rfx1), default), 422, "SUPPLIER_NOT_TRANSACTABLE");
        f.SupplierStore.Single().Status = SupplierStatus.Active;

        // unknown RFx → 404, not the new 422
        AssertRefused(await f.Create().Handle(NewCreate(rfxId: "RFX-NONE"), default), 404, "UNKNOWN_REFERENCE");

        // un-awarded RFx + unknown clause → the RFx rule before the clause's VALIDATION_FAILED
        var withBadClause = NewCreate(rfxId: Rfx1, clauses: [new ClauseRefInput("CL-NONE", null, null)]);
        AssertRefused(await f.Create().Handle(withBadClause, default), 422, "CONTRACT_RFX_NOT_AWARDED_TO_SUPPLIER");

        // update: Active contract + un-awarded RFx → 409 first
        var active = await SeedContract(f, ContractStatus.Active);
        AssertRefused(await f.Update().Handle(NewUpdate(active.ContractId, rfxId: Rfx1), default), 409, "INVALID_STATE");
        Assert.Single(f.ContractStore);
    }
}
