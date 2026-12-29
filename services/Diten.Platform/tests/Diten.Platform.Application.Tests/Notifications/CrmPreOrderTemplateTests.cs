using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Diten.Platform.Application.Features.Crm.SelfRegistration;
using Diten.Platform.Application.Features.Meetings.SelfRegistration;
using Diten.Platform.Application.Features.Notifications.Services;
using Diten.Platform.Domain.Entities.Notifications;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Infrastructure.Persistence.Configurations;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Diten.Platform.Application.Tests.Notifications;

/// <summary>
/// WP-VW-W6 W6-BE-c1 — the seven MOD-0168 pre-order e-mails as the platform seeds them, read from the seed's own list: every
/// event in all seven tenant languages; the codes pinned (CRM pins the same strings); the variables exactly the manifest's;
/// the subject = event + order number + pharmacy and never a person; the depot and the pharmacy mails carry no CRM link and
/// say the selling distributor invoices, in the words of the attached document (MOD-0168-FU02 DL-5); the events sync clean and
/// Active.
/// </summary>
public sealed class CrmPreOrderTemplateTests
{
    private static readonly string[] Events = CrmManifestProvider.PreOrderEvents.ToArray();
    private static readonly string[] External = [CrmManifestProvider.PreOrderTransmittedDepotEvent, CrmManifestProvider.PreOrderPharmacyCopyEvent];
    private static readonly Regex Token = new(@"\{\{\s*([A-Za-z][A-Za-z0-9_.]*)\s*\}\}", RegexOptions.Compiled);

    private static IReadOnlyList<NotificationTemplate> Seeded() =>
        NotificationTemplateSeed.CreatePlatformDefaults().Where(t => Events.Contains(t.TemplateKey)).ToList();

    public static IEnumerable<object[]> EveryEventAndLanguage() =>
        Events.SelectMany(e => NotificationTemplateSeed.TenantLocales.Select(l => new object[] { e, l }));

    [Fact]
    public void The_seven_codes_are_pinned_without_a_hyphen_and_pass_the_catalogues_format_rule()
    {
        Assert.Equal(
            new[]
            {
                "commercial.preorder.approvalrequested", "commercial.preorder.autoapproved", "commercial.preorder.changesrequested",
                "commercial.preorder.rejected", "commercial.preorder.transmitteddepot", "commercial.preorder.pharmacycopy",
                "commercial.preorder.cancelled"
            },
            Events);
        Assert.All(Events, code => Assert.True(Diten.Platform.Application.Features.Notifications.NotificationParsing.IsValidTemplateKey(code), code));
    }

    [Theory]
    [MemberData(nameof(EveryEventAndLanguage))]
    public void Each_event_has_a_platform_default_template_in_each_of_the_seven_languages(string eventCode, string locale)
    {
        var template = Assert.Single(Seeded(), t => t.TemplateKey == eventCode && t.Locale == locale);

        Assert.Null(template.TenantId);
        Assert.True(template.IsPlatformDefault);
        Assert.Equal(NotificationTemplateStatus.Active, template.Status);
        Assert.False(string.IsNullOrWhiteSpace(template.Shell!.HeadingTemplate));
        Assert.False(string.IsNullOrWhiteSpace(template.Shell.FootnoteTemplate));
        Assert.Contains("CRM", template.Shell.FootnoteTemplate);
    }

    [Fact]
    public void Exactly_seven_events_times_seven_languages_are_seeded()
        => Assert.Equal(Events.Length * NotificationTemplateSeed.TenantLocales.Length, Seeded().Count);

    [Fact]
    public void The_templates_variables_are_the_manifests_and_every_required_one_is_rendered()
    {
        var manifest = new CrmManifestProvider().GetManifest().NotificationEvents!.ToDictionary(e => e.EventCode);

        foreach (var template in Seeded())
        {
            var declared = manifest[template.TemplateKey];
            var required = declared.RequiredVariables!.Select(v => v.Name).ToList();
            var allowed = required.Concat(declared.OptionalVariables!.Select(v => v.Name)).ToHashSet(StringComparer.Ordinal);

            Assert.Equal(required, template.Variables.Where(v => v.IsRequired).Select(v => v.Name));
            var used = Tokens(template).ToHashSet(StringComparer.Ordinal);
            if (template.Shell!.ActionUrlVariable is { } action)
            {
                used.Add(action);
            }

            Assert.All(required, name => Assert.True(used.Contains(name), $"{template.TemplateKey}/{template.Locale}: {name} is never rendered."));
            Assert.All(used, name => Assert.True(allowed.Contains(name), $"{template.TemplateKey}/{template.Locale}: {{{{{name}}}}} is not declared by the event."));
        }
    }

    [Fact]
    public void The_subject_is_the_event_the_order_number_and_the_pharmacy_never_a_persons_name()
    {
        foreach (var template in Seeded())
        {
            var subjectTokens = Token.Matches(template.SubjectTemplate).Select(m => m.Groups[1].Value).ToList();
            Assert.Contains("orderCode", subjectTokens);
            Assert.Contains("pharmacyName", subjectTokens);
            Assert.DoesNotContain("repName", subjectTokens);
            Assert.DoesNotContain("sellerName", subjectTokens);
        }
    }

    [Fact]
    public void The_depot_and_the_pharmacy_mails_carry_no_crm_link_and_say_the_distributor_invoices()
    {
        foreach (var template in Seeded().Where(t => External.Contains(t.TemplateKey)))
        {
            Assert.Null(template.Shell!.ActionUrlVariable);
            Assert.DoesNotContain("orderUrl", template.BodyTextTemplate);
            Assert.DoesNotContain("approvalUrl", template.BodyTextTemplate);
            Assert.Contains("{{sellerName}}", template.Shell.FootnoteTemplate);
        }

        var tr = Seeded().Single(t => t.TemplateKey == CrmManifestProvider.PreOrderTransmittedDepotEvent && t.Locale == "tr");
        Assert.Contains("faturayı satan distribütör düzenler", tr.Shell!.FootnoteTemplate);
        // The cancellation reaches the depot too (after a transmission): its plain-text part writes no CRM link either.
        Assert.All(Seeded().Where(t => t.TemplateKey == CrmManifestProvider.PreOrderCancelledEvent),
            t => Assert.DoesNotContain("{{orderUrl}}", t.BodyTextTemplate));
    }

    [Fact]
    public void No_mail_shows_a_discount_percentage()
    {
        // The effective discount is internal (DESIGN-GAP §3): no template has a slot for it.
        Assert.All(Seeded(), t => Assert.DoesNotContain(Tokens(t), name => name.Contains("discount", StringComparison.OrdinalIgnoreCase)));
    }

    [Theory]
    [MemberData(nameof(EveryEventAndLanguage))]
    public void Every_language_is_its_own_text_not_the_english_one(string eventCode, string locale)
    {
        if (locale == "en")
        {
            return;
        }

        var english = Seeded().Single(t => t.TemplateKey == eventCode && t.Locale == "en");
        var own = Seeded().Single(t => t.TemplateKey == eventCode && t.Locale == locale);

        Assert.NotEqual(english.SubjectTemplate, own.SubjectTemplate);
        Assert.NotEqual(english.Shell!.HeadingTemplate, own.Shell!.HeadingTemplate);
        Assert.NotEqual(english.Shell.FootnoteTemplate, own.Shell.FootnoteTemplate);
        Assert.Equal(english.Shell.InfoRows.Select(r => r.ValueTemplate), own.Shell.InfoRows.Select(r => r.ValueTemplate));
    }

    [Fact]
    public void A_seeded_template_renders_with_every_token_replaced_and_an_empty_delivery_date_leaves_its_subject_part_out()
    {
        var renderer = new EmailTemplateRenderer();
        var variables = new Dictionary<string, object?>
        {
            ["orderCode"] = "MG-ORD-000123", ["pharmacyName"] = "Merkez Eczanesi", ["repName"] = "Ayşe Demir", ["depotName"] = "Selçuk Ecza",
            ["deliveryDate"] = "", ["lineCount"] = "3", ["totalText"] = "1250.00 TRY", ["orderUrl"] = "https://crm.test/Commercial/PreOrders/Details/1",
            ["approvalUrl"] = "https://crm.test/Commercial/PreOrders/ApprovalLink?token=t", ["expiresAt"] = "2026-10-23", ["reason"] = "MF too high",
            ["note"] = "Kapıya bırakın", ["sellerName"] = "Grand Medical"
        };

        foreach (var template in Seeded())
        {
            var rendered = renderer.Render(template, variables);

            Assert.True(rendered.IsSuccessful, $"{template.TemplateKey}/{template.Locale}: {string.Join(", ", rendered.Errors)}");
            Assert.Contains("MG-ORD-000123", rendered.Data!.Subject);
            Assert.DoesNotContain("{{", rendered.Data.Subject + rendered.Data.BodyHtml + rendered.Data.BodyText);
            Assert.DoesNotContain("·  ·", rendered.Data.Subject);
            Assert.False(rendered.Data.Subject.TrimEnd().EndsWith('·'), rendered.Data.Subject);
        }
    }

    [Fact]
    public void The_seven_events_sync_from_the_crm_manifest_clean_and_active()
    {
        var catalog = InternalNotificationEventDispatchTests.Catalog.FromManifests(new CrmManifestProvider(), new MeetingManifestProvider());
        Assert.All(Events, code =>
        {
            var definition = catalog.Single(code);
            Assert.Equal(NotificationEventStatus.Active, definition.Status);
            Assert.Equal("CRM", definition.OwnerModuleId);
            Assert.Equal(code, definition.DefaultTemplateKey);
        });
    }

    // ── MOD-0168-FU02 DL-5 (AC-18) — the distributor sells ───────────────────────────────────────────────────────

    /// <summary>The template language has no conditional, so ONE sentence is true for both kinds of order: the seller of the
    /// attached document invoices; an order from before FU02 names none, and its depot does.</summary>
    [Theory]
    [InlineData("en", "This is a pre-order; the selling distributor issues the invoice. If the attached order names no seller, the delivering depot issues it. Sent automatically by CRM on behalf of {{sellerName}}.")]
    [InlineData("tr", "Bu bir ön sipariştir; faturayı satan distribütör düzenler. Ekteki siparişte satan belirtilmemişse faturayı teslim eden depo düzenler. {{sellerName}} adına CRM tarafından otomatik gönderildi.")]
    [InlineData("fr", "Ceci est une pré-commande ; le distributeur vendeur établit la facture. Si la commande jointe n'indique aucun vendeur, la facture est établie par le dépositaire. Envoyé automatiquement par le CRM pour le compte de {{sellerName}}.")]
    [InlineData("es", "Esto es un prepedido; el distribuidor vendedor emite la factura. Si el pedido adjunto no indica ningún vendedor, la emite el depósito de entrega. Enviado automáticamente por el CRM en nombre de {{sellerName}}.")]
    [InlineData("zh", "这是一份预订单；发票由销售方经销商开具。如随附订单未注明销售方，则由发货仓库开具。由 CRM 代表 {{sellerName}} 自动发送。")]
    [InlineData("ar", "هذا طلب مسبق؛ يُصدر الموزّع البائع الفاتورة. إذا لم يُذكر بائع في الطلب المرفق، فيُصدرها المستودع المسلِّم. أُرسلت تلقائيًا من نظام CRM نيابةً عن {{sellerName}}.")]
    [InlineData("ru", "Это предварительный заказ; счёт выставляет дистрибьютор-продавец. Если в приложенном заказе продавец не указан, счёт выставляет склад отгрузки. Отправлено автоматически системой CRM от имени {{sellerName}}.")]
    public void The_external_mails_name_the_distributor_as_the_seller_and_stay_true_for_an_order_without_one(string locale, string footnote)
        => Assert.All(Seeded().Where(t => External.Contains(t.TemplateKey) && t.Locale == locale), t => Assert.Equal(footnote, t.Shell!.FootnoteTemplate));

    [Theory]
    [InlineData("en")]
    [InlineData("tr")]
    [InlineData("fr")]
    [InlineData("es")]
    [InlineData("zh")]
    [InlineData("ar")]
    [InlineData("ru")]
    public void The_mail_says_who_invoices_in_the_very_sentence_of_the_attached_document(string locale)
    {
        var sentence = DocumentWord(locale, "DisclaimerSeller");
        Assert.All(Seeded().Where(t => External.Contains(t.TemplateKey) && t.Locale == locale),
            t => Assert.StartsWith(sentence, t.Shell!.FootnoteTemplate));
    }

    [Theory]
    [InlineData("en", "the depot issues the invoice")]
    [InlineData("tr", "faturayı depo")]
    [InlineData("fr", "le dépositaire établit la facture")]
    [InlineData("es", "el distribuidor emite la factura")]
    [InlineData("zh", "发票由经销商开具")]
    [InlineData("ar", "يُصدر المستودع الفاتورة")]
    [InlineData("ru", "счёт выставляет дистрибьютор(?!-продавец)")]
    public void No_mail_says_any_more_that_the_depot_invoices(string locale, string oldSentence)
        => Assert.All(Seeded().Where(t => t.Locale == locale),
            t => Assert.All(Texts(t), text => Assert.DoesNotMatch(new Regex(oldSentence, RegexOptions.IgnoreCase), text)));

    /// <summary>These three languages called the DEPOT the distributor; now that word is the seller's only.</summary>
    [Theory]
    [InlineData("es", "distribuidor(?! vendedor)", "Depósito")]
    [InlineData("zh", "(?<!销售方)经销商", "仓库")]
    [InlineData("ru", "дистрибьютор(?!-продавец)", "Склад")]
    public void The_word_distributor_is_never_the_depot(string locale, string depotCalledDistributor, string depotLabel)
    {
        var templates = Seeded().Where(t => t.Locale == locale).ToList();

        Assert.All(templates, t => Assert.All(Texts(t), text => Assert.DoesNotMatch(new Regex(depotCalledDistributor, RegexOptions.IgnoreCase), text)));
        Assert.All(templates.SelectMany(t => t.Shell!.InfoRows).Where(r => r.ValueTemplate == "{{depotName}}"), r => Assert.Equal(depotLabel, r.Label));
    }

    [Theory]
    [InlineData("en", "Representative")]
    [InlineData("tr", "Temsilci")]
    [InlineData("fr", "Délégué")]
    [InlineData("es", "Representante")]
    [InlineData("zh", "代表")]
    [InlineData("ar", "المندوب")]
    [InlineData("ru", "Представитель")]
    public void The_depot_is_told_whose_order_it_is_and_a_crm_that_does_not_send_the_name_leaves_no_empty_line(string locale, string label)
    {
        var template = Seeded().Single(t => t.TemplateKey == CrmManifestProvider.PreOrderTransmittedDepotEvent && t.Locale == locale);

        var named = Mail(template, new() { ["repName"] = "Ayşe Demir" });
        Assert.Contains($"{label}: Ayşe Demir", named.BodyText);
        Assert.Contains("Ayşe Demir", named.BodyHtml);

        foreach (var without in new[] { Mail(template, []), Mail(template, new() { ["repName"] = "" }) })
        {
            Assert.DoesNotContain($"{label}:", without.BodyText);
            Assert.DoesNotContain($">{label}<", without.BodyHtml);
            Assert.DoesNotContain("{{", without.Subject + without.BodyHtml + without.BodyText);
        }
    }

    [Fact]
    public void The_pharmacy_mails_never_name_the_representative()
    {
        // K-DS-3: the depot's transmission mail only — the cancellation reaches the pharmacy too.
        string[] toThePharmacy = [CrmManifestProvider.PreOrderPharmacyCopyEvent, CrmManifestProvider.PreOrderCancelledEvent];
        Assert.All(Seeded().Where(t => toThePharmacy.Contains(t.TemplateKey)), t => Assert.DoesNotContain("repName", Tokens(t)));
    }

    /// <summary>What the 1.0.0 seed wrote, measured on the code that wrote it (408050780): a previous seed that differs in one
    /// character recognises no live row, and the new text never reaches it.</summary>
    [Theory]
    [InlineData(CrmManifestProvider.PreOrderApprovalRequestedEvent, "es zh ru", "E02F25721AC0CC35CAB047CA04F166F9D8CEED6F4B21BCF31ADFBE363A1EE26D")]
    [InlineData(CrmManifestProvider.PreOrderAutoApprovedEvent, "es zh ru", "7868DCE65D8FE0814BBBA146E4395DA11632657CCA395B2A047ACAD2FCF30D39")]
    [InlineData(CrmManifestProvider.PreOrderRejectedEvent, "es zh ru", "99366D46638AFD31DFDBE6FCAAB773C17638B8415E0A4888CFA632A9549D96F0")]
    [InlineData(CrmManifestProvider.PreOrderTransmittedDepotEvent, "en tr fr es zh ar ru", "C81C6BD6E0D1C5829AE9612D1CAEBCE31922AE43386A09DC4D19F39B67A4D6DC")]
    [InlineData(CrmManifestProvider.PreOrderPharmacyCopyEvent, "en tr fr es zh ar ru", "E0A11F4977B770D969062908C679B820938A01E63D39A08191AE19F8DB1D0D81")]
    [InlineData(CrmManifestProvider.PreOrderCancelledEvent, "es zh ru", "888F920D2BE236747D597851B6A41654AA198DCA3CC066EC181F7459CFD1DBF0")]
    public void Every_changed_mail_has_an_upgrade_pair_whose_previous_text_is_what_1_0_0_wrote(string eventCode, string locales, string sha256)
    {
        var pairs = NotificationTemplateSeed.SeedUpgrades().Where(p => p.Current.TemplateKey == eventCode).ToList();

        Assert.Equal(locales.Split(' '), pairs.Select(p => p.Current.Locale));
        Assert.Equal(locales.Split(' '), pairs.Select(p => p.Previous.Locale));
        Assert.All(pairs, p => Assert.Equal("1.1.0", p.Current.SemanticVersion));
        Assert.All(pairs, p => Assert.Equal(p.Previous.Variables.Select(v => v.Name), p.Current.Variables.Select(v => v.Name)));
        Assert.Equal(sha256, Fingerprint(pairs.Select(p => p.Previous)));
    }

    [Fact]
    public void A_mail_without_an_upgrade_pair_is_still_the_1_0_0_one()
    {
        var upgraded = NotificationTemplateSeed.SeedUpgrades().Select(p => (p.Current.TemplateKey, p.Current.Locale)).ToHashSet();
        var unchanged = Seeded().Where(t => !upgraded.Contains((t.TemplateKey, t.Locale))).ToList();

        Assert.All(unchanged, t => Assert.Equal("1.0.0", t.SemanticVersion));
        Assert.Equal("3100A45385F560289FDF27C016C5A44F999937BF970EFCB0B47E74762E3A6766", Fingerprint(unchanged));
    }

    private static string Fingerprint(IEnumerable<NotificationTemplate> templates)
    {
        var content = string.Join("\n", templates.Select(t => string.Join("\u001f", new[]
            {
                t.TemplateKey, t.Locale, t.SemanticVersion, t.SubjectTemplate, t.BodyHtmlTemplate, t.BodyTextTemplate,
                string.Join(",", t.Variables.Select(v => $"{v.Name}/{v.Type}/{v.IsRequired}")),
                t.Shell!.HeadingTemplate, t.Shell.ActionLabel, t.Shell.ActionUrlVariable, t.Shell.FootnoteTemplate
            }.Concat(t.Shell.InfoRows.Select(r => $"{r.Label}={r.ValueTemplate}")))));
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(content)));
    }

    /// <summary>The mail as the reader gets it: rendered, then framed by the shell; <paramref name="extra"/> on top of what
    /// every external pre-order mail carries.</summary>
    private static ComposedEmail Mail(NotificationTemplate template, Dictionary<string, object?> extra)
    {
        var variables = new Dictionary<string, object?>(extra)
        {
            ["orderCode"] = "MG-ORD-000123", ["pharmacyName"] = "Merkez Eczanesi", ["depotName"] = "Kuzey Depo", ["deliveryDate"] = "2026-10-23",
            ["lineCount"] = "3", ["totalText"] = "", ["orderUrl"] = "", ["note"] = "", ["sellerName"] = "Örnek İlaç"
        };
        var rendered = new EmailTemplateRenderer().Render(template, variables);
        Assert.True(rendered.IsSuccessful, string.Join(", ", rendered.Errors));
        return new EmailShellComposer(null!, NullLogger<EmailShellComposer>.Instance).Compose(
            TenantEmailIdentity.Platform, template, template.Locale, rendered.Data!.Subject, rendered.Data.BodyHtml, rendered.Data.BodyText, variables);
    }

    /// <summary>One word of the PDF attached to the mail, read from CRM's own resources.</summary>
    private static string DocumentWord(string locale, string key)
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root is not null && !File.Exists(Path.Combine(root.FullName, "AGENTS.md")))
        {
            root = root.Parent;
        }

        Assert.NotNull(root);
        var file = Path.Combine(root!.FullName, "services", "Diten.CrmService", "src", "Diten.CrmService.Infrastructure", "Resources",
            locale == "en" ? "PreOrderDocument.resx" : $"PreOrderDocument.{locale}.resx");
        return XDocument.Load(file).Root!.Elements("data").Single(d => (string?)d.Attribute("name") == key).Element("value")!.Value;
    }

    private static IEnumerable<string> Texts(NotificationTemplate template) =>
        new[] { template.SubjectTemplate, template.BodyHtmlTemplate, template.BodyTextTemplate, template.Shell?.HeadingTemplate, template.Shell?.ActionLabel, template.Shell?.FootnoteTemplate }
            .Concat(template.Shell?.InfoRows.Select(r => r.Label) ?? [])
            .OfType<string>();

    private static IEnumerable<string> Tokens(NotificationTemplate template) =>
        new[] { template.SubjectTemplate, template.BodyHtmlTemplate, template.BodyTextTemplate, template.Shell?.HeadingTemplate, template.Shell?.FootnoteTemplate }
            .Concat(template.Shell?.InfoRows.Select(r => r.ValueTemplate) ?? [])
            .Where(text => text is not null)
            .SelectMany(text => Token.Matches(text!).Select(m => m.Groups[1].Value));
}
