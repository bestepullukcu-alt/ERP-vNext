using Diten.Platform.Application.Features.Crm.SelfRegistration;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Domain.Entities.Notifications;
using Diten.Platform.Infrastructure.Persistence.Configurations;
using Diten.Platform.Infrastructure.Persistence.Schema;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.Notifications;

/// <summary>
/// MOD-0168-FU02 DL-5 (AC-18, S-18) — the pre-order mails a live database already has, against a real MongoDB: an untouched
/// 1.0.0 row gets the distributor's text, a row somebody changed keeps its own. The subject is database-global (platform
/// defaults, TenantId == null), so it gets the harness's fixed-name isolated database (DB-010).
/// </summary>
[Trait("Category", "Mongo")]
public sealed class CrmPreOrderTemplateUpgradeMongoTests : IAsyncLifetime
{
    /// <summary>Two external mails × 7 languages + four internal ones × es, zh, ru.</summary>
    private const int Changed = 26;

    private MongoIntegrationHarness _harness = null!;
    private IMongoCollection<NotificationTemplate> _templates = null!;

    public async Task InitializeAsync()
    {
        _harness = await MongoIntegrationHarness.CreateIsolatedAsync("preorder_mail_seed", SchemaProfile.Notification);
        _templates = _harness.Database.GetCollection<NotificationTemplate>(PlatformCollections.NotificationTemplates);
    }

    public async Task DisposeAsync() => await _harness.DisposeAsync();

    [Fact]
    public async Task Every_untouched_mail_of_a_live_database_gets_the_new_text_once()
    {
        await InsertPreviousAsync();

        var first = await SeedAsync();

        Assert.Equal(Changed, first.Upgraded);
        Assert.Equal(0, first.KeptModified);
        var rows = await RowsAsync();
        Assert.Equal(Changed, rows.Count);
        foreach (var (_, current) in Pairs())
        {
            var row = rows.Single(r => r.TemplateKey == current.TemplateKey && r.Locale == current.Locale);
            Assert.Equal("1.1.0", row.SemanticVersion);
            Assert.Equal(current.BodyHtmlTemplate, row.BodyHtmlTemplate);
            Assert.Equal(current.Shell!.FootnoteTemplate, row.Shell!.FootnoteTemplate);
            Assert.Equal(current.Shell.InfoRows.Select(r => (r.Label, r.ValueTemplate)), row.Shell.InfoRows.Select(r => (r.Label, r.ValueTemplate)));
        }

        var second = await SeedAsync();
        Assert.Equal((0, 0, 0), (second.Inserted, second.Upgraded, second.KeptModified));
    }

    [Fact]
    public async Task A_mail_an_operator_or_a_tenant_changed_keeps_its_own_text()
    {
        await InsertPreviousAsync();
        // The footnote alone (straight in the database: no stamp), and a body through the screen (stamped).
        await _templates.UpdateOneAsync(
            x => x.TemplateKey == CrmManifestProvider.PreOrderTransmittedDepotEvent && x.Locale == "tr" && x.TenantId == null,
            Builders<NotificationTemplate>.Update.Set(x => x.Shell!.FootnoteTemplate, "Kendi dipnotumuz."));
        await _templates.UpdateOneAsync(
            x => x.TemplateKey == CrmManifestProvider.PreOrderPharmacyCopyEvent && x.Locale == "es" && x.TenantId == null,
            Builders<NotificationTemplate>.Update.Set(x => x.BodyHtmlTemplate, "<p>Nuestro propio texto.</p>")
                .Set(x => x.UpdatedAt, DateTimeOffset.UtcNow).Set(x => x.UpdatedBy, "operator"));
        // A tenant's override, word for word the old seed.
        var tenant = Guid.NewGuid();
        var own = Pairs().Single(p => p.Current.TemplateKey == CrmManifestProvider.PreOrderTransmittedDepotEvent && p.Current.Locale == "en").Previous;
        var oldFootnote = own.Shell!.FootnoteTemplate;
        own.TenantId = tenant;
        own.IsPlatformDefault = false;
        await _templates.InsertOneAsync(own);

        var result = await SeedAsync();

        Assert.Equal(Changed - 2, result.Upgraded);
        Assert.Equal(2, result.KeptModified);
        var rows = await RowsAsync();
        Assert.Equal(Changed, rows.Count); // no second row beside a kept one
        var footnote = rows.Single(r => r.TemplateKey == CrmManifestProvider.PreOrderTransmittedDepotEvent && r.Locale == "tr");
        Assert.Equal(("Kendi dipnotumuz.", "1.0.0"), (footnote.Shell!.FootnoteTemplate, footnote.SemanticVersion));
        var body = rows.Single(r => r.TemplateKey == CrmManifestProvider.PreOrderPharmacyCopyEvent && r.Locale == "es");
        Assert.Equal(("<p>Nuestro propio texto.</p>", "1.0.0"), (body.BodyHtmlTemplate, body.SemanticVersion));
        var kept = await _templates.Find(x => x.TenantId == tenant).SingleAsync();
        Assert.Equal((oldFootnote, "1.0.0"), (kept.Shell!.FootnoteTemplate, kept.SemanticVersion));
        Assert.Null(kept.UpdatedAt);
    }

    private static List<(NotificationTemplate Previous, NotificationTemplate Current)> Pairs() =>
        NotificationTemplateSeed.SeedUpgrades().Where(p => CrmManifestProvider.PreOrderEvents.Contains(p.Current.TemplateKey)).ToList();

    private async Task InsertPreviousAsync()
    {
        var previous = Pairs().Select(p => p.Previous).ToList();
        Assert.Equal(Changed, previous.Count);
        await _templates.InsertManyAsync(previous);
    }

    private Task<NotificationTemplateSeedResult> SeedAsync() => NotificationTemplateSeed.EnsureSeededAsync(_harness.Database, log: _ => { });

    /// <summary>The platform defaults of the changed mails.</summary>
    private async Task<List<NotificationTemplate>> RowsAsync()
    {
        var changed = Pairs().Select(p => (p.Current.TemplateKey, p.Current.Locale)).ToHashSet();
        var all = await _templates.Find(x => x.TenantId == null && !x.IsDeleted).ToListAsync();
        return all.Where(r => changed.Contains((r.TemplateKey, r.Locale))).ToList();
    }
}
