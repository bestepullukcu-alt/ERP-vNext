using System.Reflection;
using System.Text.RegularExpressions;
using Diten.InventoryService.Domain.Entities;
using Diten.InventoryService.Persistence;
using Xunit;

namespace Diten.InventoryService.Tests.Architecture;

/// <summary>
/// AC14 / pack §2 — MOD-0173 is the single stock system of record: no second stock collection or shadow balance,
/// no Model B (<c>Product</c> / <c>mdm_products</c>), no MDM database, no reference to another service's code.
/// </summary>
public sealed class SingleSystemOfRecordArchitectureTests
{
    private static readonly Regex CollectionName = new(@"""(inventory_[a-z_]+|[a-z]+_[a-z_]+)""", RegexOptions.Compiled);

    [Fact]
    public void The_service_owns_exactly_the_declared_collections()
    {
        // S2 adds inventory_reservations (holds) and inventory_sku_positions (projection, ASSUMPTION-0173-13).
        // MOD-0173-FU02 adds inventory_locations (place master, no quantity) and inventory_location_history (K-11).
        // MOD-0173-FU03 adds inventory_reservation_positions (the warehouse / lot levels of the same projection, §4.2).
        Assert.Equal(
            ["inventory_audit", "inventory_balances", "inventory_location_history", "inventory_locations", "inventory_outbox",
             "inventory_reservation_positions", "inventory_reservations", "inventory_sequences", "inventory_sku_positions", "inventory_transactions"],
            InventoryCollections.All.OrderBy(x => x, StringComparer.Ordinal).ToList());

        // MOD-0174 (WP-0174-P1) — the lot / serial SoR in the same database, prefix trace_ (pack ASSUMPTION-0174-02).
        // None carries a quantity (asserted below by Only_the_ledger_and_its_projection_carry_quantities).
        Assert.Equal(
            ["trace_genealogy_links", "trace_lot_history", "trace_lot_migrations", "trace_lots", "trace_movement_lot_links", "trace_serials"],
            Diten.InventoryService.Persistence.Traceability.TraceCollections.All.OrderBy(x => x).ToList());

        // WP-0174-P2 (MOD-0174 pack §8 K-A): the per-lot stock projection, written only by the ledger posting code in the
        // posting transaction — a ledger projection like inventory_sku_positions, never a second stock truth.
        Assert.Equal(["inventory_lot_positions"], Diten.InventoryService.Persistence.Traceability.TraceCollections.LedgerProjections);

        // MOD-0175 (WP-0175-Q1) — quarantine records in the same database, prefix quarantine_ (pack §3). None is stock: a hold /
        // blocked-stock Quantity is the quantity the record is about (Only_the_ledger_and_its_projection_carry_quantities).
        Assert.Equal(
            ["quarantine_block_reasons", "quarantine_blocked_stock", "quarantine_decision_events", "quarantine_decisions", "quarantine_event_inbox",
             "quarantine_history", "quarantine_holds", "quarantine_lot_release_claims", "quarantine_sequences", "quarantine_settings"],
            Diten.InventoryService.Persistence.Quarantine.QuarantineCollections.All.OrderBy(x => x).ToList());

        // MOD-0176 (WP-0176-F1) — expiry policy / exception records in the same database, prefix expiry_ (pack §3). None is stock: an
        // exception Quantity is the quantity the case is about. WP-0176-F5: the evidence export log + the stored file bytes (FEFO-BUNDLE 1.2.0).
        Assert.Equal(
            ["expiry_counters", "expiry_date_overrides", "expiry_evidence_exports", "expiry_evidence_files", "expiry_exception_events", "expiry_exceptions", "expiry_fefo_issue_snapshots", "expiry_policies",
             "expiry_policy_history"],
            Diten.InventoryService.Persistence.Expiry.ExpiryCollections.All.OrderBy(x => x).ToList());

        // MOD-0177 (WP-0177-R1) — recall records in the same database, prefix recall_ (pack §3). None is stock: a scope item / declaration
        // Quantity is the quantity the record is about.
        Assert.Equal(
            ["recall_case_events", "recall_cases", "recall_consumption_declarations", "recall_counters", "recall_lot_blocks", "recall_notifications",
             "recall_scope_items", "recall_segregations", "recall_settings", "recall_settings_history"],
            Diten.InventoryService.Persistence.Recall.RecallCollections.All.OrderBy(x => x).ToList());
        // MOD-0177 (WP-0177-R2) — the insert-only trace snapshots (pack §8.3), declared beside the R1 set
        Assert.Equal(["recall_trace_snapshots"], Diten.InventoryService.Persistence.Recall.RecallCollections.SinceR2.OrderBy(x => x).ToList());
        // MOD-0177 (WP-0177-R3) — the quarantine requests (KR-B) and the return links (KR-H, insert-only); neither is stock
        Assert.Equal(["recall_quarantine_requests", "recall_return_links"], Diten.InventoryService.Persistence.Recall.RecallCollections.SinceR3.OrderBy(x => x).ToList());
        // MOD-0177 (WP-0177-R4) — the prepared settings changes (the MOD-0022 subject recall.settings-change); not stock
        Assert.Equal(["recall_settings_changes"], Diten.InventoryService.Persistence.Recall.RecallCollections.SinceR4.OrderBy(x => x).ToList());
        // MOD-0177 (WP-0177-R5) — the drill plans, runs and their events (KR-G, read-only rehearsal); not stock
        Assert.Equal(["recall_drill_events", "recall_drill_plans", "recall_drill_runs"], Diten.InventoryService.Persistence.Recall.RecallCollections.SinceR5.OrderBy(x => x).ToList());
        // MOD-0177 (WP-0177-R7b) — the evidence export log and the stored file bytes (pack §4.13, insert-only); not stock
        Assert.Equal(["recall_evidence_exports", "recall_evidence_files"], Diten.InventoryService.Persistence.Recall.RecallCollections.SinceR7b.OrderBy(x => x).ToList());
        // MOD-0178 (DL-1, XMC-001 decision Beste 2026-10-29) — location roles, their insert-only history and the temporary RCS counter, prefix
        // wms_ (pack §3). None is stock (no OnHand / Available / Reserved — Only_the_ledger_and_its_projection_carry_quantities).
        Assert.Equal(["wms_location_role_events", "wms_location_roles", "wms_number_counters"],
            Diten.InventoryService.Persistence.Warehouse.WarehouseCollections.All.OrderBy(x => x, StringComparer.Ordinal).ToList());
        // MOD-0178 (DL-2, XMC-001 decision Beste 2026-10-30) — the putaway tasks and their insert-only timeline; quantities there are plan /
        // confirmed task quantities, never a stock total (the ledger stays the one balance).
        Assert.Equal(["wms_task_events", "wms_tasks"],
            Diten.InventoryService.Persistence.Warehouse.WarehouseCollections.SinceDl2.OrderBy(x => x, StringComparer.Ordinal).ToList());
        // MOD-0178 (DL-4, XMC-001 decision Beste 2026-11-05) — the S2 outbound shipments and their insert-only timeline (pack §4.5);
        // quantities there are requested / allocated / planned shipment quantities, never a stock total (the ledger stays the one balance,
        // the hold is the FU03 reservation).
        Assert.Equal(["wms_outbound_events", "wms_outbound_shipments"],
            Diten.InventoryService.Persistence.Warehouse.WarehouseCollections.SinceDl4.OrderBy(x => x, StringComparer.Ordinal).ToList());
        // MOD-0178 (DL-5, XMC-001 decision Beste 2026-11-05) — the packages (pack §4.5; a package's content is the picked quantity laid into it, never a stock
        // total) and the outbound outbox (OutboundShipmentReady, Pending; pack §8.9).
        Assert.Equal(["wms_handling_units", "wms_outbox"],
            Diten.InventoryService.Persistence.Warehouse.WarehouseCollections.SinceDl5.OrderBy(x => x, StringComparer.Ordinal).ToList());
        // MOD-0181 (DL-1, XMC-001 decision Beste 2026-11-06) — the counts, their lines, the insert-only timeline and the open-bin claims, prefix
        // wms_count_ (pack §3, own CycleCountCollections — Q-22). None is stock: a line's expected quantity is count evidence written once.
        // DL-3 (pack §3 / §4.4, XMC-001 decision Beste 2026-11-10 "mevcut 0181 satırına ekle"): + wms_count_settings, the company's count settings.
        Assert.Equal(["wms_count_bin_claims", "wms_count_counts", "wms_count_events", "wms_count_lines", "wms_count_settings"],
            Diten.InventoryService.Persistence.CycleCounting.CycleCountCollections.All.OrderBy(x => x, StringComparer.Ordinal).ToList());
        // DL-5 (pack §24 DL-5 seam "kanıt koleksiyonları", XMC-001 decision Beste 2026-11-12): the insert-only Evidence Pack log and its stored bytes —
        // a list of their own (the MOD-0177 SinceR7b pattern); not stock.
        Assert.Equal(["wms_count_evidence_exports", "wms_count_evidence_files"],
            Diten.InventoryService.Persistence.CycleCounting.CycleCountCollections.Evidence.OrderBy(x => x, StringComparer.Ordinal).ToList());
        // MOD-0180 (DL-1, XMC-001 X-9 decision Beste 2026-11-13) — the waves, their order memberships, the insert-only timeline and the warehouse
        // wave settings, prefix wms_wave_ (pack §3, own WaveCollections). None is stock: a membership's counts are copied plan sizes, not balances.
        // DL-3 (X-9, the same owner decision): + the exception queue wms_wave_exceptions — ids and display numbers, no quantity.
        Assert.Equal(["wms_wave_events", "wms_wave_exceptions", "wms_wave_orders", "wms_wave_settings", "wms_wave_waves"],
            Diten.InventoryService.Persistence.WavePlanning.WaveCollections.All.OrderBy(x => x, StringComparer.Ordinal).ToList());
        // MOD-0182 (DL-1, XMC-001 X-5 decision Beste 2026-11-13) — the device registrations, the insert-only scan events and overrides, the
        // supervisor PINs (hash only), the company setting, the command idempotency records and the failed-override trail, prefix wms_barcode_
        // (pack §3, own BarcodeCollections). None is stock: no document carries a quantity.
        // DL-4 (X-5, the same owner decision — confirmed for DL-4 in ct-owner-decisions-2026-11-27-02 #2): + the label files (PDF bytes), the
        // insert-only print jobs and the label templates — no quantity either.
        // DL-3 (X-5, owner decision CCC-39, ct-owner-decisions-2026-12-07-01): + the insert-only session bindings (one session, one MOD-0178 /
        // MOD-0181 confirmation; ids and scan ids only) — no quantity either.
        Assert.Equal(["wms_barcode_command_requests", "wms_barcode_devices", "wms_barcode_label_files", "wms_barcode_label_prints",
                "wms_barcode_label_templates", "wms_barcode_override_attempts", "wms_barcode_scan_events", "wms_barcode_scan_overrides",
                "wms_barcode_session_bindings", "wms_barcode_settings", "wms_barcode_supervisor_pins"],
            Diten.InventoryService.Persistence.Barcode.BarcodeCollections.All.OrderBy(x => x, StringComparer.Ordinal).ToList());
        // MOD-0179 (DL-1, XMC-001 X-5 decision Beste 2026-11-14) — the 3PL partner links, channels (secret references only, no secret value),
        // mappings and the command idempotency records, prefix wms_tpl_ (pack §3, own ThirdPartyLogisticsCollections). None is stock: no
        // document carries a quantity or a balance.
        Assert.Equal(["wms_tpl_channels", "wms_tpl_command_requests", "wms_tpl_mappings", "wms_tpl_partners"],
            Diten.InventoryService.Persistence.ThirdPartyLogistics.ThirdPartyLogisticsCollections.All.OrderBy(x => x, StringComparer.Ordinal).ToList());
    }

    [Fact]
    public void No_production_source_names_a_collection_outside_the_declared_set()
    {
        var persistence = SourceScan.Production("Diten.InventoryService.Persistence");
        var declared = InventoryCollections.All.Concat(Diten.InventoryService.Persistence.Traceability.TraceCollections.All)
            .Concat(Diten.InventoryService.Persistence.Traceability.TraceCollections.LedgerProjections)
            .Concat(Diten.InventoryService.Persistence.Recall.RecallCollections.All) // MOD-0177 (WP-0177-R1)
            .Concat(Diten.InventoryService.Persistence.Recall.RecallCollections.SinceR2) // MOD-0177 (WP-0177-R2)
            .Concat(Diten.InventoryService.Persistence.Recall.RecallCollections.SinceR3) // MOD-0177 (WP-0177-R3)
            .Concat(Diten.InventoryService.Persistence.Recall.RecallCollections.SinceR4) // MOD-0177 (WP-0177-R4)
            .Concat(Diten.InventoryService.Persistence.Recall.RecallCollections.SinceR5) // MOD-0177 (WP-0177-R5)
            .Concat(Diten.InventoryService.Persistence.Recall.RecallCollections.SinceR7b) // MOD-0177 (WP-0177-R7b)
            .Concat(Diten.InventoryService.Persistence.Quarantine.QuarantineCollections.All)
            .Concat(Diten.InventoryService.Persistence.Expiry.ExpiryCollections.All)
            .Concat(Diten.InventoryService.Persistence.Warehouse.WarehouseCollections.All) // MOD-0178 (DL-1)
            .Concat(Diten.InventoryService.Persistence.Warehouse.WarehouseCollections.SinceDl2) // MOD-0178 (DL-2)
            .Concat(Diten.InventoryService.Persistence.Warehouse.WarehouseCollections.SinceDl4) // MOD-0178 (DL-4)
            .Concat(Diten.InventoryService.Persistence.Warehouse.WarehouseCollections.SinceDl5) // MOD-0178 (DL-5)
            .Concat(Diten.InventoryService.Persistence.CycleCounting.CycleCountCollections.All) // MOD-0181 (DL-1)
            .Concat(Diten.InventoryService.Persistence.CycleCounting.CycleCountCollections.Evidence) // MOD-0181 (DL-5, XMC-001)
            .Concat(Diten.InventoryService.Persistence.WavePlanning.WaveCollections.All) // MOD-0180 (DL-1, XMC-001 X-9)
            .Concat(Diten.InventoryService.Persistence.Barcode.BarcodeCollections.All) // MOD-0182 (DL-1, XMC-001 X-5)
            .Concat(Diten.InventoryService.Persistence.ThirdPartyLogistics.ThirdPartyLogisticsCollections.All).ToList(); // MOD-0179 (DL-1, XMC-001 X-5)
        var named = persistence
            .SelectMany(f => CollectionName.Matches(f.Body).Select(m => m.Groups[1].Value))
            .Where(n => n.StartsWith("inventory_", StringComparison.Ordinal) || n.StartsWith("trace_", StringComparison.Ordinal)
                        || n.StartsWith("recall_", StringComparison.Ordinal) // MOD-0177 (WP-0177-R1)
                        || n.StartsWith("wms_", StringComparison.Ordinal) // MOD-0178 (DL-1)
                        || n.StartsWith("quarantine_", StringComparison.Ordinal) || n.StartsWith("expiry_", StringComparison.Ordinal) || n.Contains("stock"))
            .Distinct()
            .ToList();

        Assert.All(named, n => Assert.Contains(n, declared));

        var getCollectionCalls = persistence
            .SelectMany(f => Regex.Matches(f.Body, @"GetCollection<[^>]+>\(([^)]*)\)").Select(m => m.Groups[1].Value.Trim()))
            .Distinct()
            .ToList();
        Assert.All(getCollectionCalls, arg => Assert.True(
            arg.StartsWith("InventoryCollections.", StringComparison.Ordinal) || arg.StartsWith("TraceCollections.", StringComparison.Ordinal)
            || arg.StartsWith("RecallCollections.", StringComparison.Ordinal) // MOD-0177 (WP-0177-R1)
            || arg.StartsWith("WarehouseCollections.", StringComparison.Ordinal) // MOD-0178 (DL-1)
            || arg.StartsWith("CycleCountCollections.", StringComparison.Ordinal) // MOD-0181 (DL-1, F-2)
            || arg.StartsWith("WaveCollections.", StringComparison.Ordinal) // MOD-0180 (DL-1, XMC-001 X-9)
            || arg.StartsWith("BarcodeCollections.", StringComparison.Ordinal) // MOD-0182 (DL-1, XMC-001 X-5)
            || arg.StartsWith("ThirdPartyLogisticsCollections.", StringComparison.Ordinal) // MOD-0179 (DL-1, XMC-001 X-5)
            || arg.StartsWith("QuarantineCollections.", StringComparison.Ordinal) || arg.StartsWith("ExpiryCollections.", StringComparison.Ordinal),
            $"GetCollection({arg}) does not name a declared collection constant."));
    }

    [Fact]
    public void Only_the_ledger_and_its_projection_carry_quantities()
    {
        var quantityCarriers = typeof(EntityBase).Assembly.GetTypes()
            .Where(t => typeof(EntityBase).IsAssignableFrom(t) && !t.IsAbstract)
            .Where(t => t.GetProperties().Any(p => p.Name is "OnHand" or "Available" or "Reserved"))
            .Select(t => t.Name)
            .ToList();

        // S2: the per-SKU position carries Reserved / AvailableOnHand — it is a projection of the ledger + reservations
        // (pack ASSUMPTION-0173-13, rebuild-proven by the AC-R9 invariant test), not a second stock truth.
        // WP-0174-P2 (MOD-0174 K-A): the per-lot position carries OnHand — a projection of the same ledger transactions,
        // written in the posting transaction and equal to Σ balance OnHand of the lot (property-tested), not a second truth.
        // MOD-0173-FU03: the reservation position (warehouse / lot levels) is the same projection as the SKU position, one level down
        // (rebuild-proven by the scoped invariant test, AC-11).
        Assert.Equal(
            [nameof(InventoryBalance), nameof(InventoryReservationPosition), nameof(InventorySkuPosition),
             nameof(Diten.InventoryService.Domain.Traceability.Entities.LotPosition)],
            quantityCarriers.OrderBy(x => x, StringComparer.Ordinal));
    }

    [Theory]
    [InlineData("mdm_products")]
    [InlineData("Diten.MdmService")]
    [InlineData("Diten.SupplyChainService")]
    [InlineData("Diten.ProcurementService")]
    [InlineData("diten_mdm")]
    public void No_production_source_references_another_services_data_or_code(string forbidden)
    {
        var offenders = SourceScan.Production()
            .Where(f => f.Body.Contains(forbidden, StringComparison.OrdinalIgnoreCase))
            .Select(f => f.RelativePath)
            .ToList();

        Assert.True(offenders.Count == 0, $"'{forbidden}' referenced by: {string.Join(", ", offenders)}");
    }

    [Fact]
    public void No_Model_B_Product_type_is_used()
    {
        // MOD-0182 (XMC-001, owner's OK Beste 2026-11-13): "Product" is the SCAN-BUNDLE scan STEP (context.step, pack §4.2) — a wire value
        // and the rule that compares it, not a Model B type. Only the three files that name the step are left out.
        string[] scanStepFiles =
        [
            "Diten.InventoryService.Domain/Barcode/Enums/BarcodeEnums.cs", "Diten.InventoryService.Domain/Barcode/Rules/ScanContextRules.cs",
            "Diten.InventoryService.Application/Features/Barcode/Services/ScanVerifier.cs",
            // MOD-0179 (XMC-001 X-P, owner's OK Beste 2026-11-14, decision d8b017faa): "Product" is the 3PL-BUNDLE wire name of the SKU mapping
            // kind (ThirdPartyMapping.Kind, pack §4.3) — an enum member, not a Model B type. Only this ONE file of MOD-0179 spells it.
            "Diten.InventoryService.Domain/ThirdPartyLogistics/Enums/ThirdPartyEnums.cs"
        ];
        var offenders = SourceScan.Production()
            .Where(f => !scanStepFiles.Contains(f.RelativePath.Replace('\\', '/'), StringComparer.Ordinal))
            .Where(f => Regex.IsMatch(f.Body, @"\bProduct\b(?!Ref|Reference|Master|RefQuery|RefValidation)"))
            .Select(f => f.RelativePath)
            .ToList();

        Assert.True(offenders.Count == 0, "Model B 'Product' referenced by: " + string.Join(", ", offenders));
    }

    [Fact]
    public void No_service_project_references_another_service()
    {
        var projects = Directory.EnumerateFiles(Path.Combine(TestInfrastructure.RepoPaths.ServiceRoot, "src"), "*.csproj", SearchOption.AllDirectories);
        foreach (var project in projects)
        {
            var references = Regex.Matches(File.ReadAllText(project), @"ProjectReference\s+Include=""([^""]+)""").Select(m => m.Groups[1].Value);
            Assert.All(references, r => Assert.True(
                r.Contains("Diten.InventoryService.", StringComparison.Ordinal) || r.Contains("Diten.BuildingBlocks.", StringComparison.Ordinal),
                $"{Path.GetFileName(project)} references {r}"));
        }
    }

    [Fact]
    public void The_domain_has_no_Mongo_or_framework_dependency()
    {
        var referenced = typeof(EntityBase).Assembly.GetReferencedAssemblies().Select(a => a.Name!).ToList();

        Assert.DoesNotContain(referenced, n => n.StartsWith("MongoDB", StringComparison.Ordinal));
        Assert.DoesNotContain(referenced, n => n.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal));
        Assert.DoesNotContain(referenced, n => n.StartsWith("MediatR", StringComparison.Ordinal));
    }

    [Fact]
    public void The_application_layer_does_not_touch_Mongo()
    {
        var referenced = Assembly.Load("Diten.InventoryService.Application").GetReferencedAssemblies().Select(a => a.Name!);

        Assert.DoesNotContain(referenced, n => n.StartsWith("MongoDB", StringComparison.Ordinal));
    }

    [Fact]
    public void Five_layers_exist()
    {
        var layers = Directory.GetDirectories(Path.Combine(TestInfrastructure.RepoPaths.ServiceRoot, "src")).Select(Path.GetFileName).OrderBy(x => x).ToList();

        Assert.Equal(
            [
                "Diten.InventoryService.Api", "Diten.InventoryService.Application", "Diten.InventoryService.Domain",
                "Diten.InventoryService.Infrastructure", "Diten.InventoryService.Persistence"
            ],
            layers);
    }
}
