using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Diten.BuildingBlocks.CentralAudit;
using Diten.ProcurementService.Api.Tests.Sourcing;
using Diten.ProcurementService.Api.Tests.Suppliers.Contract;
using Diten.ProcurementService.Application.Features.PurchaseOrder;
using Diten.ProcurementService.Application.Features.PurchaseOrder.Commands;
using Diten.ProcurementService.Application.Features.PurchaseOrder.Handlers.CommandHandlers;
using Diten.ProcurementService.Application.Features.Requisition;
using Diten.ProcurementService.Application.Features.Requisition.Commands;
using Diten.ProcurementService.Application.Features.Requisition.Handlers.CommandHandlers;
using Diten.ProcurementService.Domain.Entities;
using FluentValidation;
using MediatR;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.RequisitionPo;

/// <summary>
/// MOD-0141 DL-6 / DL-7 guards measured on the PRODUCTION assembly and sources (no Mongo): no validator for the four new
/// commands (pack §10 F-1 — a validator would answer 400 before the handler's 403 → 404 → 409 → 422 order), no fake
/// <c>WF-</c> id left in the requisition / purchase-order features (R-3), §21's marked set and values (R-5), every
/// transaction of the two stores enlists the central-audit event, and the unknown-product 404 of both update handlers.
/// </summary>
public sealed class RequisitionPoDl67GuardTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private static readonly Guid Company = Guid.NewGuid();

    private static readonly Type[] WriteCommands = typeof(UpdateRequisitionCommand).Assembly.GetTypes()
        .Where(t => t is { IsClass: true, IsAbstract: false }
                    && (t.Namespace ?? string.Empty) is var ns
                    && (ns.StartsWith("Diten.ProcurementService.Application.Features.Requisition", StringComparison.Ordinal)
                        || ns.StartsWith("Diten.ProcurementService.Application.Features.PurchaseOrder", StringComparison.Ordinal))
                    && t.GetInterfaces().Any(i => i == typeof(IBaseRequest))
                    && !(t.Name.EndsWith("Query", StringComparison.Ordinal) || ns.Contains(".Queries", StringComparison.Ordinal)))
        .OrderBy(t => t.Name, StringComparer.Ordinal)
        .ToArray();

    [Fact]
    public void The_four_new_commands_have_no_validator()
    {
        var guarded = new[] { typeof(UpdateRequisitionCommand), typeof(ApproveRequisitionCommand), typeof(RejectRequisitionCommand), typeof(UpdatePurchaseOrderCommand) };
        var validated = typeof(UpdateRequisitionCommand).Assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false })
            .SelectMany(t => t.GetInterfaces())
            .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IValidator<>))
            .Select(i => i.GetGenericArguments()[0])
            .ToHashSet();

        Assert.Contains(typeof(CreatePurchaseOrderCommand), validated);       // vacuity: the scan sees the existing validators
        Assert.Empty(guarded.Where(validated.Contains));
    }

    [Fact]
    public void No_fake_workflow_id_is_left_in_the_requisition_and_purchase_order_features()
    {
        var features = Path.Combine(SupplierContractChecks.RepoRoot, "services", "Diten.ProcurementService", "src", "Diten.ProcurementService.Application", "Features");
        var files = new[] { "Requisition", "PurchaseOrder" }
            .SelectMany(d => Directory.GetFiles(Path.Combine(features, d), "*.cs", SearchOption.AllDirectories))
            .ToList();

        Assert.True(files.Count > 10, $"only {files.Count} files scanned");
        Assert.Empty(files.Where(f => File.ReadAllText(f).Contains("\"WF-", StringComparison.Ordinal)).Select(Path.GetFileName));
    }

    [Fact]
    public void The_marked_set_is_exactly_the_six_section_21_commands_with_platform_values()
    {
        var marked = WriteCommands.Where(t => typeof(ICentralAuditDeclaration).IsAssignableFrom(t)).Select(t => t.Name).ToArray();
        var unmarked = WriteCommands.Where(t => !typeof(ICentralAuditDeclaration).IsAssignableFrom(t)).Select(t => t.Name).ToArray();

        Assert.Equal(
            [
                "ApprovePurchaseOrderCommand", "ApproveRequisitionCommand", "RejectRequisitionCommand", "SubmitRequisitionCommand",
                "UpdatePurchaseOrderCommand", "UpdateRequisitionCommand"
            ],
            marked);
        Assert.Equal(
            [
                "BulkDeletePurchaseOrderCommand", "BulkDeleteRequisitionCommand", "CreatePurchaseOrderCommand", "CreateRequisitionCommand",
                "DeletePurchaseOrderCommand", "DeleteRequisitionCommand"
            ],
            unmarked);
        Assert.DoesNotContain(WriteCommands, t => typeof(ICentralAuditOutsideTransaction).IsAssignableFrom(t));

        var expected = new Dictionary<string, (string Operation, string Entity)>
        {
            ["UpdateRequisitionCommand"] = ("Update", "Requisition"),
            ["SubmitRequisitionCommand"] = ("LifecycleTransition", "Requisition"),
            ["ApproveRequisitionCommand"] = ("LifecycleTransition", "Requisition"),
            ["RejectRequisitionCommand"] = ("LifecycleTransition", "Requisition"),
            ["UpdatePurchaseOrderCommand"] = ("Update", "PurchaseOrder"),
            ["ApprovePurchaseOrderCommand"] = ("LifecycleTransition", "PurchaseOrder")
        };
        foreach (var type in WriteCommands.Where(t => typeof(ICentralAuditDeclaration).IsAssignableFrom(t)))
        {
            var metadata = ((ICentralAuditDeclaration)RuntimeHelpers.GetUninitializedObject(type)).CentralAudit;
            Assert.True(CentralAuditPlatformValues.IsKnown(metadata), $"{type.Name}: {metadata.Category} / {metadata.Operation}");
            Assert.Equal(("MasterData", "procurement-requisition-po"), (metadata.Category, metadata.SourceModule));
            Assert.Equal(expected[type.Name], (metadata.Operation, metadata.EntityType));
        }
    }

    [Fact]
    public void The_entity_id_of_the_audit_row_is_the_records_id()
    {
        var id = Guid.NewGuid();
        var requisition = Diten.Shared.Core.Response<RequisitionDto>.Success(
            new RequisitionDto(id, "REQ-1", RequisitionStatus.Draft, [], null, null, 1, "v1"), 200);
        Assert.Equal(id, new UpdateRequisitionCommand("REQ-1", "0", null, null).CentralAuditEntityId(requisition));
        Assert.Null(new UpdateRequisitionCommand("REQ-1", "0", null, null).CentralAuditEntityId(null));
    }

    [Fact]
    public void Every_transaction_of_the_requisition_and_purchase_order_stores_enlists_the_central_audit_event()
    {
        var repositories = Path.Combine(SupplierContractChecks.RepoRoot, "services", "Diten.ProcurementService", "src", "Diten.ProcurementService.Persistence", "Repositories");
        var seen = 0;
        var failures = new List<string>();
        foreach (var file in new[] { "RequisitionRepository.cs", "PurchaseOrderRepository.cs" })
        {
            var text = Regex.Replace(File.ReadAllText(Path.Combine(repositories, file)), @"//[^\n]*", string.Empty);
            Assert.DoesNotContain("StartTransaction(", text, StringComparison.Ordinal);
            var starts = Regex.Matches(text, @"WithTransactionAsync\(").Select(m => m.Index).ToList();
            Assert.True(starts.Count == 1, $"{file}: {starts.Count} transactions");
            seen += starts.Count;
            var window = text[starts[0]..Math.Min(text.Length, starts[0] + 1200)];
            if (!window.Contains("CentralAuditTransaction.EnlistAsync(s", StringComparison.Ordinal))
            {
                failures.Add($"{file}: the UpdateAsync transaction does not enlist the central-audit event");
            }
        }

        Assert.Equal(2, seen);
        Assert.Empty(failures);
    }

    // ------------------------------------------------------------------------------------------------ unknown product → 404
    [Fact]
    public async Task Updating_a_requisition_with_an_unknown_item_is_404_UNKNOWN_REFERENCE_and_a_known_one_passes()
    {
        var store = new List<Requisition>
        {
            new() { RequisitionId = "REQ-1", Status = RequisitionStatus.Draft, TenantId = Tenant, LegalEntityId = Company, Lines = [] }
        };
        var repository = new FakeRequisitionRepository(store, Tenant, Company);
        var handler = new UpdateRequisitionHandler(repository, new FakeProductReferenceValidator(["ITEM-KNOWN"]));

        var unknown = await handler.Handle(new UpdateRequisitionCommand("REQ-1", "0",
            [new RequisitionUpdateLineInput("ITEM-GHOST", null, "1", "EA", null)], null), CancellationToken.None);
        Assert.Equal((404, "UNKNOWN_REFERENCE"), (unknown.StatusCode, unknown.Errors![0]));
        Assert.Equal(0, store[0].Version);

        var known = await handler.Handle(new UpdateRequisitionCommand("REQ-1", "0",
            [new RequisitionUpdateLineInput("ITEM-KNOWN", null, "1", "EA", null)], null), CancellationToken.None);
        Assert.Equal(200, known.StatusCode);
    }

    [Fact]
    public async Task Updating_a_purchase_order_with_an_unknown_item_is_404_UNKNOWN_REFERENCE_and_a_known_one_passes()
    {
        var store = new List<PurchaseOrder>
        {
            new() { PoId = "PO-1", SupplierId = "SUP-1", Currency = "TRY", Status = PoStatus.Draft, TenantId = Tenant, LegalEntityId = Company, Lines = [], TotalAmount = "0" }
        };
        var repository = new FakePurchaseOrderRepository(store, Tenant, Company);
        var handler = new UpdatePurchaseOrderHandler(repository, new FakeProductReferenceValidator(["ITEM-KNOWN"]));

        var unknown = await handler.Handle(new UpdatePurchaseOrderCommand("PO-1", "0", null, null, "TRY",
            [new PoUpdateLineInput(null, "ITEM-GHOST", null, "1", "EA", "1")], null, null), CancellationToken.None);
        Assert.Equal((404, "UNKNOWN_REFERENCE"), (unknown.StatusCode, unknown.Errors![0]));
        Assert.Equal(0, store[0].Version);

        var known = await handler.Handle(new UpdatePurchaseOrderCommand("PO-1", "0", null, null, "TRY",
            [new PoUpdateLineInput(null, "ITEM-KNOWN", null, "1", "EA", "1")], null, null), CancellationToken.None);
        Assert.Equal(200, known.StatusCode);
    }
}
