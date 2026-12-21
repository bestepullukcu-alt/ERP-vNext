using System.Text;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Commercial.Pricing;
using Diten.CrmService.Application.Features.Commercial.Pricing.FxRates;
using Diten.CrmService.Application.Features.Commercial.Pricing.PriceListImports;
using Diten.CrmService.Application.Features.Commercial.Pricing.PriceListImports.Commands;
using Diten.CrmService.Application.Features.Commercial.Pricing.PriceLists;
using Diten.CrmService.Application.Features.Commercial.Pricing.PriceLists.Commands;
using Xunit;

namespace Diten.CrmService.Application.Tests.Commercial.Pricing;

/// <summary>
/// PL-CUR (sahip isteği 2026-12-18) — the currency of a price list (create, update), of a price list upload head and of an FX
/// rate (create, every import row) is a code PUBLISHED and active in the BRD set <c>currency-minor-units</c>, checked after the
/// shape check: a published code passes (lower case is normalized), a well-formed but unpublished code (XXX) is 400
/// <c>pricing_request_invalid</c>, the set unpublished / unreadable is 503 <c>pricing_reference_data_unavailable</c> — and on
/// every refusal NOTHING is written (no record, no change-log row, no audit). Measured on CRM's real pipeline
/// (<see cref="PricingWorld"/>); only the BRD read is a fake (<see cref="FakeCurrencies"/>).
/// </summary>
public sealed class PricingCurrencyReferenceTests : IDisposable
{
    private const string NotPublished = "The currency is not a published ISO 4217 code.";
    private readonly PricingWorld _w = new();

    public void Dispose() => _w.Dispose();

    private static string Code<T>(Response<T> r) => r.Errors?.FirstOrDefault() ?? string.Empty;

    private static string Message<T>(Response<T> r) => r.Errors?.Skip(1).FirstOrDefault() ?? string.Empty;

    private static void Refused<T>(Response<T> r, string code, int status, string? message = null)
    {
        Assert.False(r.IsSuccessful);
        Assert.Equal((code, status), (Code(r), r.StatusCode));
        if (message is not null) Assert.Equal(message, Message(r));
    }

    private void NothingWritten()
    {
        Assert.Empty(_w.Lists.Store);
        Assert.Empty(_w.Imports.Store);
        Assert.Empty(_w.Fx.Store);
        Assert.Empty(_w.Log.Store);
    }

    private void AskedOnlyTheCurrencySet() => Assert.All(_w.Currencies.Asked, a => Assert.Equal(PricingCurrencyReference.CurrencySet, a.SetCode));

    // ── price list · create ─────────────────────────────────────────────────────────────────────────────────────

    private CreatePriceListCommand CreateList(string currency)
        => new(new PriceListInput("TR Resmî · Aralık", PricingWorld.LeTr, currency, "official", _w.Today.AddDays(5), null));

    [Theory]
    [InlineData("TRY", "TRY")]
    [InlineData("UZS", "UZS")]
    [InlineData(" uzs ", "UZS")]
    public async Task C1_price_list_create_takes_a_published_code_normalized(string currency, string stored)
    {
        var created = await _w.Send(CreateList(currency), PricingWorld.Marketing);

        Assert.True(created.IsSuccessful, string.Join(" | ", created.Errors ?? []));
        Assert.Equal(stored, created.Data!.Currency);
        Assert.Equal(stored, _w.Lists.Store.Single().Currency);
        Assert.Equal(new[] { (PricingCurrencyReference.CurrencySet, stored) }, _w.Currencies.Asked);
    }

    [Fact]
    public async Task C2_price_list_create_with_an_unpublished_code_is_400_and_writes_nothing()
    {
        var refused = await _w.Send(CreateList("XXX"), PricingWorld.Marketing);

        Refused(refused, PricingErrors.Invalid, 400, NotPublished);
        NothingWritten();
        Assert.Empty(_w.Audit.Bodies);
    }

    [Fact]
    public async Task C3_price_list_create_with_the_set_missing_is_503_and_writes_nothing()
    {
        _w.Currencies.Missing = true;

        var refused = await _w.Send(CreateList("TRY"), PricingWorld.Marketing);

        Refused(refused, PricingErrors.ReferenceUnavailable, 503);
        NothingWritten();
        Assert.Empty(_w.Audit.Bodies);
    }

    [Fact]
    public async Task C4_the_shape_check_comes_first_a_bad_shape_never_asks_the_reference()
    {
        var refused = await _w.Send(CreateList("TR"), PricingWorld.Marketing);

        Refused(refused, PricingErrors.Invalid, 400, "The currency is required (ISO 4217, three letters).");
        Assert.Empty(_w.Currencies.Asked);
        NothingWritten();
    }

    // ── price list · update ─────────────────────────────────────────────────────────────────────────────────────

    private async Task<PriceListDto> Draft()
    {
        var created = await _w.Send(CreateList("TRY"), PricingWorld.Marketing);
        Assert.True(created.IsSuccessful, string.Join(" | ", created.Errors ?? []));
        _w.Currencies.Asked.Clear();
        return created.Data!;
    }

    private static UpdatePriceListCommand UpdateCurrency(Guid id, string? currency)
        => new(id, new PriceListInput(currency is null ? "renamed" : null, null, currency, null, null, null));

    [Theory]
    [InlineData("UZS", "UZS")]
    [InlineData("kzt", "KZT")]
    public async Task U1_price_list_update_takes_a_published_code(string currency, string stored)
    {
        var draft = await Draft();

        var updated = await _w.Send(UpdateCurrency(draft.Id, currency), PricingWorld.Marketing);

        Assert.True(updated.IsSuccessful, string.Join(" | ", updated.Errors ?? []));
        Assert.Equal(stored, _w.Lists.Store.Single().Currency);
        AskedOnlyTheCurrencySet();
    }

    [Fact]
    public async Task U2_price_list_update_with_an_unpublished_code_is_400_and_the_list_is_unchanged()
    {
        var draft = await Draft();
        var logRows = _w.Log.Store.Count;

        var refused = await _w.Send(UpdateCurrency(draft.Id, "XXX"), PricingWorld.Marketing);

        Refused(refused, PricingErrors.Invalid, 400, NotPublished);
        var list = _w.Lists.Store.Single();
        Assert.Equal(("TRY", draft.Version), (list.Currency, list.Version));
        Assert.Equal(logRows, _w.Log.Store.Count);
    }

    [Fact]
    public async Task U3_price_list_update_with_the_set_missing_is_503_and_the_list_is_unchanged()
    {
        var draft = await Draft();
        var logRows = _w.Log.Store.Count;
        _w.Currencies.Missing = true;

        var refused = await _w.Send(UpdateCurrency(draft.Id, "UZS"), PricingWorld.Marketing);

        Refused(refused, PricingErrors.ReferenceUnavailable, 503);
        var list = _w.Lists.Store.Single();
        Assert.Equal(("TRY", draft.Version), (list.Currency, list.Version));
        Assert.Equal(logRows, _w.Log.Store.Count);
    }

    [Fact]
    public async Task U4_an_update_that_does_not_send_a_currency_does_not_ask_the_reference()
    {
        var draft = await Draft();
        _w.Currencies.Missing = true;                    // would refuse if it were asked

        var updated = await _w.Send(UpdateCurrency(draft.Id, null), PricingWorld.Marketing);

        Assert.True(updated.IsSuccessful, string.Join(" | ", updated.Errors ?? []));
        Assert.Empty(_w.Currencies.Asked);
    }

    // ── price list upload head ──────────────────────────────────────────────────────────────────────────────────

    private UploadPriceListImportCommand Upload(string currency)
        => new(new PriceListImportUpload("TR Resmî · Aralık", PricingWorld.LeTr, currency, "official", _w.Today.AddDays(5), null, "aralik.csv",
            Encoding.UTF8.GetBytes("Ürün Kodu;Eczacı Alış;KDV\nLS-TUT;430.00;10\n"), new PriceListFileColumns(null, "Ürün Kodu", null, "Eczacı Alış", null, "KDV")));

    [Theory]
    [InlineData("TRY", "TRY")]
    [InlineData("uzs", "UZS")]
    public async Task I1_the_upload_head_takes_a_published_code(string currency, string stored)
    {
        var uploaded = await _w.Send(Upload(currency), PricingWorld.Marketing);

        Assert.True(uploaded.IsSuccessful, string.Join(" | ", uploaded.Errors ?? []));
        Assert.Equal(stored, _w.Imports.Store.Single().Currency);
        Assert.Equal(new[] { (PricingCurrencyReference.CurrencySet, stored) }, _w.Currencies.Asked);
    }

    [Fact]
    public async Task I2_the_upload_head_with_an_unpublished_code_is_400_and_writes_nothing()
    {
        var refused = await _w.Send(Upload("XXX"), PricingWorld.Marketing);

        Refused(refused, PricingErrors.Invalid, 400, NotPublished);
        NothingWritten();
    }

    [Fact]
    public async Task I3_the_upload_head_with_the_set_missing_is_503_and_writes_nothing()
    {
        _w.Currencies.Missing = true;

        var refused = await _w.Send(Upload("TRY"), PricingWorld.Marketing);

        Refused(refused, PricingErrors.ReferenceUnavailable, 503);
        NothingWritten();
    }

    // ── FX rate · create ────────────────────────────────────────────────────────────────────────────────────────

    private FxRateInput Fx(string from, string to, int day = 0) => new(PricingWorld.LeAe, from, to, _w.Today.AddDays(-day), 3.6725m, "manual");

    [Theory]
    [InlineData("USD", "AED", "USD", "AED")]
    [InlineData("usd", "uzs", "USD", "UZS")]
    public async Task F1_an_fx_rate_takes_two_published_codes_normalized(string from, string to, string storedFrom, string storedTo)
    {
        var created = await _w.Send(new CreateFxRateCommand(Fx(from, to)), PricingWorld.SalesOps);

        Assert.True(created.IsSuccessful, string.Join(" | ", created.Errors ?? []));
        var rate = _w.Fx.Store.Single();
        Assert.Equal((storedFrom, storedTo), (rate.FromCurrency, rate.ToCurrency));
        Assert.Equal(new[] { storedFrom, storedTo }, _w.Currencies.Asked.Select(a => a.Value));
        AskedOnlyTheCurrencySet();
    }

    [Theory]
    [InlineData("XXX", "AED")]
    [InlineData("USD", "XXX")]
    public async Task F2_an_fx_rate_with_an_unpublished_code_on_either_side_is_400_and_writes_nothing(string from, string to)
    {
        var refused = await _w.Send(new CreateFxRateCommand(Fx(from, to)), PricingWorld.SalesOps);

        Refused(refused, PricingErrors.Invalid, 400, NotPublished);
        NothingWritten();
        Assert.Empty(_w.Audit.Bodies);
    }

    [Fact]
    public async Task F3_an_fx_rate_with_the_set_missing_is_503_and_writes_nothing()
    {
        _w.Currencies.Missing = true;

        var refused = await _w.Send(new CreateFxRateCommand(Fx("USD", "AED")), PricingWorld.SalesOps);

        Refused(refused, PricingErrors.ReferenceUnavailable, 503);
        NothingWritten();
        Assert.Empty(_w.Audit.Bodies);
    }

    [Fact]
    public async Task F4_the_same_currency_on_both_sides_stays_the_shape_rule_and_never_asks_the_reference()
    {
        var refused = await _w.Send(new CreateFxRateCommand(Fx("USD", "usd")), PricingWorld.SalesOps);

        Refused(refused, PricingErrors.FxRateInvalid, 400);
        Assert.Empty(_w.Currencies.Asked);
    }

    // ── FX rate · import rows ───────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task X1_an_import_of_published_codes_passes_and_asks_each_distinct_code_once()
    {
        var result = await _w.Send(new ImportFxRatesCommand(new FxRateImportInput([Fx("USD", "AED", 1), Fx("usd", "aed", 2), Fx("EUR", "UZS", 1)])), PricingWorld.SalesOps);

        Assert.True(result.IsSuccessful, string.Join(" | ", result.Errors ?? []));
        Assert.Equal(3, result.Data!.Created);
        Assert.Equal(new[] { "USD", "AED", "EUR", "UZS" }, _w.Currencies.Asked.Select(a => a.Value));
        AskedOnlyTheCurrencySet();
    }

    [Fact]
    public async Task X2_an_import_row_with_an_unpublished_code_is_400_naming_the_row_and_writes_nothing()
    {
        var refused = await _w.Send(new ImportFxRatesCommand(new FxRateImportInput([Fx("USD", "AED", 1), Fx("USD", "AED", 2), Fx("USD", "xxx", 3)])),
            PricingWorld.SalesOps);

        Refused(refused, PricingErrors.Invalid, 400, "Row 3: " + NotPublished);
        NothingWritten();
        Assert.Empty(_w.Audit.Bodies);
    }

    [Fact]
    public async Task X3_an_import_with_the_set_missing_is_503_and_writes_nothing()
    {
        _w.Currencies.Missing = true;

        var refused = await _w.Send(new ImportFxRatesCommand(new FxRateImportInput([Fx("USD", "AED", 1)])), PricingWorld.SalesOps);

        Refused(refused, PricingErrors.ReferenceUnavailable, 503);
        NothingWritten();
        Assert.Empty(_w.Audit.Bodies);
    }
}
