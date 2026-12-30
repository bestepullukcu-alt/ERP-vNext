using System.Collections;
using System.Globalization;
using System.Resources;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Diten.CrmService.Application.Features.Commercial.PreOrders;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Commands;
using Diten.CrmService.Application.Features.VisitPlanning.MyAccounts;
using Diten.CrmService.Application.Features.VisitNotifications;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Infrastructure.Commercial;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;
using Xunit;
using AccountRow = Diten.CrmService.Domain.Entities.Account;

namespace Diten.CrmService.Application.Tests.Commercial.PreOrders;

/// <summary>MOD-0168-FU02 DL-4 — the depot and the pharmacy copy, their e-mails, the language of each recipient and the rep's name
/// (AC-12, AC-13, AC-14, AC-20, AC-27; AC-4 where DL-4 touches it), on the production template, producer, transmitter and notifier.
/// The Platform dispatch and MOD-0262 are doubles: no e-mail leaves. AC-35 is in <see cref="PreOrderFu02DistributorMongoTests"/>.</summary>
public sealed class PreOrderFu02DocumentTests : PreOrderTestBase
{
    internal const string EnglishOnly = "This document cannot be printed in the recipient's language yet; it is issued in English.";
    private const string RepName = "Ayşe Temsilci";
    private const string DepotCopy = PreOrderDocumentCopies.Depot;
    private const string PharmacyCopy = PreOrderDocumentCopies.Pharmacy;
    private static readonly PreOrderMailTests.DedupingPlatform Platform = new();
    private static readonly PreOrderDocumentTests.FakeDocumentStore Store = new();
    private static readonly PreOrderDocumentTests.RecordingRenderer Renderer = new();
    private static string? _fallback;

    public PreOrderFu02DocumentTests() : base(Wire)
    {
        Platform.Reset();
        Store.Reset();
        Renderer.Reset();
        _fallback = null;
        W.Mdm.LegalEntities[PreOrderWorld.LeTr] = W.Mdm.LegalEntities[PreOrderWorld.LeTr] with { Address = "Deneme Cad. 1, İstanbul", TaxNumber = "1112223334" };
    }

    private static void Wire(IServiceCollection services)
    {
        PreOrderMailTests.Wire(Platform, null)(services);
        services.AddSingleton<IPreOrderDocumentRenderer>(Renderer);
        services.AddSingleton<IPreOrderDocumentStore>(Store);
        services.AddSingleton<IPreOrderDocumentSettings>(_ => new ConfigurationPreOrderDocumentSettings(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Commercial:PreOrders:Document:FallbackLanguage"] = _fallback }).Build()));
        services.AddScoped<IPreOrderDocumentProducer, PreOrderDocumentProducer>();
    }

    private Guid AddAccount(string name, Guid? parent = null, string country = "TR", string type = "distributor")
    {
        var account = new AccountRow
        {
            Id = Guid.NewGuid(), TenantId = PreOrderWorld.Tenant, AccountName = name, AccountCode = "DL4-" + W.Accounts.Items.Count, AccountType = type,
            ParentAccountId = parent, CountryRef = country, AddressLine = name + " Cad. 5", ResponsiblePersonEmail = type + "@fu02.test", Status = "active"
        };
        W.Accounts.Items.Add(account);
        return account.Id;
    }

    /// <summary>The rep also works in this country (their company stays the TR one).</summary>
    private void RepWorksIn(string country)
    {
        var from = W.Clock.Now.AddYears(-1);
        var model = new TerritoryModel { TenantId = PreOrderWorld.Tenant, ModelCode = "T-" + country, CountryScope = country, Status = "active", EffectiveFrom = from };
        W.TerritoryModels.Items.Add(model);
        W.RepAssignments.Items.Add(new TerritoryResourceAssignment
        {
            TenantId = PreOrderWorld.Tenant, ModelId = model.Id, TerritoryId = Guid.NewGuid(), CoverageScope = TerritoryCoverageScopes.ExactTerritory, Status = "active",
            Resource = new TerritoryResourceRef { ResourceId = PreOrderWorld.Rep.ToString("D"), ResourceType = "user" }, ValidFrom = from
        });
    }

    /// <summary>An order approved and handed over; <paramref name="change"/> edits the stored order before the decision.</summary>
    private async Task<PreOrder> Transmitted(PreOrderInput? input = null, Action<PreOrder>? change = null)
    {
        var pending = await Pending(input: input);
        change?.Invoke(W.Orders.Store.Single(o => o.Id == pending.Id));
        Platform.Requests.Clear();
        Ok(await Decide(pending.Id, PreOrderDecisions.Approve));
        return W.Stored(pending.Id);
    }

    private static PlatformNotificationRequest Mail(string eventCode) => Platform.Requests.Single(r => r.EventCode == eventCode);

    private static IReadOnlyList<PlatformNotificationRequest> ExternalMails() => Platform.Requests.Where(r => r.To.Any(t => t.Email is not null)).ToList();

    private static List<string> From(IReadOnlyList<string> text, string heading, int count) => text.SkipWhile(t => t != heading).Take(count).ToList();

    /// <summary>What the page of the PDF draws: how many characters, and how many of them are glyph 0 — the font's empty box. PDFsharp
    /// writes a word of Windows-1252 characters as a plain string "(…)" and any other as glyph ids "&lt;…&gt;"; only the second shows a box.</summary>
    private static (int Drawn, int Boxes) Glyphs(byte[] pdf)
    {
        using var document = PdfReader.Open(new MemoryStream(pdf), PdfDocumentOpenMode.Import);
        var operators = string.Concat(document.Pages.Cast<PdfPage>().SelectMany(p => p.Contents.Elements.OfType<PdfReference>())
            .Select(r => Encoding.Latin1.GetString(((PdfDictionary)r.Value).Stream!.UnfilteredValue)));
        var ids = Regex.Matches(operators, "<([0-9A-Fa-f]+)>").SelectMany(m => m.Groups[1].Value.Chunk(4)).Select(c => new string(c)).ToList();
        var plain = Regex.Matches(operators, @"\(((?:\\.|[^\\()])*)\)\s*Tj", RegexOptions.Singleline).Sum(m => Regex.Replace(m.Groups[1].Value, @"\\([0-7]{3}|.)", "x", RegexOptions.Singleline).Length);
        return (ids.Count + plain, ids.Count(id => id == "0000"));
    }

    /// <summary>The characters of a text the font cannot draw, bold or regular: each is printed next to a Cyrillic letter, so as a glyph id.</summary>
    private static string Undrawable(PreOrder order, IEnumerable<string> text)
        => string.Concat(string.Concat(text).Distinct().Where(c => c != ' ').Where(c =>
        {
            order.Pharmacy.Name = order.Distributor!.Name = $"Ж{c}Ж";
            return Glyphs(new PreOrderDocumentRenderer().Render(PreOrderDocumentRules.Build(order, PharmacyCopy, "en", null)).Pdf).Boxes > 0;
        }));

    private static IReadOnlyList<string> Render(PreOrder order, string copy, string language)
        => new PreOrderDocumentRenderer().Render(PreOrderDocumentRules.Build(order, copy, language, null)).Text;

    // ── AC-12: who is who ────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC12_the_distributor_and_its_depot_sell_the_pharmacy_buys_and_our_company_supplies()
    {
        var order = await Transmitted(Input(AddAccount("Kadıköy Depo", AddAccount("Ana Distribütör"))) with { RequestedDeliveryDate = W.Today.AddDays(3) });

        Assert.Equal(PreOrderStatuses.Transmitted, order.Status);
        foreach (var copy in PreOrderDocumentCopies.All)
        {
            var text = Renderer.Text(copy);
            Assert.Equal(["Satan", "Ana Distribütör", "Adres: Ana Distribütör Cad. 5", "Teslim eden depo: Kadıköy Depo", "Depo e-postası: distributor@fu02.test"], From(text, "Satan", 5));
            Assert.Equal(["Alıcı (eczane)", "Eczane Şifa", "Adres: Bağdat Cad. 1"], From(text, "Alıcı (eczane)", 3));
            Assert.Equal(["Tedarikçi", "Grand Medical TR", "Deneme Cad. 1, İstanbul", "VKN: 1112223334"], From(text, "Tedarikçi", 4));
            Assert.Contains("Sipariş no: " + order.Code, text);
            Assert.Contains("Sipariş tarihi: 21.10.2026", text);
            Assert.Contains("Teslim tarihi: 24.10.2026", text);
            Assert.Equal(["TUTUKON 100 mg 28 tablet", "—", "20", "10+2 (+4)"], From(text, "TUTUKON 100 mg 28 tablet", 4));
            Assert.Single(text, t => t.Contains("Ana Distribütör", StringComparison.Ordinal) && !t.StartsWith("Adres", StringComparison.Ordinal));
            Assert.Contains("Bu bir ön sipariştir; faturayı satan distribütör düzenler.", text);
            Assert.DoesNotContain("Bu bir ön sipariştir; faturayı depo düzenler.", text);
        }
    }

    [Fact]
    public async Task AC12_the_depot_copy_prints_the_eight_columns_the_totals_and_the_signature_in_order()
    {
        await Transmitted(Input(AddAccount("Kadıköy Depo", AddAccount("Ana Distribütör"))));
        var text = Renderer.Text(DepotCopy);

        Assert.Equal(
            [
                "Ürün", "Barkod", "Adet", "MF", "İskonto %", "Birim fiyat", "KDV %", "Satır toplamı",
                "TUTUKON 100 mg 28 tablet", "—", "20", "10+2 (+4)", "5 %", "412,60", "10 %", "7.839,40",
                "Ara toplam (KDV hariç, liste): 8.252,00 TRY", "İskonto: 412,60 TRY", "Net: 7.839,40 TRY", "KDV: 783,94 TRY", "Toplam: 8.623,34 TRY",
                "Eczacı imzası", "İmzalayan: Ecz. Ali Veli · 21.10.2026 12:00 (Europe/Istanbul)", "Onaylayan: Yönetici b200 · 21.10.2026 12:00 (Europe/Istanbul)",
                "Not: Kasım siparişi", "Bu bir ön sipariştir; faturayı satan distribütör düzenler."
            ],
            From(text, "Ürün", 26));
    }

    [Fact]
    public async Task AC12_a_depot_that_sells_itself_is_both_the_seller_and_the_delivering_depot()
    {
        await Transmitted();
        var text = Renderer.Text(DepotCopy);

        Assert.Equal(["Satan", "Selçuk Ecza Deposu", "Adres: Bağdat Cad. 1", "Teslim eden depo: Selçuk Ecza Deposu"], From(text, "Satan", 4));
        Assert.Contains("Bu bir ön sipariştir; faturayı depo düzenler.", text);
    }

    [Fact]
    public async Task AC12_without_prices_the_selling_distributor_applies_them_not_the_depot()
    {
        var input = Input(AddAccount("Kadıköy Depo", AddAccount("Ana Distribütör")), lines: Line("GLU", 40, (20, 3)));
        var pending = await Pending(PreOrderWorld.RepKg, input);

        Assert.Contains("Yalnız adet — fiyatı satan distribütör uygular.", Render(W.Stored(pending.Id), DepotCopy, "tr"));
    }

    // ── AC-13: the recipient's language and clock ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC13_each_copy_and_its_mails_speak_the_language_of_their_own_recipient_s_country_on_its_clock()
    {
        RepWorksIn("RU");
        RepWorksIn("AE");
        var depot = AddAccount("Северный склад", AddAccount("Fransız Distribütör", country: "FR"), "ru"); // stored in lower case: a country too
        var pharmacy = AddAccount("Deneme Eczanesi", country: "AE", type: "pharmacy");
        var order = await Transmitted(Input(depot, pharmacy));

        var (ru, ar) = (Renderer.Calls.Single(c => c.Copy == DepotCopy), Renderer.Calls.Single(c => c.Copy == PharmacyCopy));
        Assert.Equal(("ru", "Europe/Moscow", TimeSpan.FromHours(3)), (ru.Language, ru.TimeZone, ru.SignedAt!.Value.Offset));
        Assert.Equal(("ar", "Asia/Dubai", TimeSpan.FromHours(4)), (ar.Language, ar.TimeZone, ar.SignedAt!.Value.Offset));
        Assert.Equal("Предзаказ — экземпляр склада отгрузки", Renderer.Text(DepotCopy)[0]);                  // the distributor is the seller, not the one this copy is for
        Assert.Equal(["Pre-order — pharmacy copy", EnglishOnly], Renderer.Text(PharmacyCopy).Take(2));        // AC-20: Arabic is written, not printed
        Assert.DoesNotContain(EnglishOnly, Renderer.Text(DepotCopy));
        Assert.Equal(("ru", "ar"), (Mail(PreOrderNotificationEvents.TransmittedDepot).To.Single().Locale, Mail(PreOrderNotificationEvents.PharmacyCopy).To.Single().Locale));

        // the preview is the same document
        Renderer.Calls.Clear();
        Ok(await W.Send(new GetPreOrderDocumentQuery(order.Id, PharmacyCopy), PreOrderWorld.Rep));
        Assert.Equal(("ar", "Asia/Dubai"), (Renderer.Calls.Single().Language, Renderer.Calls.Single().TimeZone));

        Platform.Requests.Clear();
        Ok(await W.Send(new CancelPreOrderCommand(order.Id, new PreOrderCancelInput("Deneme")), PreOrderWorld.Rep));
        Assert.Equal([null, "ru", "ar"], Platform.Requests.Select(r => r.To.Single().Locale));                 // the rep's own, the depot's, the pharmacy's
    }

    [Fact]
    public async Task AC13_the_order_date_is_the_day_on_the_recipient_s_clock()
    {
        W.Clock.Now = new DateTimeOffset(2026, 10, 21, 21, 30, 0, TimeSpan.Zero);
        var order = await Transmitted(change: o => o.Pharmacy.CountryCode = "FR");                              // 00:30 in Istanbul, 23:30 in Paris

        Assert.Equal(new DateOnly(2026, 10, 22), Renderer.Calls.Single(c => c.Copy == DepotCopy).OrderDate);
        Assert.Equal(new DateOnly(2026, 10, 21), Renderer.Calls.Single(c => c.Copy == PharmacyCopy).OrderDate);
        Assert.Equal(PreOrderStatuses.Transmitted, order.Status);
    }

    [Theory]
    [InlineData(null, null, "en", "UTC")]
    [InlineData(null, "fr", "fr", "UTC")]
    [InlineData("AZE", "fr", "fr", "UTC")]
    [InlineData("Az", "fr", "fr", "UTC")]                                   // the one measure of an account's country (§4.3)
    [InlineData("RO", "fr", "fr", "Europe/Bucharest")]                      // known, but none of the seven languages
    [InlineData("RO", " TR ", "tr", "Europe/Bucharest")]
    [InlineData("RO", "de", "en", "Europe/Bucharest")]                      // a setting that is none of the seven either
    public async Task AC13_with_no_language_for_the_country_the_document_and_the_mail_use_the_one_fallback(string? country, string? setting, string language, string zone)
    {
        _fallback = setting;
        await Transmitted(change: o => (o.Depot!.CountryCode, o.Pharmacy.CountryCode) = (country, country));

        Assert.Equal(2, Renderer.Calls.Count);
        Assert.All(Renderer.Calls, c => Assert.Equal((language, zone), (c.Language, c.TimeZone)));
        Assert.Equal(2, ExternalMails().Count);
        Assert.All(ExternalMails(), m => Assert.Equal(language, m.To.Single().Locale));
    }

    // ── AC-4: an order from before FU02 ──────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("TR", "tr", "tr", "Europe/Istanbul")]
    [InlineData("RO", "fr", null, "Europe/Bucharest")]                      // the mail has no language of its own: the tenant's
    public async Task AC4_an_order_without_a_distributor_keeps_our_letterhead_and_our_company_s_language_and_clock(string company, string language, string? locale, string zone)
    {
        _fallback = "fr";
        await Transmitted(change: o => (o.Distributor, o.CountryCode, o.Depot!.CountryCode, o.Pharmacy.CountryCode) = (null, company, "RU", "AE"));

        Assert.All(Renderer.Calls, c => Assert.Equal((language, zone, null), (c.Language, c.TimeZone, c.Distributor)));
        Assert.All(ExternalMails(), m => Assert.Equal(locale, m.To.Single().Locale));
        foreach (var copy in PreOrderDocumentCopies.All)
        {
            var text = Renderer.Text(copy);
            Assert.Equal("Grand Medical TR", text[1]);
            Assert.DoesNotContain(text, t => t is "Satan" or "Tedarikçi" or "Vendeur" or "Fournisseur");
        }
    }

    // ── AC-14: the rep's name ────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(false)]
    [InlineData(true)]                                                      // the rule holds for an order from before FU02 too
    public async Task AC14_the_rep_is_named_to_the_depot_only(bool old)
    {
        var order = await Transmitted(change: o => o.Distributor = old ? null : o.Distributor);

        Assert.Contains("Temsilci: " + RepName, Renderer.Text(DepotCopy));
        Assert.DoesNotContain(Renderer.Text(PharmacyCopy), t => t.Contains(RepName, StringComparison.Ordinal) || t.StartsWith("Temsilci", StringComparison.Ordinal));
        Assert.Equal(RepName, Mail(PreOrderNotificationEvents.TransmittedDepot).Variables["repName"]);
        AssertNoRep(Mail(PreOrderNotificationEvents.PharmacyCopy));

        // the cancellation is unchanged: it names nobody; an answer still goes to the rep (Y-7)
        Platform.Requests.Clear();
        Ok(await W.Send(new CancelPreOrderCommand(order.Id, new PreOrderCancelInput("Deneme")), PreOrderWorld.Rep));
        Assert.Equal(2, ExternalMails().Count);
        Assert.All(ExternalMails(), AssertNoRep);
        Assert.All(Platform.Requests, r => Assert.Equal(PreOrderWorld.Rep.ToString("D"), r.ReplyToUserId));
    }

    private static void AssertNoRep(PlatformNotificationRequest mail)
    {
        Assert.DoesNotContain("repName", mail.Variables.Keys);
        Assert.DoesNotContain(mail.Variables.Values, v => v.Contains(RepName, StringComparison.Ordinal));
    }

    /// <summary>An order whose copies were written before DL-4 and whose depot mail failed.</summary>
    private async Task<(PreOrder Order, Guid Depot, Guid Pharmacy)> FailedBeforeDl4()
    {
        Platform.FailEvent = PreOrderNotificationEvents.TransmittedDepot;
        var id = (await Approved()).Id;
        W.Orders.Store.Single(o => o.Id == id).Transmission!.PharmacyCopyFormat = null;
        Platform.FailEvent = null;
        Renderer.Reset();
        W.Clock.Now += TimeSpan.FromMinutes(5);
        var order = W.Stored(id);
        return (order, order.Transmission!.DepotDocumentRef!.Value, order.Transmission.PharmacyCopyRef!.Value);
    }

    [Fact]
    public async Task AC14_a_pharmacy_copy_from_before_is_written_again_without_the_name_the_depot_copy_and_the_old_file_stay()
    {
        var (order, depot, pharmacy) = await FailedBeforeDl4();
        var written = Store.Written.Count;

        Assert.True(Ok(await W.Send(new RunPreOrderTransmissionRetryCommand(order.Id))));

        var sent = W.Stored(order.Id).Transmission!;
        Assert.Equal(PharmacyCopy, Assert.Single(Renderer.Calls).Copy);
        Assert.Null(Renderer.Calls.Single().RepName);
        Assert.Equal(written + 1, Store.Written.Count);
        Assert.Contains(Store.Written, w => w.Ref == pharmacy);
        Assert.Equal(depot, sent.DepotDocumentRef);
        Assert.NotEqual(pharmacy, sent.PharmacyCopyRef);
        Assert.Equal(PreOrderPharmacyCopyFormats.WithoutRepName, sent.PharmacyCopyFormat);
        var mail = Platform.Requests.Last(r => r.EventCode == PreOrderNotificationEvents.PharmacyCopy);
        Assert.Equal(sent.PharmacyCopyRef, mail.Attachments!.Single().DocumentRef);
        Assert.Equal(depot, Platform.Requests.Last(r => r.EventCode == PreOrderNotificationEvents.TransmittedDepot).Attachments!.Single().DocumentRef);
    }

    [Fact]
    public async Task AC14_while_the_old_pharmacy_copy_cannot_be_written_again_it_is_not_mailed_and_the_next_attempt_tries_again()
    {
        var (order, depot, pharmacy) = await FailedBeforeDl4();
        Platform.Requests.Clear();
        Store.FailWrites = 1;

        Ok(await W.Send(new RunPreOrderTransmissionRetryCommand(order.Id)));
        var failed = W.Stored(order.Id);
        Assert.Equal((PreOrderStatuses.TransmissionFailed, PreOrderDocumentRules.StoreFailed), (failed.Status, failed.Transmission!.Attempts.Last().ReasonCode));
        Assert.Equal((depot, pharmacy, null), (failed.Transmission.DepotDocumentRef, failed.Transmission.PharmacyCopyRef, failed.Transmission.PharmacyCopyFormat));
        Assert.Empty(Platform.Requests);

        W.Clock.Now += TimeSpan.FromMinutes(30);
        Ok(await W.Send(new RunPreOrderTransmissionRetryCommand(order.Id)));
        Assert.NotEqual(pharmacy, W.Stored(order.Id).Transmission!.PharmacyCopyRef);
        Assert.Equal(PreOrderStatuses.Transmitted, W.Stored(order.Id).Status);
    }

    [Fact]
    public async Task The_answer_does_not_carry_the_copy_s_format()
    {
        var order = await Transmitted();
        var dto = Ok(await W.Send(new Diten.CrmService.Application.Features.Commercial.PreOrders.Queries.GetPreOrderByIdQuery(order.Id), PreOrderWorld.Rep));

        Assert.NotNull(order.Transmission!.PharmacyCopyFormat);
        var answer = JsonSerializer.SerializeToElement(dto, new JsonSerializerOptions(JsonSerializerDefaults.Web)).GetProperty("transmission");
        Assert.Equal(["attempts", "lastStatus", "transmittedAt", "depotDocumentRef", "pharmacyCopyRef", "nextAttemptAtTicks"], answer.EnumerateObject().Select(p => p.Name)); // §4.7: a closed table
        Assert.Equal(order.Transmission.PharmacyCopyRef, answer.GetProperty("pharmacyCopyRef").GetGuid());
        Assert.Equal("sent", answer.GetProperty("attempts")[0].GetProperty("status").GetString());
    }

    // ── AC-20: seven languages ───────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC20_every_text_of_the_document_exists_in_the_seven_languages()
    {
        var words = new ResourceManager("Diten.CrmService.Infrastructure.Resources.PreOrderDocument", typeof(PreOrderDocumentRenderer).Assembly);
        Dictionary<string, string?> Of(CultureInfo culture)
            => words.GetResourceSet(culture, createIfNotExists: true, tryParents: false)!.Cast<DictionaryEntry>().ToDictionary(e => (string)e.Key, e => (string?)e.Value);
        var english = Of(CultureInfo.InvariantCulture);
        string[] added = ["EnglishOnly", "Buyer", "Supplier", "DeliveringDepot", "DeliveringDepotEmail", "DisclaimerSeller", "QuantityModeSeller", "Title_depot_delivering"];

        Assert.Equal(["ar", "en", "es", "fr", "ru", "tr", "zh"], PreOrderDocumentRules.Languages.Order(StringComparer.Ordinal));
        Assert.Equal(["en", "es", "fr", "ru", "tr"], PreOrderDocumentRenderer.SupportedLanguages.Order(StringComparer.Ordinal)); // the font draws these
        Assert.Subset(english.Keys.ToHashSet(), added.ToHashSet());
        foreach (var language in PreOrderDocumentRules.Languages.Where(l => l != "en"))
        {
            var own = Of(CultureInfo.GetCultureInfo(language));
            Assert.True(english.Keys.Order().SequenceEqual(own.Keys.Order()), $"{language}: {string.Join(", ", english.Keys.Except(own.Keys).Concat(own.Keys.Except(english.Keys)))}");
            Assert.All(own, w => Assert.False(string.IsNullOrWhiteSpace(w.Value), $"{language}: {w.Key}"));
            Assert.All(added, key => Assert.NotEqual(english[key], own[key]));
        }
    }

    [Theory]
    [InlineData("en", "Seller", "Buyer (pharmacy)", "Supplier", "Delivering depot: ", "Pre-order — delivering depot copy")]
    [InlineData("tr", "Satan", "Alıcı (eczane)", "Tedarikçi", "Teslim eden depo: ", "Ön sipariş — teslim eden depo nüshası")]
    [InlineData("fr", "Vendeur", "Acheteur (pharmacie)", "Fournisseur", "Dépôt de livraison: ", "Pré-commande — exemplaire du dépôt de livraison")]
    [InlineData("es", "Vendedor", "Comprador (farmacia)", "Proveedor", "Depósito de entrega: ", "Prepedido — copia del depósito de entrega")]
    [InlineData("zh", "销售方", "购买方（药店）", "供应商", "发货仓库: ", "预订单 — 发货仓库联")]
    [InlineData("ar", "البائع", "المشتري (الصيدلية)", "المورّد", "المستودع المسلِّم: ", "طلب مسبق — نسخة المستودع المسلِّم")]
    [InlineData("ru", "Продавец", "Покупатель (аптека)", "Поставщик", "Склад отгрузки: ", "Предзаказ — экземпляр склада отгрузки")]
    public async Task AC20_the_parties_are_named_in_the_language_of_the_copy(string language, string seller, string buyer, string supplier, string depot, string title)
    {
        var words = new ResourceManager("Diten.CrmService.Infrastructure.Resources.PreOrderDocument", typeof(PreOrderDocumentRenderer).Assembly);
        Assert.Equal([seller, buyer, supplier, depot, title], new[] { "Seller", "Buyer", "Supplier", "DeliveringDepot", "Title_depot_delivering" }
            .Select(key => words.GetString(key, CultureInfo.GetCultureInfo(language)) + (key == "DeliveringDepot" ? ": " : "")));
        if (!PreOrderDocumentRenderer.SupportedLanguages.Contains(language))
        {
            return; // written, not printed: AC20_a_recipient_of_a_language_the_font_cannot_draw…
        }

        var order = W.Stored((await Pending(input: Input(AddAccount("Depo A", AddAccount("Distribütör B"))))).Id);

        foreach (var copy in PreOrderDocumentCopies.All)
        {
            var text = Render(order, copy, language);
            Assert.Equal((seller, "Distribütör B"), (From(text, seller, 2)[0], From(text, seller, 2)[1]));
            Assert.Equal((buyer, "Eczane Şifa"), (From(text, buyer, 2)[0], From(text, buyer, 2)[1]));
            Assert.Equal((supplier, "Grand Medical TR"), (From(text, supplier, 2)[0], From(text, supplier, 2)[1]));
            Assert.Contains(depot + "Depo A", text);
        }

        Assert.Equal(title, Render(order, DepotCopy, language)[0]);
        Assert.NotEqual(title, Render(order, PharmacyCopy, language)[0]);
    }

    [Theory]
    [InlineData("AE", null, "ar", "Asia/Dubai")]
    [InlineData("CN", null, "zh", "Asia/Shanghai")]
    [InlineData("RO", "ar", "ar", "Europe/Bucharest")]                      // the deployment's fallback asks for it
    [InlineData("RO", "zh", "zh", "Europe/Bucharest")]
    public async Task AC20_a_language_the_font_cannot_draw_is_printed_in_english_with_a_note_and_mailed_as_it_is(string country, string? setting, string language, string zone)
    {
        _fallback = setting;
        await Transmitted(Input(AddAccount("Depo A", AddAccount("Distribütör B"))), o => (o.Depot!.CountryCode, o.Pharmacy.CountryCode) = (country, country));

        Assert.Equal(["Pre-order — delivering depot copy", EnglishOnly], Renderer.Text(DepotCopy).Take(2));
        Assert.Equal(["Pre-order — pharmacy copy", EnglishOnly], Renderer.Text(PharmacyCopy).Take(2));
        foreach (var copy in PreOrderDocumentCopies.All)
        {
            var text = Renderer.Text(copy);
            Assert.Single(text, EnglishOnly);
            Assert.Contains("Order date: 21/10/2026", text);                                                     // day first: not to be read as a month
            Assert.Equal(["Seller", "Distribütör B"], From(text, "Seller", 2));
            Assert.Contains("This is a pre-order; the selling distributor issues the invoice.", text);
            Assert.DoesNotContain(text, t => t.Any(c => c is >= '\u0600' and <= '\u06FF' or >= '\u4E00' and <= '\u9FFF'));
        }

        Assert.All(Renderer.Calls, c => Assert.Equal((language, zone), (c.Language, c.TimeZone)));
        Assert.Equal(2, ExternalMails().Count);
        Assert.All(ExternalMails(), m => Assert.Equal(language, m.To.Single().Locale));                          // the mail has no font to miss
    }

    /// <summary>11 December, a day that is also a month: every date and moment of the document is written day first.</summary>
    [Theory]
    [InlineData("en", "11/12/2026")]
    [InlineData("ar", "11/12/2026")]                                                                             // printed in English
    [InlineData("zh", "11/12/2026")]
    [InlineData("fr", "11/12/2026")]
    [InlineData("es", "11/12/2026")]
    [InlineData("tr", "11.12.2026")]
    [InlineData("ru", "11.12.2026")]
    public async Task Every_date_of_the_document_is_day_first(string language, string date)
    {
        var order = W.Stored((await Pending()).Id);
        var day = new DateOnly(2026, 12, 11);
        var at = new DateTimeOffset(2026, 12, 11, 14, 5, 0, TimeSpan.FromHours(3));

        foreach (var copy in PreOrderDocumentCopies.All)
        {
            var text = new PreOrderDocumentRenderer().Render(PreOrderDocumentRules.Build(order, copy, language, null) with
            {
                OrderDate = day, DeliveryDate = day, SignerName = "Ece Eczacı", SignedAt = at, ApprovedBy = "Ali Onaycı", ApprovedAt = at, AutoApproved = false,
                TimeZone = "Europe/Istanbul"
            }).Text;

            Assert.Equal(2, text.Count(t => t.EndsWith(": " + date, StringComparison.Ordinal)));                 // the order's and the delivery's
            Assert.Single(text, t => t.EndsWith($": Ece Eczacı · {date} 14:05 (Europe/Istanbul)", StringComparison.Ordinal));
            Assert.Single(text, t => t.EndsWith($": Ali Onaycı · {date} 14:05 (Europe/Istanbul)", StringComparison.Ordinal));
        }
    }

    [Theory]
    [InlineData("en")]
    [InlineData("tr")]
    [InlineData("fr")]
    [InlineData("es")]
    [InlineData("ru")]
    [InlineData("zh")]
    [InlineData("ar")]
    public async Task AC20_no_copy_in_any_language_draws_an_empty_box(string language)
    {
        var order = W.Stored((await Transmitted(Input(AddAccount("Depo A", AddAccount("Distribütör B"))) with { RequestedDeliveryDate = W.Today.AddDays(3) })).Id);
        var quantities = W.Stored((await Pending(PreOrderWorld.RepKg, Input(lines: Line("GLU", 40, (20, 3))))).Id);

        var words = new ResourceManager("Diten.CrmService.Infrastructure.Resources.PreOrderDocument", typeof(PreOrderDocumentRenderer).Assembly);
        var notes = PreOrderDocumentRules.Languages.Select(l => words.GetString("EnglishOnly", CultureInfo.GetCultureInfo(l))!).ToList();

        foreach (var (o, copy) in new[] { order, quantities }.SelectMany(o => PreOrderDocumentCopies.All.Select(copy => (o, copy))))
        {
            var rendered = new PreOrderDocumentRenderer().Render(PreOrderDocumentRules.Build(o, copy, language, null, 1));
            var (drawn, boxes) = Glyphs(rendered.Pdf);
            Assert.True(drawn >= rendered.Text.Sum(t => t.Count(c => !char.IsWhiteSpace(c))), $"{language}/{copy}: only {drawn} glyphs read");
            Assert.True(boxes == 0, $"{language}/{copy}: {boxes} empty boxes");
            Assert.Equal("", Undrawable(W.Stored(o.Id), rendered.Text));
            Assert.Equal(language is "ar" or "zh" ? [EnglishOnly] : [], rendered.Text.Intersect(notes));
        }
    }

    [Fact]
    public async Task AC20_a_name_in_a_script_the_font_lacks_is_still_boxes_the_known_limit()
    {
        var order = W.Stored((await Pending()).Id);
        order.Pharmacy.Name = "صيدلية";

        Assert.Equal(6, Glyphs(new PreOrderDocumentRenderer().Render(PreOrderDocumentRules.Build(order, PharmacyCopy, "ar", null)).Pdf).Boxes);
        Assert.Equal("ص", Undrawable(order, ["Şifa ص"]));                                                       // so the measures above see one
    }

    // ── AC-27: no way into CRM from outside ──────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC27_no_external_mail_carries_a_link()
    {
        var order = await Transmitted(Input(AddAccount("Kadıköy Depo", AddAccount("Ana Distribütör"))));
        Ok(await W.Send(new CancelPreOrderCommand(order.Id, new PreOrderCancelInput("Deneme")), PreOrderWorld.Rep));

        Assert.Equal(
            [PreOrderNotificationEvents.TransmittedDepot, PreOrderNotificationEvents.PharmacyCopy, PreOrderNotificationEvents.Cancelled, PreOrderNotificationEvents.Cancelled],
            ExternalMails().Select(m => m.EventCode));
        Assert.All(ExternalMails(), m =>
        {
            Assert.Equal("", m.Variables["orderUrl"]);
            Assert.DoesNotContain(m.Variables, v => v.Value.Contains("://", StringComparison.Ordinal) || v.Value.Contains("/Commercial/", StringComparison.Ordinal)
                                                    || v.Value.Contains(order.Id.ToString("D"), StringComparison.OrdinalIgnoreCase));
        });
        Assert.Contains("://", Platform.Requests.Single(r => r.EventCode == PreOrderNotificationEvents.Cancelled && r.To.Any(t => t.UserId is not null)).Variables["orderUrl"]);
    }
}
