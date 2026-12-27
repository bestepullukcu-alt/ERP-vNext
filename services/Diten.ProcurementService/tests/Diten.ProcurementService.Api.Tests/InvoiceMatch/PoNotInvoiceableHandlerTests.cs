using Diten.ProcurementService.Api.Tests.RequisitionPo;
using Diten.ProcurementService.Application.Features.InvoiceMatch.Commands;
using Diten.ProcurementService.Application.Features.InvoiceMatch.Handlers.CommandHandlers;
using Diten.ProcurementService.Domain.Entities;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.InvoiceMatch;

/// <summary>
/// MOD-0143 DL-7 (AC-X14 order, J-2) at the handler: an invalid decision is the handler's own 422 <c>VALIDATION_FAILED</c> even
/// when the order is not invoiceable — the order rule comes after the decision check. On the real host the request validator
/// answers an invalid decision first (400), so this order is only reachable here (<c>PoNotInvoiceableHostTests</c> measures the host).
/// </summary>
public sealed class PoNotInvoiceableHandlerTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private static readonly Guid Company = Guid.NewGuid();

    [Theory]
    [InlineData(PoStatus.Closed)]
    [InlineData(PoStatus.Cancelled)]
    [InlineData(PoStatus.Draft)]
    public async Task ACX14_an_invalid_decision_on_a_not_invoiceable_order_is_the_decision_422_not_PO_NOT_INVOICEABLE(PoStatus status)
    {
        var invoices = new FakeInvoiceMatchRepository(new List<Invoice>(), new List<MatchException>(), Tenant, Company);
        var orders = new FakePurchaseOrderRepository(new List<PurchaseOrder>(), Tenant, Company);
        await orders.CreateAsync(new PurchaseOrder { PoId = "PO-1", SupplierId = "SUP-1", Currency = "TRY", Status = status });
        await invoices.CreateAsync(new Invoice { InvoiceId = "INV-1", SupplierId = "SUP-1", PoId = "PO-1", Currency = "TRY", Status = InvoiceStatus.Exception, ExceptionId = "EXC-1" });
        await invoices.CreateExceptionAsync(new MatchException { ExceptionId = "EXC-1", InvoiceId = "INV-1", PoId = "PO-1", Status = MatchExceptionStatus.Open });
        var handler = new ResolveMatchExceptionHandler(invoices, orders, new FakeCurrentUserContext());

        var invalid = await handler.Handle(new ResolveMatchExceptionCommand("EXC-1", "pay-now", null, null), default);
        var approve = await handler.Handle(new ResolveMatchExceptionCommand("EXC-1", "approve", null, null), default);

        Assert.Equal((422, "VALIDATION_FAILED"), (invalid.StatusCode, Assert.Single(invalid.Errors!)));
        Assert.Equal((422, "PO_NOT_INVOICEABLE"), (approve.StatusCode, Assert.Single(approve.Errors!)));
        Assert.Equal(MatchExceptionStatus.Open, (await invoices.GetExceptionByExceptionIdAsync("EXC-1"))!.Status);
    }
}
