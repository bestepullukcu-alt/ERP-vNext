using System.Security.Cryptography;
using Diten.HcmService.Application.Common.Protection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Diten.HcmService.Application.Tests.TestInfrastructure;

/// <summary>
/// The real <c>Program</c> in process: real middleware, real signed-token check, real pipeline, real repositories.
/// Settings reach the service as command-line arguments, which it reads last; only the environment name has to be a process
/// environment variable, and it is put back as soon as the host is built.
/// </summary>
public sealed class HcmApiFactory : WebApplicationFactory<Program>
{
    private const string EnvironmentVariable = "ASPNETCORE_ENVIRONMENT";

    private readonly Dictionary<string, string?> _settings;
    private readonly List<Action<IServiceCollection>> _services = [];

    public HcmApiFactory(string connectionString, string databaseName)
    {
        SigningKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
        _settings = new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["Mongo:ConnectionString"] = connectionString,
            ["Mongo:DatabaseName"] = databaseName,
            ["JwtSettings:Secret"] = SigningKey
        };
        foreach (var (key, value) in HcmTestKeys.OfThisRun)
        {
            _settings[key] = value;
        }
    }

    /// <summary>A signing key of this host only, new on every run.</summary>
    public string SigningKey { get; }

    public string HostEnvironment { get; init; } = "Testing";

    internal CapturedLogs Logs { get; } = new();

    /// <summary>Starts the service and answers with the error it refused to start with.</summary>
    public Exception? StartError() => Record.Exception(() => CreateClient());

    public HcmApiFactory With(string key, string? value)
    {
        _settings[key] = value;
        return this;
    }

    public HcmApiFactory With(IReadOnlyDictionary<string, string?> settings)
    {
        foreach (var (key, value) in settings)
        {
            _settings[key] = value;
        }

        return this;
    }

    public HcmApiFactory WithServices(Action<IServiceCollection> configure)
    {
        _services.Add(configure);
        return this;
    }

    public HcmCaller Caller(Guid tenantId, Guid? userId = null, params string[] permissions)
        => new(CreateClient(), HcmTestToken.Create(SigningKey, tenantId, userId ?? Guid.NewGuid(), permissions));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        foreach (var (key, value) in _settings.Where(setting => setting.Value is not null && !IsProcessSecret(setting.Key)))
        {
            builder.UseSetting(key, value);
        }

        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<ILoggerProvider>(Logs);
            foreach (var configure in _services)
            {
                configure(services);
            }
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var variables = _settings
            .Where(setting => IsProcessSecret(setting.Key))
            .ToDictionary(setting => setting.Key.Replace(":", "__", StringComparison.Ordinal), setting => setting.Value);
        variables[EnvironmentVariable] = HostEnvironment;

        var previous = variables.Keys.ToDictionary(name => name, Environment.GetEnvironmentVariable);
        try
        {
            foreach (var (name, value) in variables)
            {
                Environment.SetEnvironmentVariable(name, value);
            }

            return base.CreateHost(builder);
        }
        finally
        {
            foreach (var (name, value) in previous)
            {
                Environment.SetEnvironmentVariable(name, value);
            }
        }
    }

    /// <summary>In Production the service reads its keys only from the process environment, so there the test has to use it too.</summary>
    private bool IsProcessSecret(string setting)
        => string.Equals(HostEnvironment, Environments.Production, StringComparison.Ordinal)
           && setting.StartsWith(EmployeeProtectionSettings.Section, StringComparison.Ordinal);
}
