using Diten.BuildingBlocks.ModuleRegistration.Abstractions;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.ModuleRegistration;
using Diten.Platform.Domain.Entities;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Repositories;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;
using static Diten.Platform.Application.Tests.GlobalApplicability.GlobalApplicabilityTestDependencies;

namespace Diten.Platform.Application.Tests.ModuleRegistration;

// SELF-REG Faz 1 — idempotent reconcile + ownership rules over a pushed module manifest.
public sealed class RegisterModuleManifestCommandHandlerTests
{
    [Fact]
    public async Task First_register_creates_catalog_pages_actions_and_syncs_permissions()
    {
        var (handler, catalog, pages, actions, sync) = Build();

        var result = await handler.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest()), CancellationToken.None);

        Assert.True(result.IsSuccessful);
        Assert.Equal("created", result.Data!.CatalogAction);
        Assert.Equal(1, result.Data.PagesUpserted);
        Assert.Equal(3, result.Data.ActionsUpserted);
        Assert.Equal(4, result.Data.PermissionsSynced); // read (page) + create/update/delete (actions)

        var item = Assert.Single(catalog.Items);
        Assert.Equal("GOLDENSLIM", item.ModuleCode);
        Assert.Equal("DevEnablement", item.Domain);
        Assert.Equal(ModuleCatalogStatus.Active, item.Status);
        Assert.Single(pages.Items);
        Assert.Equal(3, actions.Items.Count);
        Assert.Equal(
            new[] { "goldenslim.records.read", "goldenslim.records.create", "goldenslim.records.update", "goldenslim.records.delete" }.OrderBy(k => k),
            sync.SyncedKeys.OrderBy(k => k));
    }

    [Fact]
    public async Task Explicit_permission_owner_flows_in_descriptor_order_and_replay_converges_to_the_same_payloads()
    {
        var (handler, catalog, pages, actions, sync) = Build();
        var command = new RegisterModuleManifestCommand(ProductManifestWithPermissionOwners(), "DITENMDMSERVICE");

        var first = await handler.Handle(command, CancellationToken.None);
        var firstPass = sync.Synced.ToArray();
        var second = await handler.Handle(command, CancellationToken.None);
        var replayPass = sync.Synced.Skip(firstPass.Length).ToArray();

        Assert.True(first.IsSuccessful);
        Assert.True(second.IsSuccessful);
        Assert.Equal(5, first.Data!.PermissionsSynced);
        Assert.Equal(5, second.Data!.PermissionsSynced);
        Assert.Equal(
            [
                ("mdm.brands.read", "BRAND-PRODUCT-MASTER", "Tenant"),
                ("mdm.brands.read", "BRAND-PRODUCT-MASTER", "Tenant"),
                ("mdm.global-products.read", "PRODUCT-ITEM-SKU-MASTER", "Tenant"),
                ("mdm.gskus.update", "PRODUCT-ITEM-SKU-MASTER", "Tenant"),
                ("mdm.brands.read", "BRAND-PRODUCT-MASTER", "Tenant")
            ],
            firstPass);
        Assert.Equal(firstPass, replayPass);
        Assert.Single(catalog.Items);
        Assert.Equal(2, pages.Items.Count);
        Assert.Equal(3, actions.Items.Count);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Brand_owner_and_product_consumer_registration_order_and_replay_converge(bool ownerRegistersFirst)
    {
        var (handler, catalog, pages, _, sync) = Build();
        var owner = new RegisterModuleManifestCommand(BrandOwnerManifest());
        var consumer = new RegisterModuleManifestCommand(ProductBrandConsumerManifest(), "DITENMDMSERVICE");
        RegisterModuleManifestCommand[] ordered = ownerRegistersFirst ? [owner, consumer] : [consumer, owner];

        foreach (var command in ordered)
        {
            Assert.True((await handler.Handle(command, CancellationToken.None)).IsSuccessful);
        }

        foreach (var command in ordered)
        {
            Assert.True((await handler.Handle(command, CancellationToken.None)).IsSuccessful);
        }

        Assert.Equal(2, catalog.Items.Count);
        Assert.Contains(catalog.Items, item => item.ModuleCode == "BRAND-PRODUCT-MASTER");
        Assert.Contains(catalog.Items, item => item.ModuleCode == "PRODUCT-ITEM-SKU-MASTER");
        Assert.Equal(2, pages.Items.Count);
        var brandPayloads = sync.Synced
            .Where(item => item.Key == "mdm.brands.read")
            .ToArray();
        Assert.Equal(4, brandPayloads.Length);
        Assert.All(brandPayloads, item =>
        {
            Assert.Equal("BRAND-PRODUCT-MASTER", item.ModuleCode);
            Assert.Equal("Tenant", item.Scope);
        });
    }

    [Fact]
    public async Task Re_register_same_manifest_is_idempotent_no_duplicates()
    {
        var (handler, catalog, pages, actions, _) = Build();

        await handler.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest()), CancellationToken.None);
        var second = await handler.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest()), CancellationToken.None);

        Assert.Equal("updated", second.Data!.CatalogAction);
        Assert.Single(catalog.Items);   // no duplicate catalog row
        Assert.Single(pages.Items);     // no duplicate page
        Assert.Equal(3, actions.Items.Count); // no duplicate actions
    }

    [Fact]
    public async Task Re_register_preserves_operator_soft_fields_and_refreshes_hard_fields()
    {
        var (handler, catalog, _, _, _) = Build();
        // Operator-curated catalog item: changed Domain/Service/DisplayName/SortOrder/IsTenantAssignable.
        catalog.Items.Add(new ModuleCatalogItem
        {
            ModuleCode = "GOLDENSLIM",
            ModuleName = "Stale Name",
            ModuleVersion = "0.0.1",
            DisplayName = "Operator Display",
            Domain = "OPERATOR-DOMAIN",
            Service = "OPERATOR-SERVICE",
            IsTenantAssignable = false,
            SortOrder = 5,
            Status = ModuleCatalogStatus.Inactive
        });

        await handler.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest()), CancellationToken.None);

        var item = Assert.Single(catalog.Items);
        // HARD refreshed:
        Assert.Equal("Golden Reference Slim", item.ModuleName);
        Assert.Equal("1.0.0", item.ModuleVersion);
        // SOFT (operator-owned) preserved:
        Assert.Equal("OPERATOR-DOMAIN", item.Domain);
        Assert.Equal("OPERATOR-SERVICE", item.Service);
        Assert.Equal("Operator Display", item.DisplayName);
        Assert.False(item.IsTenantAssignable);
        Assert.Equal(5, item.SortOrder);
        Assert.Equal(ModuleCatalogStatus.Inactive, item.Status);
    }

    [Fact]
    public async Task First_register_seeds_the_module_icon_from_the_manifest()
    {
        var (handler, catalog, _, _, _) = Build();

        // FIX-MODULE-ICON — SOFT: the manifest's default icon is seeded once on first registration.
        await handler.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest() with { Icon = "bx-collection" }), CancellationToken.None);

        var item = Assert.Single(catalog.Items);
        Assert.Equal("bx-collection", item.Icon);
    }

    [Fact]
    public async Task Re_register_preserves_the_operator_icon_override()
    {
        var (handler, catalog, _, _, _) = Build();
        // Operator picked a different icon in the catalog after the first seed.
        catalog.Items.Add(new ModuleCatalogItem
        {
            ModuleCode = "GOLDENSLIM",
            ModuleName = "Stale Name",
            ModuleVersion = "0.0.1",
            Icon = "bx-star"
        });

        await handler.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest() with { Icon = "bx-collection" }), CancellationToken.None);

        // FIX-MODULE-ICON — SOFT: a re-push NEVER overwrites the operator's icon.
        var item = Assert.Single(catalog.Items);
        Assert.Equal("bx-star", item.Icon);
    }

    [Fact]
    public async Task Baseline_flag_is_seeded_on_create_and_refreshed_on_re_register()
    {
        var (handler, catalog, _, _, _) = Build();

        // First register with IsBaseline=true → seeded HARD.
        await handler.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest() with { IsBaseline = true }), CancellationToken.None);
        Assert.True(Assert.Single(catalog.Items).IsBaseline);

        // Re-register the SAME module now declaring IsBaseline=false → HARD, so it is refreshed (unlike SOFT fields).
        await handler.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest() with { IsBaseline = false }), CancellationToken.None);
        Assert.False(Assert.Single(catalog.Items).IsBaseline);
    }

    [Fact]
    public async Task Unknown_manifest_domain_is_auto_registered_and_becomes_the_module_domain()
    {
        var (handler, catalog, _, _, _, domains) = BuildFull();
        var before = domains.Items.Count;

        // FIX-SELFREG-DOMAIN-REGISTER — a domain not present in the lookup is auto-created (SOFT, active).
        await handler.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest() with { Domain = "Brand New Domain" }), CancellationToken.None);

        var created = Assert.Single(domains.Items, d => d.DisplayName == "Brand New Domain");
        // FIX-DOMAIN-DEDUP — canonical Code is now the SHARED normalizer's UPPERCASE-no-separator form (was
        // "BRAND-NEW-DOMAIN"), identical to what the seed + create paths produce, so no cross-format duplicate.
        Assert.Equal("BRANDNEWDOMAIN", created.Code);
        Assert.Equal("BRANDNEWDOMAIN", created.CodeKey);
        Assert.True(created.IsActive);
        Assert.Equal(before + 1, domains.Items.Count);
        Assert.Equal("BRANDNEWDOMAIN", Assert.Single(catalog.Items).Domain); // module domain = canonical Code
    }

    [Fact]
    public async Task Auto_registered_domain_is_reused_on_re_register_no_duplicate()
    {
        var (handler, _, _, _, _, domains) = BuildFull();
        var manifest = GoldenSlimManifest() with { Domain = "Brand New Domain" };

        await handler.Handle(new RegisterModuleManifestCommand(manifest), CancellationToken.None);
        await handler.Handle(new RegisterModuleManifestCommand(manifest), CancellationToken.None);

        Assert.Single(domains.Items, d => d.DisplayName == "Brand New Domain"); // idempotent — no duplicate
    }

    [Fact]
    public async Task Deactivated_domain_is_reused_not_recreated()
    {
        var (handler, catalog, _, _, _, domains) = BuildFull();
        // Operator deactivated a domain — a re-push must NOT recreate/reactivate it (respects operator intent).
        domains.Items.Add(new ModuleDomain { Code = "SETTINGS", DisplayName = "Settings", IsActive = false });
        var before = domains.Items.Count;

        await handler.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest() with { Domain = "Settings" }), CancellationToken.None);

        Assert.Equal(before, domains.Items.Count);                  // no new row
        Assert.Equal("SETTINGS", Assert.Single(catalog.Items).Domain); // resolved to the existing (inactive) Code
    }

    [Fact]
    public async Task Page_upsert_refreshes_route_and_prunes_pages_not_in_the_manifest()
    {
        var (handler, _, pages, _, _) = Build();

        await handler.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest("/GoldenReferenceSlim")), CancellationToken.None);
        // A page on this (code-owned) module that the manifest does NOT declare → an orphan.
        pages.Items.Add(new ModulePageDescriptor
        {
            TenantId = Guid.Empty,
            ModuleCode = "GOLDENSLIM",
            PageCode = "OPERATOR_PAGE",
            DisplayName = "Operator Page",
            RoutePath = "/GoldenSlim/Operator"
        });

        // Re-register with a CHANGED route for the code-owned RECORDS page.
        var second = await handler.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest("/GoldenReferenceSlim/V2")), CancellationToken.None);

        Assert.True(second.IsSuccessful);
        var records = Assert.Single(pages.Items, p => p.PageCode == "RECORDS" && !p.IsDeleted);
        Assert.Equal("/GoldenReferenceSlim/V2", records.RoutePath); // HARD route refreshed
        // MC-6 — authoritative: the orphan page is pruned (soft-deleted), not preserved.
        Assert.Contains(pages.Items, p => p.PageCode == "OPERATOR_PAGE" && p.IsDeleted);
        Assert.Equal(1, second.Data!.PagesPruned);
        Assert.Single(pages.Items, p => !p.IsDeleted); // only RECORDS is live
    }

    [Fact]
    public async Task Protected_product_matching_owner_creates_binding_and_replays_idempotently()
    {
        var (handler, catalog, pages, _, _) = Build();
        var command = new RegisterModuleManifestCommand(ProductManifest(), "DITENMDMSERVICE");

        var first = await handler.Handle(command, CancellationToken.None);
        var second = await handler.Handle(command, CancellationToken.None);

        Assert.True(first.IsSuccessful);
        Assert.True(second.IsSuccessful);
        Assert.Equal("updated", second.Data!.CatalogAction);
        Assert.Equal("DITENMDMSERVICE", Assert.Single(catalog.Items).ProducerOwnerCode);
        Assert.Single(pages.Items);
    }

    [Fact]
    public async Task Protected_product_body_service_mismatch_fails_before_mutation()
    {
        var (handler, catalog, pages, _, sync) = Build();
        var manifest = ProductManifest() with { Service = "SomeOtherService" };

        var result = await handler.Handle(new RegisterModuleManifestCommand(manifest, "DITENMDMSERVICE"), CancellationToken.None);

        Assert.False(result.IsSuccessful);
        Assert.Empty(catalog.Items);
        Assert.Empty(pages.Items);
        Assert.Empty(sync.SyncedKeys);
    }

    [Fact]
    public async Task Protected_product_active_collision_fails_before_mutation()
    {
        var (handler, catalog, pages, _, sync) = Build();
        catalog.Items.Add(new ModuleCatalogItem
        {
            ModuleCode = "PRODUCT-ITEM-SKU-MASTER",
            ModuleName = "ProductItemSkuMaster",
            ProducerOwnerCode = "SOMEOTHEROWNER",
            Origin = ModuleCatalogOrigin.SelfRegistered
        });

        var result = await handler.Handle(new RegisterModuleManifestCommand(ProductManifest(), "DITENMDMSERVICE"), CancellationToken.None);

        Assert.False(result.IsSuccessful);
        Assert.Empty(pages.Items);
        Assert.Empty(sync.SyncedKeys);
    }

    [Fact]
    public async Task Protected_product_soft_deleted_collision_fails_without_restore()
    {
        var (handler, catalog, pages, _, sync) = Build();
        var collision = new ModuleCatalogItem
        {
            ModuleCode = "PRODUCT-ITEM-SKU-MASTER",
            ModuleName = "ProductItemSkuMaster",
            ProducerOwnerCode = "SOMEOTHEROWNER",
            Origin = ModuleCatalogOrigin.SelfRegistered,
            IsDeleted = true
        };
        catalog.Items.Add(collision);

        var result = await handler.Handle(new RegisterModuleManifestCommand(ProductManifest(), "DITENMDMSERVICE"), CancellationToken.None);

        Assert.False(result.IsSuccessful);
        Assert.True(collision.IsDeleted);
        Assert.Empty(pages.Items);
        Assert.Empty(sync.SyncedKeys);
    }

    [Fact]
    public async Task Protected_product_same_identity_soft_deleted_row_restores_after_guard()
    {
        var (handler, catalog, _, _, _) = Build();
        var existing = new ModuleCatalogItem
        {
            ModuleCode = "PRODUCT-ITEM-SKU-MASTER",
            ModuleName = "ProductItemSkuMaster",
            ProducerOwnerCode = "DITENMDMSERVICE",
            Origin = ModuleCatalogOrigin.SelfRegistered,
            IsDeleted = true
        };
        catalog.Items.Add(existing);

        var result = await handler.Handle(new RegisterModuleManifestCommand(ProductManifest(), "DITENMDMSERVICE"), CancellationToken.None);

        Assert.True(result.IsSuccessful);
        Assert.False(existing.IsDeleted);
        Assert.Equal("updated", result.Data!.CatalogAction);
    }

    // ── MOD-0049-FU01 FIX-01 — a credentialed push never takes over a code another service holds ──

    private static ModuleManifestDocument BusinessPartnerManifest() =>
        ProductManifest() with { ModuleCode = "business-partner-master", ModuleName = "BusinessPartnerMaster" };

    [Fact]
    public async Task FIX01_a_credentialed_push_creates_a_new_module_of_its_service_and_replays()
    {
        var (handler, catalog, pages, _, _) = Build();
        var command = new RegisterModuleManifestCommand(BusinessPartnerManifest(), "DITENMDMSERVICE");

        var first = await handler.Handle(command, CancellationToken.None);
        var second = await handler.Handle(command, CancellationToken.None);

        Assert.True(first.IsSuccessful);
        Assert.Equal("created", first.Data!.CatalogAction);
        Assert.True(second.IsSuccessful);
        Assert.Equal("updated", second.Data!.CatalogAction);
        Assert.Equal("BUSINESS-PARTNER-MASTER", Assert.Single(catalog.Items).ModuleCode);
        Assert.Single(pages.Items);
    }

    [Theory]
    [InlineData("DITENINVENTORYSERVICE", false)]
    [InlineData("DITENINVENTORYSERVICE", true)]
    [InlineData("", false)]
    public async Task FIX01_a_credentialed_push_onto_another_services_code_fails_before_mutation(string holderService, bool softDeleted)
    {
        var (handler, catalog, pages, _, sync) = Build();
        var held = new ModuleCatalogItem
        {
            ModuleCode = "BUSINESS-PARTNER-MASTER",
            ModuleName = "Held By Someone Else",
            ModuleVersion = "9.9.9",
            Service = holderService,
            IsDeleted = softDeleted
        };
        catalog.Items.Add(held);

        var result = await handler.Handle(
            new RegisterModuleManifestCommand(BusinessPartnerManifest(), "DITENMDMSERVICE"), CancellationToken.None);

        Assert.False(result.IsSuccessful);
        Assert.Equal(409, result.StatusCode);
        Assert.Equal("Held By Someone Else", held.ModuleName);
        Assert.Equal("9.9.9", held.ModuleVersion);
        Assert.Equal(softDeleted, held.IsDeleted);
        Assert.Empty(pages.Items);
        Assert.Empty(sync.SyncedKeys);
    }

    [Fact]
    public async Task FIX01_the_same_push_without_a_credential_keeps_the_shared_key_semantics()
    {
        // The headerless path is not narrowed by FIX-01: no producer, no ownership check.
        var (handler, catalog, _, _, _) = Build();
        catalog.Items.Add(new ModuleCatalogItem
        {
            ModuleCode = "BUSINESS-PARTNER-MASTER", ModuleName = "Stale", Service = "DITENINVENTORYSERVICE"
        });

        var result = await handler.Handle(new RegisterModuleManifestCommand(BusinessPartnerManifest()), CancellationToken.None);

        Assert.True(result.IsSuccessful);
        Assert.Equal("BusinessPartnerMaster", Assert.Single(catalog.Items).ModuleName);
    }

    // ── WP-PLATFORM-AUDIT-INTX-01 FIX1 — what the catalogue's audit record says about a push ──

    [Fact]
    public async Task A_re_push_that_only_moves_the_permission_surface_is_recorded_with_the_added_and_removed_codes()
    {
        var (handler, recorder) = BuildRecording();
        await handler.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest()), CancellationToken.None);

        // Same module identity; DELETE is gone and an EXPORT action arrived; a REPORTS page arrived.
        var moved = new ModuleManifestDocument(
            "GOLDENSLIM", "Golden Reference Slim", "Golden Slim", "DevEnablement", "DevEnablement", "1.0.0", true, 100,
            [
                new ModuleManifestPage("RECORDS", "Records", "/GoldenReferenceSlim", "goldenslim.records.read", null, true, "List", 10,
                [
                    new ModuleManifestAction("CREATE", "Create", "goldenslim.records.create", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("UPDATE", "Edit", "goldenslim.records.update", "RowAction", 20, false, false, true),
                    new ModuleManifestAction("EXPORT", "Export", "goldenslim.records.export", "Toolbar", 40, false, true, false)
                ]),
                new ModuleManifestPage("REPORTS", "Reports", "/GoldenReferenceSlim/Reports", "goldenslim.reports.read", null, true, "List", 20, [])
            ]);
        recorder.Calls.Clear();
        await handler.Handle(new RegisterModuleManifestCommand(moved), CancellationToken.None);

        var call = Assert.Single(recorder.Calls);
        Assert.True(call.Effective, "a re-push that changed the permission surface left no record");
        Assert.Equal(new[] { "REPORTS" }, (string[])call.Descriptor.AuditMetadata!["PagesAdded"]!);
        Assert.Empty((string[])call.Descriptor.AuditMetadata!["PagesRemoved"]!);
        Assert.Equal(new[] { "RECORDS/EXPORT" }, (string[])call.Descriptor.AuditMetadata!["ActionsAdded"]!);
        Assert.Equal(new[] { "RECORDS/DELETE" }, (string[])call.Descriptor.AuditMetadata!["ActionsRemoved"]!);
    }

    [Fact]
    public async Task An_identical_re_push_changes_nothing_and_records_nothing()
    {
        var (handler, recorder) = BuildRecording();
        await handler.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest()), CancellationToken.None);
        recorder.Calls.Clear();

        await handler.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest()), CancellationToken.None);

        Assert.False(Assert.Single(recorder.Calls).Effective);
    }

    [Fact]
    public async Task A_first_push_records_every_page_and_action_it_adds()
    {
        var (handler, recorder) = BuildRecording();

        await handler.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest()), CancellationToken.None);

        var metadata = Assert.Single(recorder.Calls).Descriptor.AuditMetadata!;
        Assert.Equal("GOLDENSLIM", metadata["DeclaredModuleCode"]);
        Assert.Equal(new[] { "RECORDS" }, (string[])metadata["PagesAdded"]!);
        Assert.Equal(new[] { "RECORDS/CREATE", "RECORDS/DELETE", "RECORDS/UPDATE" }, (string[])metadata["ActionsAdded"]!);
    }

    [Fact]
    public async Task An_authenticated_producer_is_recorded_apart_from_the_declared_module_code()
    {
        var (handler, recorder) = BuildRecording();

        await handler.Handle(new RegisterModuleManifestCommand(ProductManifest(), "DITENMDMSERVICE", PushedOverInternalEndpoint: true), CancellationToken.None);
        await handler.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest(), null, PushedOverInternalEndpoint: true), CancellationToken.None);

        var authenticated = recorder.Calls[0].Descriptor.AuditMetadata!;
        Assert.Equal("DITENMDMSERVICE", authenticated["AuthenticatedProducer"]);
        Assert.Equal("PRODUCT-ITEM-SKU-MASTER", authenticated["DeclaredModuleCode"]);
        // A push the endpoint authenticated by a shared key only: no producer is claimed for it.
        Assert.False(recorder.Calls[1].Descriptor.AuditMetadata!.ContainsKey("AuthenticatedProducer"));
        Assert.Equal("GOLDENSLIM", recorder.Calls[1].Descriptor.AuditMetadata!["DeclaredModuleCode"]);
    }

    // ── INTX FIX2 ──

    private static ModuleManifestDocument Manifest(params ModuleManifestPage[] pages) =>
        new("GOLDENSLIM", "Golden Reference Slim", "Golden Slim", "DevEnablement", "DevEnablement", "1.0.0", true, 100, pages);

    private static ModuleManifestPage Page(string code, string route, string? permission, params ModuleManifestAction[] actions) =>
        new(code, code, route, permission, null, true, "List", 10, actions);

    private static ModuleManifestAction Action(string code, string permission) =>
        new(code, code, permission, "Toolbar", 10, false, true, false);

    [Fact]
    public async Task A_re_push_that_only_rewrites_who_may_do_something_is_recorded_with_the_old_and_the_new_key()
    {
        // FIX2 A1 — the most sensitive change a push can make (an action now guarded by another permission) used to
        // leave no trace: no page or action was added or removed, and the catalogue item itself did not change.
        var (handler, recorder) = BuildRecording();
        await handler.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest()), CancellationToken.None);
        var rewritten = Manifest(Page("RECORDS", "/GoldenReferenceSlim", "goldenslim.records.view",
            Action("CREATE", "goldenslim.records.create"), Action("UPDATE", "goldenslim.records.update"), Action("DELETE", "goldenslim.admin")));
        recorder.Calls.Clear();

        await handler.Handle(new RegisterModuleManifestCommand(rewritten), CancellationToken.None);

        var call = Assert.Single(recorder.Calls);
        Assert.True(call.Effective, "a push that only changed permission keys left no record");
        Assert.Equal(new[]
        {
            "RECORDS/DELETE: goldenslim.records.delete→goldenslim.admin",
            "RECORDS: goldenslim.records.read→goldenslim.records.view"
        }, (string[])call.Descriptor.AuditMetadata!["PermissionsChanged"]!);
        Assert.Empty((string[])call.Descriptor.AuditMetadata!["ActionsAdded"]!);
        Assert.Empty((string[])call.Descriptor.AuditMetadata!["ActionsRemoved"]!);
    }

    [Fact]
    public async Task A_page_that_moves_frees_its_route_for_a_later_page_and_the_record_names_the_page_that_took_it()
    {
        // FIX2 A4 — the reconcile moves A to /b and then creates C on /a; the plan used to keep A on /a and skip C.
        var (handler, recorder, pages) = BuildRecordingWithPages();
        await handler.Handle(new RegisterModuleManifestCommand(Manifest(Page("A", "/a", "p.a", Action("X", "p.a.x")))), CancellationToken.None);
        recorder.Calls.Clear();

        var result = await handler.Handle(new RegisterModuleManifestCommand(Manifest(
            Page("A", "/b", "p.a", Action("X", "p.a.x")),
            Page("C", "/a", "p.c", Action("Y", "p.c.y")))), CancellationToken.None);

        Assert.Empty(result.Data!.PagesSkipped);
        Assert.Contains(pages.Items, p => p.PageCode == "C" && p.RoutePath == "/a" && !p.IsDeleted);
        var metadata = Assert.Single(recorder.Calls).Descriptor.AuditMetadata!;
        Assert.Equal(new[] { "C" }, (string[])metadata["PagesAdded"]!);
        Assert.Equal(new[] { "C/Y" }, (string[])metadata["ActionsAdded"]!);
    }

    [Fact]
    public async Task A_page_whose_route_another_page_keeps_is_skipped_by_the_reconcile_and_absent_from_the_record()
    {
        var (handler, recorder, pages) = BuildRecordingWithPages();
        await handler.Handle(new RegisterModuleManifestCommand(Manifest(Page("A", "/a", "p.a"))), CancellationToken.None);
        recorder.Calls.Clear();

        var result = await handler.Handle(new RegisterModuleManifestCommand(Manifest(Page("A", "/a", "p.a"), Page("C", "/a", "p.c", Action("Y", "p.c.y")))), CancellationToken.None);

        Assert.Single(result.Data!.PagesSkipped);
        Assert.DoesNotContain(pages.Items, p => p.PageCode == "C");
        Assert.False(Assert.Single(recorder.Calls).Effective);
    }

    [Fact]
    public async Task A_page_the_manifest_drops_is_recorded_as_removed_with_every_action_it_carried()
    {
        var (handler, recorder) = BuildRecording();
        await handler.Handle(new RegisterModuleManifestCommand(Manifest(
            Page("A", "/a", "p.a", Action("X", "p.a.x"), Action("Z", "p.a.z")), Page("B", "/b", "p.b"))), CancellationToken.None);
        recorder.Calls.Clear();

        await handler.Handle(new RegisterModuleManifestCommand(Manifest(Page("B", "/b", "p.b"))), CancellationToken.None);

        var metadata = Assert.Single(recorder.Calls).Descriptor.AuditMetadata!;
        Assert.Equal(new[] { "A" }, (string[])metadata["PagesRemoved"]!);
        Assert.Equal(new[] { "A/X", "A/Z" }, (string[])metadata["ActionsRemoved"]!);
    }

    [Fact]
    public async Task An_action_listed_twice_is_recorded_once_and_an_identical_re_push_records_nothing()
    {
        // FIX2 — the second copy fails on the unique key at write time; it must not keep the push "changing" forever.
        var (handler, recorder) = BuildRecording();
        var twice = Manifest(Page("A", "/a", "p.a", Action("X", "p.a.x"), Action("X", "p.a.x")));

        await handler.Handle(new RegisterModuleManifestCommand(twice), CancellationToken.None);
        Assert.Equal(new[] { "A/X" }, (string[])recorder.Calls[0].Descriptor.AuditMetadata!["ActionsAdded"]!);
        recorder.Calls.Clear();

        await handler.Handle(new RegisterModuleManifestCommand(twice), CancellationToken.None);
        Assert.False(Assert.Single(recorder.Calls).Effective);
    }

    // ── INTX FIX3 ────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_page_and_an_action_listed_twice_are_planned_and_written_with_the_later_listing()
    {
        // FIX3 A4 — the plan used to take the first listing and the writes the last: the record named a key the
        // catalogue never got.
        var (handler, recorder, pages) = BuildRecordingWithPages();
        await handler.Handle(new RegisterModuleManifestCommand(Manifest(Page("A", "/a", "p.a.read", Action("X", "p.a.x")))), CancellationToken.None);
        recorder.Calls.Clear();

        await handler.Handle(new RegisterModuleManifestCommand(Manifest(
            Page("A", "/a", "p.a.first", Action("X", "p.a.x-first"), Action("X", "p.a.x-second")),
            Page("A", "/a", "p.a.second", Action("X", "p.a.x-second")))), CancellationToken.None);

        Assert.Equal("p.a.second", Assert.Single(pages.Items, p => p.PageCode == "A" && !p.IsDeleted).RequiredPermission);
        Assert.Equal(new[] { "A/X: p.a.x→p.a.x-second", "A: p.a.read→p.a.second" },
            (string[])Assert.Single(recorder.Calls).Descriptor.AuditMetadata!["PermissionsChanged"]!);
    }

    [Fact]
    public async Task A_key_that_differs_only_in_its_spelling_or_an_empty_one_stored_another_way_is_no_change()
    {
        // FIX3 — compared normalized on both sides: no "(none)→(none)", no change for case or spacing.
        var (handler, recorder, pages) = BuildRecordingWithPages();
        await handler.Handle(new RegisterModuleManifestCommand(Manifest(Page("A", "/a", null, Action("X", "p.a.x")))), CancellationToken.None);
        pages.Items.Single(p => p.PageCode == "A").RequiredPermission = ""; // stored "" (older data), pushed null below
        recorder.Calls.Clear();

        await handler.Handle(new RegisterModuleManifestCommand(Manifest(Page("A", "/a", "  ", Action("X", "  P.A.X  ")))), CancellationToken.None);

        var call = Assert.Single(recorder.Calls);
        Assert.False(call.Effective, string.Join("; ", (string[])call.Descriptor.AuditMetadata!["PermissionsChanged"]!));
    }

    [Fact]
    public async Task A_page_that_moves_under_Platform_records_the_scope_its_permissions_move_to()
    {
        // FIX3 A5 — AuthService raises an existing key to PlatformAdmin when a route under /Platform syncs it.
        var (handler, recorder) = BuildRecording();
        await handler.Handle(new RegisterModuleManifestCommand(Manifest(Page("A", "/a", "p.a.read"))), CancellationToken.None);
        recorder.Calls.Clear();

        await handler.Handle(new RegisterModuleManifestCommand(Manifest(Page("A", "/Platform/a", "p.a.read"))), CancellationToken.None);

        var call = Assert.Single(recorder.Calls);
        Assert.True(call.Effective);
        Assert.Equal(new[] { "A: Tenant→PlatformAdmin" }, (string[])call.Descriptor.AuditMetadata!["ScopesChanged"]!);
    }

    private static (RegisterModuleManifestCommandHandler handler, RecordingCoordinator recorder, FakePageRepository pages) BuildRecordingWithPages()
    {
        var domains = new FakeDomainRepository();
        domains.Items.Add(new ModuleDomain { Code = "DevEnablement", DisplayName = "DevEnablement", IsActive = true });
        var recorder = new RecordingCoordinator();
        var pages = new FakePageRepository();
        var handler = new RegisterModuleManifestCommandHandler(Module(new FakeCatalogRepository()), pages, new FakeActionRepository(),
            new FakeSyncService(), new PassthroughTaxonomyResolver(), domains, NullLogger<RegisterModuleManifestCommandHandler>.Instance,
            recorder, State);
        return (handler, recorder, pages);
    }

    private static (RegisterModuleManifestCommandHandler handler, RecordingCoordinator recorder) BuildRecording()
    {
        var domains = new FakeDomainRepository();
        domains.Items.Add(new ModuleDomain { Code = "DevEnablement", DisplayName = "DevEnablement", IsActive = true });
        var recorder = new RecordingCoordinator();
        var handler = new RegisterModuleManifestCommandHandler(Module(new FakeCatalogRepository()), new FakePageRepository(), new FakeActionRepository(),
            new FakeSyncService(), new PassthroughTaxonomyResolver(), domains, NullLogger<RegisterModuleManifestCommandHandler>.Instance,
            recorder, State);
        return (handler, recorder);
    }

    /// <summary>Runs the body like the inline test coordinator, and keeps what the handler told it.</summary>
    private sealed class RecordingCoordinator : Diten.Platform.Application.Features.GlobalApplicability.IGlobalApplicabilityTransactionCoordinator
    {
        public List<(Diten.Platform.Application.Features.GlobalApplicability.GlobalApplicabilityMutationDescriptor Descriptor, bool Effective)> Calls { get; } = [];

        public async Task<T> ExecuteAsync<T>(Diten.Platform.Application.Features.GlobalApplicability.GlobalApplicabilityMutationDescriptor descriptor,
            Func<IPlatformTransactionSession, CancellationToken, Task<Diten.Platform.Application.Features.GlobalApplicability.GlobalApplicabilityMutation<T>>> body,
            CancellationToken cancellationToken = default)
        {
            var result = await Coordinator.ExecuteAsync(descriptor, async (session, ct) =>
            {
                var mutation = await body(session, ct);
                Calls.Add((descriptor, mutation.EffectiveStateChanged));
                return mutation;
            }, cancellationToken);
            return result;
        }

        public Task<T> ExecuteBatchAsync<T>(
            Func<IPlatformTransactionSession, CancellationToken, Task<Diten.Platform.Application.Features.GlobalApplicability.GlobalApplicabilityBatchMutation<T>>> body,
            CancellationToken cancellationToken = default) => Coordinator.ExecuteBatchAsync(body, cancellationToken);
    }

    // ── manifest ──
    private static ModuleManifestDocument GoldenSlimManifest(string recordsRoute = "/GoldenReferenceSlim") =>
        new(
            "GOLDENSLIM", "Golden Reference Slim", "Golden Slim", "DevEnablement", "DevEnablement", "1.0.0", true, 100,
            [
                new ModuleManifestPage("RECORDS", "Records", recordsRoute, "goldenslim.records.read", null, true, "List", 10,
                [
                    new ModuleManifestAction("CREATE", "Create", "goldenslim.records.create", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("UPDATE", "Edit", "goldenslim.records.update", "RowAction", 20, false, false, true),
                    new ModuleManifestAction("DELETE", "Delete", "goldenslim.records.delete", "RowAction", 30, true, false, true)
                ])
            ]);

    private static ModuleManifestDocument ProductManifest() =>
        new(
            "product-item-sku-master", "ProductItemSkuMaster", "Product", "MasterDataManagement", "DitenMdmService",
            "1.0.0", true, 100,
            [
                new ModuleManifestPage(
                    "GLOBAL_PRODUCTS", "Global Products", "/GlobalProducts", "mdm.global-products.read", null, true, "List", 10,
                    [new ModuleManifestAction("CREATE", "Create", "mdm.global-products.create", "Toolbar", 10, false, true, false)])
            ]);

    private static ModuleManifestDocument ProductManifestWithPermissionOwners() =>
        new(
            "product-item-sku-master", "ProductItemSkuMaster", "Product", "MasterDataManagement", "DitenMdmService",
            "1.0.0", true, 100,
            [
                new ModuleManifestPage(
                    "BRANDS", "Brands", "/Brands", "mdm.brands.read", null, true, "List", 10,
                    [
                        new ModuleManifestAction(
                            "OPEN", "Open Brand", "mdm.brands.read", "RowAction", 10, false, false, true)
                    ],
                    PermissionOwnerModuleCode: "brand-product-master"),
                new ModuleManifestPage(
                    "GLOBAL_PRODUCTS", "Global Products", "/GlobalProducts", "mdm.global-products.read", null, true, "List", 20,
                    [
                        new ModuleManifestAction(
                            "UPDATE", "Update GSKU", "mdm.gskus.update", "Toolbar", 10, false, true, false),
                        new ModuleManifestAction(
                            "BRAND_LOOKUP", "Open Brand Lookup", "mdm.brands.read", "Toolbar", 20, false, true, false,
                            PermissionOwnerModuleCode: "brand-product-master")
                    ])
            ]);

    private static ModuleManifestDocument BrandOwnerManifest() =>
        new(
            "brand-product-master", "BrandProductMaster", "Brands", "MasterDataManagement", "DitenMdmService",
            "1.0.0", true, 90,
            [
                new ModuleManifestPage(
                    "BRANDS", "Brands", "/Brands", "mdm.brands.read", null, true, "List", 10, [])
            ]);

    private static ModuleManifestDocument ProductBrandConsumerManifest() =>
        new(
            "product-item-sku-master", "ProductItemSkuMaster", "Product", "MasterDataManagement", "DitenMdmService",
            "1.0.0", true, 100,
            [
                new ModuleManifestPage(
                    "BRANDS", "Brands", "/Brands", "mdm.brands.read", null, true, "List", 10, [],
                    PermissionOwnerModuleCode: "brand-product-master")
            ]);

    // ── harness ──
    private static (RegisterModuleManifestCommandHandler handler, FakeCatalogRepository catalog, FakePageRepository pages, FakeActionRepository actions, FakeSyncService sync) Build()
    {
        var (handler, catalog, pages, actions, sync, _) = BuildFull();
        return (handler, catalog, pages, actions, sync);
    }

    private static (RegisterModuleManifestCommandHandler handler, FakeCatalogRepository catalog, FakePageRepository pages, FakeActionRepository actions, FakeSyncService sync, FakeDomainRepository domains) BuildFull()
    {
        var catalog = new FakeCatalogRepository();
        var pages = new FakePageRepository();
        var actions = new FakeActionRepository();
        var sync = new FakeSyncService();
        var domains = new FakeDomainRepository();
        // The GoldenSlim manifest's "DevEnablement" domain is already a known (seeded) lookup row, so the reconcile
        // reuses it (matching the real seeded DB) rather than auto-registering — keeps the existing assertions valid.
        domains.Items.Add(new ModuleDomain { Code = "DevEnablement", DisplayName = "DevEnablement", IsActive = true });
        var handler = new RegisterModuleManifestCommandHandler(Module(catalog), pages, actions, sync,
            new PassthroughTaxonomyResolver(), domains, NullLogger<RegisterModuleManifestCommandHandler>.Instance,
            Coordinator, State);
        return (handler, catalog, pages, actions, sync, domains);
    }

    [Fact]
    public async Task Orphan_page_holding_a_manifest_route_is_pruned_then_the_route_is_reclaimed()
    {
        var (handler, _, pages, _, _) = Build();
        // An orphan page (not in the manifest) currently holds the route the manifest's RECORDS page wants.
        pages.Items.Add(new ModulePageDescriptor
        {
            TenantId = Guid.Empty,
            ModuleCode = "GOLDENSLIM",
            PageCode = "OPERATOR_RECORDS",
            DisplayName = "Operator Records",
            RoutePath = "/GoldenReferenceSlim"
        });

        var result = await handler.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest("/GoldenReferenceSlim")), CancellationToken.None);

        Assert.True(result.IsSuccessful);
        // MC-6 — prune-first frees the route: the orphan is soft-deleted and RECORDS is created (no skip).
        Assert.Equal(1, result.Data!.PagesUpserted);
        Assert.Equal(1, result.Data!.PagesPruned);
        Assert.Empty(result.Data.PagesSkipped);
        Assert.Contains(pages.Items, p => p.PageCode == "OPERATOR_RECORDS" && p.IsDeleted);
        Assert.Contains(pages.Items, p => p.PageCode == "RECORDS" && !p.IsDeleted);
        Assert.Single(pages.Items, p => !p.IsDeleted);
    }

    [Fact]
    public async Task Soft_deleted_page_does_not_block_reclaiming_its_route()
    {
        var (handler, _, pages, _, _) = Build();
        // FIX C: a soft-deleted page that previously held the route must NOT be treated as a live holder.
        pages.Items.Add(new ModulePageDescriptor
        {
            TenantId = Guid.Empty,
            ModuleCode = "GOLDENSLIM",
            PageCode = "OLD_RECORDS",
            DisplayName = "Old Records",
            RoutePath = "/GoldenReferenceSlim",
            IsDeleted = true
        });

        var result = await handler.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest("/GoldenReferenceSlim")), CancellationToken.None);

        Assert.True(result.IsSuccessful);
        Assert.Equal(1, result.Data!.PagesUpserted);   // RECORDS reclaimed the freed route
        Assert.Empty(result.Data.PagesSkipped);         // soft-deleted holder did not cause a skip
        Assert.Contains(pages.Items, p => p.PageCode == "RECORDS" && !p.IsDeleted);
    }

    // ── FU-RSV-01 (WP-0173-RSV1) — API-only permissions ──

    [Fact]
    public async Task Api_permissions_are_synced_with_their_declared_scope_and_module_code()
    {
        var (handler, _, pages, actions, sync) = Build();
        var manifest = GoldenSlimManifest() with
        {
            ApiPermissions =
            [
                new ModuleManifestPermission(" GoldenSlim.Records.Reserve ", "Reserve records", "Tenant"),
                new ModuleManifestPermission("goldenslim.ops.purge", "Purge", "PlatformAdmin")
            ]
        };

        var result = await handler.Handle(new RegisterModuleManifestCommand(manifest), CancellationToken.None);

        Assert.True(result.IsSuccessful);
        Assert.Equal(6, result.Data!.PermissionsSynced); // 4 page/action keys + 2 API-only keys
        Assert.Contains(("goldenslim.records.reserve", (string?)"GOLDENSLIM", (string?)"Tenant"), sync.Synced); // normalized
        Assert.Contains(("goldenslim.ops.purge", (string?)"GOLDENSLIM", (string?)"PlatformAdmin"), sync.Synced);
        // No catalog page / action is created for an API-only key.
        Assert.Equal(1, result.Data.PagesUpserted);
        Assert.Equal(3, result.Data.ActionsUpserted);
        Assert.Single(pages.Items);
        Assert.Equal(3, actions.Items.Count);
        Assert.DoesNotContain(pages.Items, p => p.RequiredPermission is "goldenslim.records.reserve" or "goldenslim.ops.purge");
        Assert.DoesNotContain(actions.Items, a => a.PermissionKey is "goldenslim.records.reserve" or "goldenslim.ops.purge");
    }

    [Theory]
    [InlineData("platformadmin")]
    [InlineData("tenant")]
    [InlineData(" Tenant")]
    [InlineData("Global")]
    [InlineData("")]
    public async Task An_api_permission_with_an_unknown_scope_is_skipped_never_synced_as_PlatformAdmin(string scope)
    {
        var (handler, _, _, _, sync) = Build();
        var manifest = GoldenSlimManifest() with
        {
            ApiPermissions = [new ModuleManifestPermission("goldenslim.records.reserve", "Reserve records", scope)]
        };

        var result = await handler.Handle(new RegisterModuleManifestCommand(manifest), CancellationToken.None);

        Assert.True(result.IsSuccessful);
        Assert.Equal(4, result.Data!.PermissionsSynced);
        Assert.DoesNotContain(sync.Synced, s => s.Key == "goldenslim.records.reserve");
        Assert.DoesNotContain(sync.Synced, s => s.Scope == "PlatformAdmin");
    }

    [Fact]
    public async Task Without_api_permissions_the_reconcile_is_unchanged()
    {
        var (handlerNull, _, _, _, syncNull) = Build();
        var (handlerEmpty, _, _, _, syncEmpty) = Build();
        Assert.Null(GoldenSlimManifest().ApiPermissions);

        var withNull = await handlerNull.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest()), CancellationToken.None);
        var withEmpty = await handlerEmpty.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest() with { ApiPermissions = [] }), CancellationToken.None);

        Assert.Equal(4, withNull.Data!.PermissionsSynced);
        Assert.Equal(withNull.Data.PermissionsSynced, withEmpty.Data!.PermissionsSynced);
        Assert.Equal(syncNull.Synced, syncEmpty.Synced);
    }

    [Fact]
    public async Task Re_register_resends_an_api_permission_with_the_same_scope_and_removing_it_prunes_nothing()
    {
        var (handler, _, pages, actions, sync) = Build();
        var withApi = GoldenSlimManifest() with
        {
            ApiPermissions = [new ModuleManifestPermission("goldenslim.records.reserve", "Reserve records", "Tenant")]
        };

        await handler.Handle(new RegisterModuleManifestCommand(withApi), CancellationToken.None);
        await handler.Handle(new RegisterModuleManifestCommand(withApi), CancellationToken.None);
        var without = await handler.Handle(new RegisterModuleManifestCommand(GoldenSlimManifest()), CancellationToken.None);

        // Idempotent re-send (AuthService upserts by key): same key, same module, same scope both times.
        Assert.Equal(2, sync.Synced.Count(s => s.Key == "goldenslim.records.reserve"));
        Assert.All(sync.Synced.Where(s => s.Key == "goldenslim.records.reserve"), s => Assert.Equal(("GOLDENSLIM", "Tenant"), (s.ModuleCode, s.Scope)));
        // Dropping it from the manifest prunes no page/action (the handler never calls RemovePermissionAsync — additive).
        Assert.Equal(0, without.Data!.PagesPruned);
        Assert.Equal(0, without.Data.ActionsPruned);
        Assert.Single(pages.Items, p => !p.IsDeleted);
        Assert.Equal(3, actions.Items.Count(a => !a.IsDeleted));
    }

    // NOTE: the E11000 duplicate-key backstop in the handler is defense-in-depth for races / cross-push collisions.
    // MongoDB.Driver 3.x makes MongoWriteException/WriteError impractical to construct in a unit test, so it is not
    // exercised here directly; the realistic same-push route collision is covered by the test above (skip, no 500).

    private sealed class FakeCatalogRepository : IModuleCatalogRepository
    {
        public List<ModuleCatalogItem> Items { get; } = [];

        public Task<ModuleCatalogItem> CreateAsync(ModuleCatalogItem item, CancellationToken ct = default)
        {
            Items.Add(item);
            return Task.FromResult(item);
        }

        public Task<ModuleCatalogItem?> GetByCodeAsync(string moduleCode, CancellationToken ct = default) =>
            Task.FromResult(Items.FirstOrDefault(x => x.ModuleCode == moduleCode && !x.IsDeleted));

        public Task<ModuleCatalogItem?> GetByCodeIncludingDeletedAsync(string moduleCode, CancellationToken ct = default) =>
            Task.FromResult(Items.FirstOrDefault(x => x.ModuleCode == moduleCode));

        public Task RestoreAsync(ModuleCatalogItem item, CancellationToken ct = default)
        {
            item.IsDeleted = false;
            return Task.CompletedTask;
        }

        public Task UpdateAsync(ModuleCatalogItem item, CancellationToken ct = default) => Task.CompletedTask;

        public Task<ModuleCatalogItem?> GetByIdAsync(Guid id, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<bool> ExistsByCodeAsync(string moduleCode, Guid? excludeId = null, CancellationToken ct = default) => throw new NotSupportedException();
        public Task DeleteAsync(Guid id, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<(IReadOnlyList<ModuleCatalogItem> Items, long TotalCount)> QueryAsync(ModuleCatalogQuery query, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<ModuleCatalogItem>> GetAssignableAsync(CancellationToken ct = default) => throw new NotSupportedException();
        public Task<IReadOnlyDictionary<ModuleCatalogStatus, long>> GetStatsAsync(CancellationToken ct = default) => throw new NotSupportedException();
    }

    private sealed class FakePageRepository : IModulePageDescriptorRepository
    {
        public List<ModulePageDescriptor> Items { get; } = [];

        public Task<ModulePageDescriptor> CreateAsync(ModulePageDescriptor descriptor, CancellationToken ct = default)
        {
            Items.Add(descriptor);
            return Task.FromResult(descriptor);
        }

        public Task<IReadOnlyList<ModulePageDescriptor>> GetByModuleAsync(string moduleCode, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<ModulePageDescriptor>>(Items.Where(p => p.ModuleCode == moduleCode && !p.IsDeleted).ToList());

        public Task UpdateAsync(ModulePageDescriptor descriptor, CancellationToken ct = default) => Task.CompletedTask;

        public Task DeleteAsync(Guid id, CancellationToken ct = default) // MC-6 — soft-delete
        {
            var p = Items.FirstOrDefault(x => x.Id == id);
            if (p is not null) p.IsDeleted = true;
            return Task.CompletedTask;
        }

        public Task<ModulePageDescriptor?> GetByIdAsync(Guid id, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<bool> ModuleExistsAsync(string moduleCode, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<bool> ExistsByPageCodeAsync(string moduleCode, string pageCode, Guid? excludeId = null, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<bool> ExistsByRoutePathAsync(string moduleCode, string routePath, Guid? excludeId = null, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<(IReadOnlyList<ModulePageDescriptor> Items, long TotalCount)> SearchAsync(ModulePageDescriptorQuery query, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<long> CountByRequiredPermissionAsync(string permissionKey, CancellationToken ct = default) => Task.FromResult(0L);
    }

    private sealed class FakeActionRepository : IModulePageActionDescriptorRepository
    {
        public List<ModulePageActionDescriptor> Items { get; } = [];

        public Task<ModulePageActionDescriptor> CreateAsync(ModulePageActionDescriptor descriptor, CancellationToken ct = default)
        {
            Items.Add(descriptor);
            return Task.FromResult(descriptor);
        }

        public Task<IReadOnlyList<ModulePageActionDescriptor>> GetByPageAsync(Guid pageDescriptorId, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<ModulePageActionDescriptor>>(Items.Where(a => a.PageDescriptorId == pageDescriptorId && !a.IsDeleted).ToList());

        public Task UpdateAsync(ModulePageActionDescriptor descriptor, CancellationToken ct = default) => Task.CompletedTask;

        public Task DeleteAsync(Guid id, CancellationToken ct = default) // MC-6 — soft-delete
        {
            var a = Items.FirstOrDefault(x => x.Id == id);
            if (a is not null) a.IsDeleted = true;
            return Task.CompletedTask;
        }

        public Task<ModulePageActionDescriptor?> GetByIdAsync(Guid id, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<bool> ExistsByActionCodeAsync(Guid pageDescriptorId, string actionCode, Guid? excludeId = null, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<long> CountByPermissionKeyAsync(string permissionKey, CancellationToken ct = default) => Task.FromResult(0L);
    }

    // Identity resolver — preserves manifest Domain/Service so the seed-once assertions hold (resolution is
    // exercised separately in ModuleTaxonomyCanonicalizerTests).
    private sealed class PassthroughTaxonomyResolver : Diten.Platform.Application.Features.ModuleCatalog.Services.IModuleTaxonomyResolver
    {
        public Task<string> ResolveDomainCodeAsync(string? rawDomain, CancellationToken ct = default)
            => Task.FromResult(rawDomain?.Trim() ?? string.Empty);

        public Task<string> ResolveServiceCodeAsync(string? rawService, CancellationToken ct = default)
            => Task.FromResult(rawService?.Trim() ?? string.Empty);
    }

    private sealed class FakeSyncService : ICatalogPermissionSyncService
    {
        public List<string> SyncedKeys { get; } = [];
        // İŞ3-FAZ1b — capture the ModuleCode + Scope carried per key so tests can assert the sync contract.
        public List<(string Key, string? ModuleCode, string? Scope)> Synced { get; } = [];

        public Task<CatalogPermissionSyncStatus> SyncPermissionAsync(
            string? permissionKey, string? displayName, string? moduleCode, string? scope, CancellationToken ct)
        {
            if (!string.IsNullOrWhiteSpace(permissionKey))
            {
                SyncedKeys.Add(permissionKey);
                Synced.Add((permissionKey, moduleCode, scope));
            }

            return Task.FromResult(CatalogPermissionSyncStatus.Synced);
        }

        public Task<CatalogPermissionSyncStatus> RemovePermissionAsync(string? permissionKey, CancellationToken ct) => Task.FromResult(CatalogPermissionSyncStatus.SkippedEmpty);
    }

    private sealed class FakeDomainRepository : IModuleDomainRepository
    {
        public List<ModuleDomain> Items { get; } = [];

        public Task<ModuleDomain> CreateAsync(ModuleDomain item, CancellationToken ct = default)
        {
            Items.Add(item);
            return Task.FromResult(item);
        }

        // The reconcile reads ALL live domains (IsActive=null) and normalized-matches; honour the IsActive filter.
        public Task<(IReadOnlyList<ModuleDomain> Items, long TotalCount)> QueryAsync(ModuleDomainQuery query, CancellationToken ct = default)
        {
            var items = Items.Where(d => !query.IsActive.HasValue || d.IsActive == query.IsActive.Value).ToList();
            return Task.FromResult<(IReadOnlyList<ModuleDomain>, long)>((items, items.Count));
        }

        public Task<ModuleDomain?> GetByCodeAsync(string code, CancellationToken ct = default) =>
            Task.FromResult(Items.FirstOrDefault(d => d.Code == code));

        public Task<ModuleDomain?> GetByIdAsync(Guid id, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null, CancellationToken ct = default) => throw new NotSupportedException();
        public Task UpdateAsync(ModuleDomain item, CancellationToken ct = default) => throw new NotSupportedException();
        public Task DeleteAsync(Guid id, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<ModuleDomain>> GetActiveAsync(CancellationToken ct = default) => throw new NotSupportedException();
    }
}
