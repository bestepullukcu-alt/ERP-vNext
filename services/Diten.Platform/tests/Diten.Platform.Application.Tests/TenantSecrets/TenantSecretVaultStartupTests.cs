using Diten.Platform.API.Configuration;
using Diten.Platform.API.Security;
using Diten.Platform.Infrastructure.Services.TenantSecrets;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Xunit;

namespace Diten.Platform.Application.Tests.TenantSecrets;

/// <summary>MOD-0012-FU01 AC-1 — the vault's own KEK validator, rule by rule; a failure names the key and the rule, never the value.</summary>
public sealed class TenantSecretVaultOptionsValidatorTests
{
    private static readonly string Good = TenantSecretHttpHost.TestOnlyKekA;
    private static readonly string Other = TenantSecretHttpHost.TestOnlyKekB;

    private static ValidateOptionsResult Validate(TenantSecretVaultOptions options) =>
        new TenantSecretVaultOptionsValidator().Validate(null, options);

    private static TenantSecretVaultOptions Options(string? id = "kek-1", string? current = null, bool consumers = true,
        params (string Id, string? Value)[] previous) => new()
        {
            CurrentId = id,
            Current = current ?? Good,
            ConsumersConfigured = consumers,
            Previous = previous.Select(p => new TenantSecretVaultPreviousKek { Id = p.Id, Value = p.Value }).ToList()
        };

    [Fact]
    public void A_valid_current_key_with_a_distinct_previous_key_passes()
    {
        Assert.True(Validate(Options()).Succeeded);
        Assert.True(Validate(Options(previous: ("kek-0", Other))).Succeeded);
    }

    [Fact]
    public void No_key_at_all_passes_only_while_no_consumer_is_configured()
    {
        var none = new TenantSecretVaultOptions { ConsumersConfigured = false };
        var needed = new TenantSecretVaultOptions { ConsumersConfigured = true };

        Assert.True(Validate(none).Succeeded);
        var failure = Validate(needed);
        Assert.True(failure.Failed);
        Assert.Contains(TenantSecretVaultOptions.CurrentKey, failure.FailureMessage);
    }

    public static TheoryData<string, TenantSecretVaultOptions, string, string> Invalid() => new()
    {
        { "current missing", new TenantSecretVaultOptions { CurrentId = "kek-1", ConsumersConfigured = true }, TenantSecretVaultOptions.CurrentKey, "required" },
        { "current empty", new TenantSecretVaultOptions { CurrentId = "kek-1", Current = "", ConsumersConfigured = true }, TenantSecretVaultOptions.CurrentKey, "required" },
        { "current not base64", Options(current: "this is *not* base64 at all !!"), TenantSecretVaultOptions.CurrentKey, "base64" },
        { "current 31 bytes", Options(current: Convert.ToBase64String(new byte[31].Select((_, i) => (byte)(i + 1)).ToArray())), TenantSecretVaultOptions.CurrentKey, "32 bytes" },
        { "current 33 bytes", Options(current: Convert.ToBase64String(new byte[33].Select((_, i) => (byte)(i + 1)).ToArray())), TenantSecretVaultOptions.CurrentKey, "32 bytes" },
        { "current placeholder", Options(current: "change-me"), TenantSecretVaultOptions.CurrentKey, "placeholder" },
        { "current placeholder, other case", Options(current: "Change-Me-In-Production"), TenantSecretVaultOptions.CurrentKey, "placeholder" },
        { "current zero bytes", Options(current: Convert.ToBase64String(new byte[32])), TenantSecretVaultOptions.CurrentKey, "zero" },
        { "current id missing", Options(id: null), TenantSecretVaultOptions.CurrentIdKey, "[a-z0-9-]" },
        { "current id upper case", Options(id: "KEK-1"), TenantSecretVaultOptions.CurrentIdKey, "[a-z0-9-]" },
        { "current id underscore", Options(id: "kek_1"), TenantSecretVaultOptions.CurrentIdKey, "[a-z0-9-]" },
        { "current id 33 chars", Options(id: new string('a', 33)), TenantSecretVaultOptions.CurrentIdKey, "[a-z0-9-]" },
        { "previous id repeated", Options(previous: [("kek-0", Other), ("kek-0", TenantSecretHttpHost.TestOnlyKek(13))]), TenantSecretVaultOptions.PreviousPrefix, "unique" },
        { "previous id equals current id", Options(previous: ("kek-1", Other)), TenantSecretVaultOptions.PreviousPrefix, "unique" },
        { "previous bytes equal current", Options(previous: ("kek-0", Good)), TenantSecretVaultOptions.PreviousPrefix, "differ" },
        { "previous not 32 bytes", Options(previous: ("kek-0", Convert.ToBase64String(new byte[16].Select((_, i) => (byte)(i + 1)).ToArray()))), TenantSecretVaultOptions.PreviousPrefix, "32 bytes" },
        { "previous empty", Options(previous: ("kek-0", "")), TenantSecretVaultOptions.PreviousPrefix, "required" },
        { "previous id bad", Options(previous: ("KEK 0", Other)), TenantSecretVaultOptions.PreviousPrefix, "[a-z0-9-]" }
    };

    [Theory]
    [MemberData(nameof(Invalid))]
    public void An_invalid_key_configuration_fails_naming_the_key_and_the_rule_never_the_value(
        string caseName, TenantSecretVaultOptions options, string key, string rule)
    {
        var result = Validate(options);

        Assert.True(result.Failed, caseName);
        Assert.Contains(key, result.FailureMessage);
        Assert.Contains(rule, result.FailureMessage);
        foreach (var value in new[] { options.Current }.Concat(options.Previous.Select(p => p.Value)).Where(v => v is { Length: > 8 }))
        {
            Assert.DoesNotContain(value!, result.FailureMessage);
        }
    }

    [Fact]
    public void The_consumer_section_name_the_validator_watches_is_the_API_options_section()
    {
        Assert.Equal(
            TrustedSecretVaultConsumerAuthorizationOptions.SectionName + ":Entries",
            TenantSecretVaultOptions.ConsumerEntriesPath);
    }
}

/// <summary>
/// MOD-0012-FU01 AC-1 / AC-13 — start-up: a host built with the PRODUCTION registrations (<c>AddSecretsProvider</c>,
/// <c>AddTenantSecretVault</c>, <c>AddTrustedSecretVaultConsumer</c>; <c>ValidateOnStart</c>) does not start with an invalid
/// KEK or an invalid consumer list, and starts without a KEK while no consumer is configured (the dev default).
/// </summary>
public sealed class TenantSecretVaultStartupTests
{
    private static async Task<Exception?> StartAsync(TenantSecretHostOptions options)
    {
        using var host = TenantSecretHttpHost.BuildHost(options);
        var failure = await Record.ExceptionAsync(() => host.StartAsync());
        if (failure is null)
        {
            await host.StopAsync();
        }

        return failure;
    }

    public static TheoryData<string, string?, string?, string[]> InvalidKeks() => new()
    {
        { "current missing", "kek-1", null, [] },
        { "current empty", "kek-1", "", [] },
        { "current not base64", "kek-1", "this is *not* base64 at all !!", [] },
        { "current 16 bytes", "kek-1", Convert.ToBase64String(Enumerable.Range(1, 16).Select(i => (byte)i).ToArray()), [] },
        { "current placeholder", "kek-1", "change-me", [] },
        { "current zero bytes", "kek-1", Convert.ToBase64String(new byte[32]), [] },
        { "current id out of form", "KEK_1", TenantSecretHttpHost.TestOnlyKekA, [] },
        { "previous id equals current id", "kek-1", TenantSecretHttpHost.TestOnlyKekA, ["kek-1", TenantSecretHttpHost.TestOnlyKekB] },
        { "previous bytes equal current", "kek-1", TenantSecretHttpHost.TestOnlyKekA, ["kek-0", TenantSecretHttpHost.TestOnlyKekA] }
    };

    [Theory]
    [MemberData(nameof(InvalidKeks))]
    public async Task InvalidKek_StopsPlatform(string caseName, string? currentId, string? current, string[] previous)
    {
        var options = new TenantSecretHostOptions
        {
            KekCurrentId = currentId,
            KekCurrent = current,
            KekPrevious = previous.Length == 2 && previous[0] != currentId
                ? new Dictionary<string, string> { [previous[0]] = previous[1] }
                : []
        };
        if (previous.Length == 2 && previous[0] == currentId)
        {
            // The same id as the current one cannot be a second configuration key of the same name; the validator's own
            // case covers it (TenantSecretVaultOptionsValidatorTests). Here: a previous key whose id differs only in the
            // value position is given through the options post-configuration.
            options = new TenantSecretHostOptions
            {
                KekCurrentId = currentId,
                KekCurrent = current,
                ConfigureServices = services => services.PostConfigure<TenantSecretVaultOptions>(vault =>
                    vault.Previous.Add(new TenantSecretVaultPreviousKek { Id = previous[0], Value = previous[1] }))
            };
        }

        var failure = await StartAsync(options);

        var validation = Assert.IsType<OptionsValidationException>(failure);
        Assert.True(validation.OptionsType == typeof(TenantSecretVaultOptions), caseName);
        Assert.Contains("TenantSecretVault:Kek", validation.Message);
        foreach (var value in new[] { current }.Concat(previous.Skip(1)).Where(v => v is { Length: > 8 }))
        {
            Assert.DoesNotContain(value!, validation.Message);
        }
    }

    [Fact]
    public async Task A_valid_kek_and_the_v1_consumer_start()
    {
        Assert.Null(await StartAsync(new TenantSecretHostOptions()));
        Assert.Null(await StartAsync(new TenantSecretHostOptions
        {
            KekCurrentId = TenantSecretHttpHost.KekIdB,
            KekCurrent = TenantSecretHttpHost.TestOnlyKekB,
            KekPrevious = new Dictionary<string, string> { [TenantSecretHttpHost.KekIdA] = TenantSecretHttpHost.TestOnlyKekA }
        }));
    }

    /// <summary>The dev / dotnet-watch default (WP §2): no consumer entry, no KEK — the Platform still starts.</summary>
    [Fact]
    public async Task Without_a_consumer_the_Platform_starts_without_a_kek()
    {
        Assert.Null(await StartAsync(new TenantSecretHostOptions { KekCurrentId = null, KekCurrent = null, Entries = [] }));
    }

    [Fact]
    public async Task With_a_consumer_a_missing_kek_stops_the_Platform()
    {
        var failure = await StartAsync(new TenantSecretHostOptions { KekCurrentId = null, KekCurrent = null });

        Assert.Equal(typeof(TenantSecretVaultOptions), Assert.IsType<OptionsValidationException>(failure).OptionsType);
    }

    [Fact]
    public async Task An_invalid_consumer_list_stops_the_Platform()
    {
        var entry = TenantSecretHttpHost.DefaultEntry();
        entry.AllowedNames.Add("SftpPassword");

        var failure = await StartAsync(new TenantSecretHostOptions { Entries = [entry] });

        var validation = Assert.IsType<OptionsValidationException>(failure);
        Assert.Equal(typeof(TrustedSecretVaultConsumerAuthorizationOptions), validation.OptionsType);
        Assert.Contains(TrustedSecretVaultConsumerAuthorizationOptionsValidator.ConfigurationError, validation.Message);
    }

    /// <summary>Program.cs and AddInfrastructure make exactly the registrations this host makes (the host cannot build Program.cs twice).</summary>
    [Fact]
    public void The_production_composition_calls_the_same_registrations()
    {
        var root = Path.Combine(RepoPaths.Root(), "services", "Diten.Platform", "src");
        var program = File.ReadAllText(Path.Combine(root, "Diten.Platform.API", "Program.cs"));
        var infrastructure = File.ReadAllText(Path.Combine(root, "Diten.Platform.Infrastructure", "DependencyInjection.cs"));

        Assert.Contains("builder.Services.AddTrustedSecretVaultConsumer(builder.Configuration);", program);
        Assert.Contains("builder.Services.AddTrustedServiceTokenValidation(builder.Configuration);", program);
        Assert.Contains("services.AddTenantSecretVault();", infrastructure);
    }
}

/// <summary>MOD-0012-FU01 AC-13 — the consumer list is fixed in code: configuration that does not match it is refused.</summary>
public sealed class TrustedSecretVaultConsumerAuthorizationOptionsValidatorTests
{
    private static ValidateOptionsResult Validate(params TrustedSecretVaultConsumerEntry[] entries) =>
        new TrustedSecretVaultConsumerAuthorizationOptionsValidator().Validate(
            null, new TrustedSecretVaultConsumerAuthorizationOptions { Entries = [.. entries] });

    private static TrustedSecretVaultConsumerEntry Entry(Action<TrustedSecretVaultConsumerEntry>? edit = null)
    {
        var entry = TenantSecretHttpHost.DefaultEntry();
        edit?.Invoke(entry);
        return entry;
    }

    [Fact]
    public void The_v1_entry_a_subset_of_its_names_and_an_empty_list_pass()
    {
        Assert.True(Validate().Succeeded);
        Assert.True(Validate(Entry()).Succeeded);
        Assert.True(Validate(Entry(e => { e.AllowedNames = ["ApiKey"]; e.VerificationGraceNames = []; })).Succeeded);
    }

    [Fact]
    public void The_v1_set_is_one_consumer_with_three_names()
    {
        var consumer = Assert.Single(TrustedSecretVaultConsumerAuthorizationOptionsValidator.AllowedConsumers);

        Assert.Equal("MOD-0179", consumer.Key);
        Assert.Equal("Diten.Inventory", consumer.Value.ServiceName);
        Assert.Equal(new[] { "ApiKey", "InboundSigningSecret", "OAuthClientSecret" }, consumer.Value.AllowedNames.Order(StringComparer.Ordinal));
        Assert.Equal(new[] { "InboundSigningSecret" }, consumer.Value.VerificationGraceNames);
        Assert.Equal("warehouse.third-party-logistics.channels.configure", consumer.Value.DelegatedPermission);
    }

    public static TheoryData<string, TrustedSecretVaultConsumerEntry[]> Invalid() => new()
    {
        { "unknown module", [Entry(e => e.ConsumerModule = "MOD-9999")] },
        { "a name outside the set (SftpPassword in v1)", [Entry(e => e.AllowedNames.Add("SftpPassword"))] },
        { "a name in another case", [Entry(e => e.AllowedNames = ["apikey"])] },
        { "no names", [Entry(e => { e.AllowedNames = []; e.VerificationGraceNames = []; })] },
        { "a repeated name", [Entry(e => e.AllowedNames = ["ApiKey", "ApiKey"])] },
        { "a second entry for the same module", [Entry(), Entry(e => e.ClientId = Guid.NewGuid())] },
        { "empty client id", [Entry(e => e.ClientId = Guid.Empty)] },
        { "another service name", [Entry(e => e.ServiceName = "Diten.MDM")] },
        { "another legal-entity rule", [Entry(e => e.LegalEntity = "Forbidden")] },
        { "another delegated permission", [Entry(e => e.DelegatedPermission = "warehouse.third-party-logistics.channels.read")] },
        { "a grace name outside the grace set", [Entry(e => e.VerificationGraceNames = ["ApiKey"])] },
        { "a grace name the entry does not allow", [Entry(e => e.AllowedNames = ["ApiKey"])] },
        { "more than sixteen entries", Enumerable.Range(0, 17).Select(_ => Entry(e => e.ClientId = Guid.NewGuid())).ToArray() }
    };

    [Theory]
    [MemberData(nameof(Invalid))]
    public void Configuration_outside_the_code_set_is_refused(string caseName, TrustedSecretVaultConsumerEntry[] entries)
    {
        var result = Validate(entries);

        Assert.True(result.Failed, caseName);
        Assert.Equal(TrustedSecretVaultConsumerAuthorizationOptionsValidator.ConfigurationError, result.FailureMessage);
    }
}
