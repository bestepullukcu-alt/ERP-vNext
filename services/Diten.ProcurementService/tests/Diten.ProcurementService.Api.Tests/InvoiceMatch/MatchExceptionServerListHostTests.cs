using System.Net;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.InvoiceMatch;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 = MOD-0143 DL-5 (sahip kararı V-1: the screen's list is the EXCEPTION QUEUE,
/// <c>GET /api/invoice-match/exceptions</c>): §16 AC-C3, AC-C5, AC-C7 on the real host + real Mongo. The repeated
/// exception-status filter is <c>status</c>; the reason filter is the single <c>reasonCode</c> (unchanged) or the repeated
/// <c>reasonCodes</c> (Revizyon 8). Each seeded exception <c>EXC-n</c> belongs to invoice <c>INV-n</c> of order <c>PO-n</c>.
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class MatchExceptionServerListHostTests(ProcurementMongoReplicaSet mongo) : ServerListHostTestsBase(mongo)
{
    protected override string ListPath => "/api/invoice-match/exceptions";
    protected override string ExportPath => "/api/invoice-match/exceptions/export";
    protected override string ReadPermission => "procurement.invoice-match.read";
    protected override string CodeKey => "invoiceId";
    protected override string CodeOf(int index) => $"INV-{index:D4}";
    protected override string CursorOf(int index) => $"EXC-{index:D4}";
    protected override string StatusesParam => "status";
    protected override string? SingleStatusPair => null;
    protected override string[] Statuses => ["Open", "Resolved", "Open"];
    protected override string[] ExportKeys => ["invoiceId", "poId", "reasonCode", "status"];
    protected override (string Resx, string Key) CodeHeader => ("Views/Procurement/InvoiceMatch/InvoiceMatchIndex", "InvoiceId");

    private Func<int, MatchExceptionReason> _reason = _ => MatchExceptionReason.QtyMismatch;

    protected override Task InsertAsync(IMongoDatabase database, IReadOnlyList<ServerListSeed> seeds) =>
        database.GetCollection<MatchException>(InvoiceMatchIndexConfiguration.MatchExceptionCollectionName).InsertManyAsync(seeds.Select(s => new MatchException
        {
            ExceptionId = s.Code.StartsWith("INV-", StringComparison.Ordinal) ? "EXC-" + s.Code[4..] : $"EXC-X{s.Index:D4}",
            InvoiceId = s.Code,
            PoId = s.Code.StartsWith("INV-", StringComparison.Ordinal) ? "PO-" + s.Code[4..] : null,
            ReasonCode = _reason(s.Index),
            Status = Enum.Parse<MatchExceptionStatus>(s.Status),
            TenantId = s.Tenant,
            LegalEntityId = s.Company,
            IsDeleted = s.Deleted,
            DeletedAt = s.Deleted ? DateTimeOffset.UtcNow : null
        }));

    // The base class's repeated-filter test needs three DIFFERENT values; the queue has two statuses — so it is measured
    // here with the real 30 / 21 split of MOD-0143 AC-C7 (Y-2) instead.
    [Fact]
    public async Task Status_filter_open_resolved_and_both_hold_beyond_the_first_50()
    {
        await SeedAsync(51, i => i <= 30 ? "Open" : "Resolved");
        var reader = Reader();
        var open = await DataAsync(await reader.GetAsync($"{ListPath}?start=0&length=10&status=Open"));
        Assert.Equal(30, open.GetProperty("filteredTotal").GetInt64());
        Assert.Equal(51, open.GetProperty("total").GetInt64());
        var resolved = await DataAsync(await reader.GetAsync($"{ListPath}?start=20&length=10&status=Resolved"));
        Assert.Equal(21, resolved.GetProperty("filteredTotal").GetInt64());
        Assert.Equal(["INV-0051"], Codes(resolved, CodeKey));
        var both = await DataAsync(await reader.GetAsync($"{ListPath}?start=0&length=10&status=Open&status=Resolved"));
        Assert.Equal(51, both.GetProperty("filteredTotal").GetInt64());
        // no status at the endpoint = both (today's shape; the SCREEN sends Open by default)
        var none = await DataAsync(await reader.GetAsync($"{ListPath}?start=0&length=10"));
        Assert.Equal(51, none.GetProperty("filteredTotal").GetInt64());
    }

    [Fact]
    public async Task Repeated_reason_codes_select_every_named_reason_and_the_single_one_stays()
    {
        _reason = i => (i % 3) switch { 0 => MatchExceptionReason.PriceMismatch, 1 => MatchExceptionReason.QtyMismatch, _ => MatchExceptionReason.NoReceipt };
        await SeedAsync(60);
        var reader = Reader();
        var two = await DataAsync(await reader.GetAsync($"{ListPath}?start=0&length=500&reasonCodes=PriceMismatch&reasonCodes=QtyMismatch"));
        Assert.Equal(40, two.GetProperty("filteredTotal").GetInt64());
        Assert.Contains("INV-0058", Codes(two, CodeKey));

        var oneRepeated = await DataAsync(await reader.GetAsync($"{ListPath}?start=0&length=500&reasonCodes=NoReceipt"));
        var single = await DataAsync(await reader.GetAsync($"{ListPath}?start=0&length=500&reasonCode=NoReceipt"));
        Assert.Equal(20, oneRepeated.GetProperty("filteredTotal").GetInt64());
        Assert.Equal(Codes(single, CodeKey), Codes(oneRepeated, CodeKey));

        await AssertRefusedAsync(await reader.GetAsync($"{ListPath}?start=0&length=10&reasonCode=NoReceipt&reasonCodes=QtyMismatch"), HttpStatusCode.BadRequest, "VALIDATION_FAILED");
        await AssertRefusedAsync(await reader.GetAsync($"{ListPath}?start=0&length=10&reasonCodes=NoSuchReason"), HttpStatusCode.BadRequest, "VALIDATION_FAILED");

        var rows = await CsvAsync(await reader.GetAsync($"{ExportPath}?format=csv&columns=invoiceId,reasonCode&reasonCodes=PriceMismatch&reasonCodes=QtyMismatch"));
        Assert.Equal(41, rows.Count);
    }

    [Fact]
    public async Task Search_runs_on_the_exception_the_invoice_and_the_order_code()
    {
        await SeedAsync(12);
        var reader = Reader();
        foreach (var needle in new[] { "exc-0007", "inv-0007", "po-0007" })
        {
            var page = await DataAsync(await reader.GetAsync($"{ListPath}?start=0&length=10&search={needle}"));
            Assert.Equal(["INV-0007"], Codes(page, CodeKey));
        }
    }

    [Fact]
    public async Task The_export_route_does_not_meet_the_resolve_route()
    {
        await SeedAsync(1);
        Assert.Equal(HttpStatusCode.MethodNotAllowed, (await Reader().PostAsync("/api/invoice-match/exceptions/export", null)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await Reader().GetAsync($"{ExportPath}?format=csv")).StatusCode);
    }
}
