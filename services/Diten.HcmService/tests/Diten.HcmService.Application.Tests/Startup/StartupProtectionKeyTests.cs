using System.Security.Cryptography;
using System.Text;
using Diten.BuildingBlocks.CentralAudit;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Persistence;
using Diten.HcmService.Persistence.Startup;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests.Startup;

/// <summary>
/// AC-86 — the service does not start with keys that are missing, malformed, shared, or not the ones the records were written
/// with. Every case runs under both environment names, because in Production the keys are read from the process environment.
/// </summary>
[Collection(HcmHostCollection.Name)]
public sealed class StartupProtectionKeyTests(HcmReplicaSetFixture mongo)
{
    private const string EncryptionK1 = EmployeeProtectionSettings.EncryptionKeys + ":k1";
    private const string DigestK1 = EmployeeProtectionSettings.DigestKeys + ":k1";

    public static TheoryData<string> Environments => new() { "Development", "Production" };

    [Theory]
    [MemberData(nameof(Environments))]
    public async Task Without_keys_the_service_does_not_start(string environment)
    {
        foreach (var (missing, named) in new[]
                 {
                     (EncryptionK1, EmployeeProtectionSettings.EncryptionKeys),
                     (DigestK1, EmployeeProtectionSettings.DigestKeys),
                     (EmployeeProtectionSettings.CurrentEncryptionKeyVersion, EmployeeProtectionSettings.CurrentEncryptionKeyVersion),
                     (EmployeeProtectionSettings.CurrentDigestKeyVersion, EmployeeProtectionSettings.CurrentDigestKeyVersion)
                 })
        {
            var settings = HcmTestKeys.Settings();
            settings[missing] = null;
            await AssertRefusedAsync(environment, "hcm_keys_missing", settings, named);
        }
    }

    [Theory]
    [MemberData(nameof(Environments))]
    public async Task A_key_that_is_not_32_bytes_is_refused(string environment)
    {
        foreach (var value in new[] { Convert.ToBase64String(RandomNumberGenerator.GetBytes(31)), "this-is-not-base64!" })
        {
            var settings = HcmTestKeys.Settings();
            settings[EncryptionK1] = value;
            await AssertRefusedAsync(environment, "hcm_keys_length", settings, EncryptionK1);
        }
    }

    [Theory]
    [MemberData(nameof(Environments))]
    public async Task The_same_bytes_in_two_places_are_refused(string environment)
    {
        var settings = HcmTestKeys.Settings();
        settings[DigestK1] = settings[EncryptionK1];

        await AssertRefusedAsync(environment, "hcm_keys_shared", settings, DigestK1);
    }

    [Theory]
    [MemberData(nameof(Environments))]
    public async Task A_version_that_records_use_but_the_settings_lack_is_refused(string environment)
    {
        var database = $"hcm_keys_early_{environment}";
        var settings = HcmTestKeys.Settings();
        await WriteDraftAsync(environment, database, settings);

        // k1 was taken out too early: the record is still encrypted with it.
        var renewed = HcmTestKeys.Settings();
        renewed[$"{EmployeeProtectionSettings.EncryptionKeys}:k2"] = renewed[EncryptionK1];
        renewed[EncryptionK1] = null;
        renewed[EmployeeProtectionSettings.CurrentEncryptionKeyVersion] = "k2";
        renewed[DigestK1] = settings[DigestK1];

        await AssertRefusedAsync(environment, database, renewed, EncryptionK1);
    }

    [Theory]
    [MemberData(nameof(Environments))]
    public async Task Other_bytes_under_a_known_version_are_refused(string environment)
    {
        var database = $"hcm_keys_other_{environment}";
        var settings = HcmTestKeys.Settings();
        await StartAsync(environment, database, settings);

        foreach (var key in new[] { EncryptionK1, DigestK1 })
        {
            var changed = new Dictionary<string, string?>(settings) { [key] = HcmTestKeys.Random() };
            await AssertRefusedAsync(environment, database, changed, key);
        }

        await StartAsync(environment, database, settings);
    }

    [Theory]
    [MemberData(nameof(Environments))]
    public async Task Records_whose_key_was_never_recorded_are_refused(string environment)
    {
        var database = $"hcm_keys_unrecorded_{environment}";
        var settings = HcmTestKeys.Settings();
        await WriteDraftAsync(environment, database, settings);
        await Checks(database).DeleteManyAsync(FilterDefinition<EmployeeProtectionKeyCheck>.Empty);

        await AssertRefusedAsync(environment, database, settings, EncryptionK1);
        Assert.Equal(0, await Checks(database).CountDocumentsAsync(FilterDefinition<EmployeeProtectionKeyCheck>.Empty));
    }

    [Theory]
    [MemberData(nameof(Environments))]
    public async Task With_usable_keys_it_starts_and_records_each_kind_once(string environment)
    {
        var database = $"hcm_keys_good_{environment}";
        var settings = HcmTestKeys.Settings();
        await StartAsync(environment, database, settings);

        var checks = await Checks(database).Find(FilterDefinition<EmployeeProtectionKeyCheck>.Empty).ToListAsync();
        Assert.Equal(2, checks.Count);
        Assert.Equal(
            [EmployeeProtectionKeyKind.Encryption, EmployeeProtectionKeyKind.Digest],
            checks.Select(check => check.KeyKind).Order());
        Assert.All(checks, check => Assert.Equal("k1", check.KeyVersion));
        Assert.NotEqual(checks[0].CheckDigest, checks[1].CheckDigest);

    }

    /// <summary>
    /// After records were written with them, the keys are in no collection and in no settings file: not as bytes, not in base64
    /// and not in hexadecimal digits.
    /// </summary>
    [Theory]
    [MemberData(nameof(Environments))]
    public async Task No_collection_and_no_settings_file_holds_a_key(string environment)
    {
        var database = $"hcm_keys_nowhere_{environment}";
        var settings = HcmTestKeys.Settings();
        await WriteDraftAsync(environment, database, settings);

        var places = new List<(string Name, byte[] Content)>();
        var stored = mongo.Client.GetDatabase(database);
        foreach (var name in await (await stored.ListCollectionNamesAsync()).ToListAsync())
        {
            var documents = await stored.GetCollection<RawBsonDocument>(name).Find(new BsonDocument()).ToListAsync();
            places.AddRange(documents.Select(document => (name, document.ToBson())));
        }

        Assert.All(
            new[] { HcmCollections.DraftSessions, HcmCollections.ChangeHistory, HcmCollections.ProtectionKeys, CentralAuditOutboxRecord.CollectionName },
            name => Assert.Contains(places, place => place.Name == name));
        var files = SettingsFiles();
        Assert.NotEmpty(files);
        places.AddRange(files.Select(file => (file, File.ReadAllBytes(file))));

        foreach (var setting in new[] { EncryptionK1, DigestK1 })
        {
            foreach (var (form, text) in FormsOf(settings[setting]!))
            {
                Assert.All(places, place => Assert.True(place.Content.AsSpan().IndexOf(text) < 0, $"{place.Name} holds {setting} as {form}"));
            }
        }
    }

    /// <summary>Two copies of the service start at the same moment on a new database; the unique index lets one record win.</summary>
    [Fact]
    public async Task Two_copies_that_start_together_record_each_key_once()
    {
        const string database = "hcm_keys_two_copies";
        var keys = Keys(HcmTestKeys.Settings());

        await Task.WhenAll(Enumerable.Range(0, 2).Select(_ => InitializeAsync(database, keys)));

        Assert.Equal(2, await Checks(database).CountDocumentsAsync(FilterDefinition<EmployeeProtectionKeyCheck>.Empty));
        await Assert.ThrowsAsync<HcmStartupException>(() => InitializeAsync(database, Keys(HcmTestKeys.Settings())));
    }

    /// <summary>
    /// An index of the test refuses the second check as a duplicate, and no check of that kind is there to compare with. The
    /// service must not take its own key for the recorded one.
    /// </summary>
    [Fact]
    public async Task A_check_that_can_neither_be_written_nor_read_is_refused()
    {
        const string database = "hcm_keys_unreadable_check";
        await mongo.Client.GetDatabase(database).GetCollection<BsonDocument>(HcmCollections.ProtectionKeys).Indexes.CreateOneAsync(
            new CreateIndexModel<BsonDocument>(new BsonDocument("OnlyOne", 1), new CreateIndexOptions { Unique = true }));

        var refusal = await Assert.ThrowsAsync<HcmStartupException>(() => InitializeAsync(database, Keys(HcmTestKeys.Settings())));

        Assert.Contains(DigestK1, refusal.Message, StringComparison.Ordinal);
        Assert.Equal(1, await Checks(database).CountDocumentsAsync(FilterDefinition<EmployeeProtectionKeyCheck>.Empty));
    }

    /// <summary>This server has only a primary, so a read that asks for a secondary finds no server.</summary>
    [Fact]
    public async Task The_checks_and_the_versions_in_use_are_read_from_the_primary_whatever_the_settings_say()
    {
        const string database = "hcm_keys_primary";
        var keys = Keys(HcmTestKeys.Settings());
        await InitializeAsync(database, keys);

        var settings = MongoClientSettings.FromConnectionString(mongo.ConnectionString);
        settings.DirectConnection = false;
        settings.ReplicaSetName = "rshcm";
        settings.ReadPreference = ReadPreference.Secondary;
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(2);
        var elsewhere = new MongoClient(settings).GetDatabase(database);

        await new ProtectionKeyChecker(elsewhere, new ProtectedDataInspector(elsewhere)).CheckAsync(keys.Keys, CancellationToken.None);
    }

    [Fact]
    public async Task Two_copies_with_different_keys_do_not_both_start()
    {
        const string database = "hcm_keys_two_different";
        var starts = await Task.WhenAll(Enumerable.Range(0, 2).Select(async _ =>
        {
            var error = await Record.ExceptionAsync(() => InitializeAsync(database, Keys(HcmTestKeys.Settings())));
            return error is null || error is HcmStartupException ? error : throw error;
        }));

        Assert.Contains(starts, error => error is HcmStartupException);
    }

    /// <summary>No key, and none of the five settings, is in a settings file of the service.</summary>
    [Fact]
    public void Settings_files_hold_no_protection_setting()
    {
        var files = SettingsFiles();

        Assert.NotEmpty(files);
        Assert.All(files, file => Assert.DoesNotContain("EmployeeProtection", File.ReadAllText(file), StringComparison.OrdinalIgnoreCase));
    }

    private async Task AssertRefusedAsync(string environment, string database, Dictionary<string, string?> settings, string named)
    {
        await using var service = Service(environment, database, settings);

        Assert.IsType<HcmStartupException>(service.StartError());

        Assert.Contains(service.Logs.Entries, entry => entry.Level == LogLevel.Critical && entry.Message.Contains(named, StringComparison.Ordinal));
        foreach (var (setting, value) in settings)
        {
            if (value is not null && setting != EmployeeProtectionSettings.CurrentEncryptionKeyVersion && setting != EmployeeProtectionSettings.CurrentDigestKeyVersion)
            {
                Assert.DoesNotContain(value, service.Logs.Text, StringComparison.Ordinal);
            }
        }
    }

    private async Task StartAsync(string environment, string database, Dictionary<string, string?> settings)
    {
        await using var service = Service(environment, database, settings);
        Assert.Null(service.StartError());
    }

    private async Task WriteDraftAsync(string environment, string database, Dictionary<string, string?> settings)
    {
        await using var service = Service(environment, database, settings);
        var caller = service.Caller(Guid.NewGuid(), null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);
        var (id, etag) = await caller.OpenAsync();
        var saved = await caller.PatchAsync(id, etag, new { idempotencyKey = "p", dateOfBirth = "1990-03-12" });
        Assert.True(saved.Json.GetProperty("isSuccessful").GetBoolean(), saved.Body);
    }

    private HcmApiFactory Service(string environment, string database, Dictionary<string, string?> settings)
        => new HcmApiFactory(mongo.ConnectionString, database) { HostEnvironment = environment }.With(settings);

    private Task InitializeAsync(string database, IEmployeeProtectionKeyRing ring)
        => HcmDatabase.InitializeAsync(mongo.ConnectionString, database, ring);

    private static HcmTestKeys.FixedKeyRing Keys(Dictionary<string, string?> settings)
        => new(EmployeeProtectionKeys.Create(
            new Dictionary<string, string> { ["k1"] = settings[EncryptionK1]! }, "k1",
            new Dictionary<string, string> { ["k1"] = settings[DigestK1]! }, "k1"));

    private IMongoCollection<EmployeeProtectionKeyCheck> Checks(string database)
        => mongo.Client.GetDatabase(database).GetCollection<EmployeeProtectionKeyCheck>(HcmCollections.ProtectionKeys);

    private static string[] SettingsFiles() => Directory.GetFiles(AppContext.BaseDirectory, "appsettings*.json");

    private static IEnumerable<(string Form, byte[] Text)> FormsOf(string key)
    {
        var bytes = Convert.FromBase64String(key);
        yield return ("bytes", bytes);
        yield return ("base64", Encoding.ASCII.GetBytes(key.TrimEnd('=')));
        yield return ("hexadecimal", Encoding.ASCII.GetBytes(Convert.ToHexString(bytes)));
        yield return ("hexadecimal", Encoding.ASCII.GetBytes(Convert.ToHexString(bytes).ToLowerInvariant()));
    }
}
