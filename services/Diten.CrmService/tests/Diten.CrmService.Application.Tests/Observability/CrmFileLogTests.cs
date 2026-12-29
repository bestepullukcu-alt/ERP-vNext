using System.Net;
using System.Reflection;
using System.Text.Json;
using Diten.CrmService.Api.Observability;
using Diten.CrmService.Application.Tests.Fu01;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Serilog.Events;
using Serilog.Parsing;
using Xunit;

namespace Diten.CrmService.Application.Tests.Observability;

/// <summary>The CRM host had no logging provider at all: an error left no trace. These run the production logger.</summary>
[Collection(nameof(Fu01ApiCollection))]
public sealed class CrmFileLogTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "crm-file-log-" + Guid.NewGuid().ToString("N"));

    [Fact]
    public async Task An_unhandled_error_of_the_real_host_is_in_the_file_with_its_tenant_and_without_personal_data()
    {
        var tenant = Guid.NewGuid();
        var correlation = Guid.NewGuid();
        var text = await RunHostAsync(async factory =>
        {
            factory.Accounts = ThrowingAccounts.Create("E11000 dup key: { AccountName: \"Eczane Gizli\" } for ayse@example.com");
            using var client = factory.CreateClient();
            using var request = new HttpRequestMessage(HttpMethod.Put, "/api/crm/accounts/" + Guid.NewGuid())
            {
                Content = new StringContent(JsonSerializer.Serialize(Fu01ApiFactory.AccountEdit(1)), System.Text.Encoding.UTF8, "application/json")
            };
            request.Headers.Authorization = new("Bearer", factory.Token(tenant, "crm.account.update", "crm.account.read-all"));
            request.Headers.Add("X-Tenant-Id", tenant.ToString());
            request.Headers.Add("X-Correlation-Id", correlation.ToString());
            var response = await client.SendAsync(request);
            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        });

        // the request pipeline and the exception handler each write the error; both carry what support needs
        var errors = Lines(text).Where(l => l.GetProperty("level").GetString() == "Error").ToList();
        Assert.NotEmpty(errors);
        Assert.All(errors, error =>
        {
            Assert.Contains(nameof(ThrowingAccounts), error.GetProperty("exception").GetString());
            Assert.Equal(tenant.ToString(), error.GetProperty("p.TenantId").GetString());
            Assert.Equal(correlation.ToString(), error.GetProperty("p.CorrelationId").GetString());
        });
        Assert.DoesNotContain("Gizli", text);
        Assert.DoesNotContain("ayse@", text);
        Assert.DoesNotContain("eyJ", text);
    }

    [Fact]
    public async Task A_start_leaves_one_line_so_a_release_can_be_checked()
    {
        var text = await RunHostAsync(factory =>
        {
            factory.CreateClient().Dispose();
            return Task.CompletedTask;
        });

        Assert.Single(Lines(text), l => l.TryGetProperty("p.CrmStarted", out _));
    }

    [Theory]
    [InlineData("Production", null, true)]
    [InlineData("Staging", null, true)]
    [InlineData("Development", null, false)]
    [InlineData("Testing", null, false)]
    [InlineData("Production", "false", false)]
    [InlineData("Development", "true", true)]
    public void The_file_is_on_outside_development_unless_the_setting_says_otherwise(string environment, string? enabled, bool written)
    {
        using (var logger = CrmFileLog.Build(Settings(("FileLog:Enabled", enabled)), new HostEnvironment(environment, _directory)))
        {
            logger.Error("x");
        }

        Assert.Equal(written, Directory.Exists(Path.Combine(_directory, "logs")));
    }

    [Fact]
    public void Information_stays_out_of_the_file()
    {
        using (var logger = CrmFileLog.Build(Settings(("FileLog:Directory", _directory)), new HostEnvironment("Production", _directory)))
        {
            logger.Information("routine");
            logger.Warning("look at this");
        }

        Assert.Equal("look at this", Assert.Single(Lines(ReadAll())).GetProperty("message").GetString());
    }

    [Fact]
    public void The_files_never_take_more_space_than_the_limit()
    {
        using (var logger = CrmFileLog.Build(
                   Settings(("FileLog:Directory", _directory), ("FileLog:MaxFileMegabytes", "1"), ("FileLog:MaxFiles", "2")),
                   new HostEnvironment("Production", _directory)))
        {
            for (var i = 0; i < 500; i++)
            {
                logger.Error("{Number} {Filler}", i, new string('x', 10_000));
            }
        }

        var files = new DirectoryInfo(_directory).GetFiles();
        Assert.Equal(2, files.Length);
        Assert.All(files, f => Assert.InRange(f.Length, 1, 1_100_000));
        Assert.Contains("\"p.Number\":\"499\"", ReadAll()); // the newest lines are the ones kept
    }

    [Fact]
    public void A_folder_that_cannot_be_written_does_not_stop_the_service()
    {
        Directory.CreateDirectory(_directory);
        var blocked = Path.Combine(_directory, "a-file");
        File.WriteAllText(blocked, "not a folder");

        using var logger = CrmFileLog.Build(Settings(("FileLog:Directory", blocked)), new HostEnvironment("Production", _directory));
        logger.Error("x");
    }

    [Theory]
    [InlineData("login ayse.yilmaz@example.com failed", "ayse.yilmaz")]
    [InlineData("mongodb://root:pw1@10.0.0.4:27017/db refused", "pw1")]
    [InlineData("amqp://guest:pw2@host refused", "pw2")]
    [InlineData("Authorization: Bearer abc.def", "abc.def")]
    [InlineData("password=pw3; retry", "pw3")]
    [InlineData("{\"accessToken\":\"pw4\"}", "pw4")]
    [InlineData("token eyJhbGciOi.eyJzdWIi.c2ln", "eyJhbGciOi")]
    [InlineData("call +994 50 123 45 67 back", "123 45")]
    [InlineData("call 0532 123 45 67 back", "123 45")]
    [InlineData("E11000 dup key: { TenantId: \"t\", Name: \"Dr. Gizli\" }", "Gizli")]
    public void Secrets_and_personal_data_are_masked(string text, string secret)
    {
        Assert.Contains(secret, text);
        Assert.DoesNotContain(secret, CrmLogFormatter.Mask(text));
    }

    [Theory]
    [InlineData("Plan 2026-12-28 10:15:00 for 0b0a1c52-0412-4c1e-9a55-0123456789ab took 1234567 ms, 0 retries")]
    [InlineData("MG-ORD-000043 at PreOrders.cs:line 120, 10.0.0.4:27017")]
    public void What_support_needs_stays_readable(string text) => Assert.Equal(text, CrmLogFormatter.Mask(text));

    [Fact]
    public void A_property_named_like_personal_data_is_masked_in_the_sentence_too()
    {
        var output = new StringWriter();
        new CrmLogFormatter().Format(new LogEvent(DateTimeOffset.UtcNow, LogEventLevel.Error, null,
            new MessageTemplateParser().Parse("Contact {FullName} on {RequestName}"),
            [new LogEventProperty("FullName", new ScalarValue("Dr. Gizli")), new LogEventProperty("RequestName", new ScalarValue("SaveVisit"))]), output);

        Assert.DoesNotContain("Gizli", output.ToString());
        Assert.Contains("SaveVisit", output.ToString());
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    private async Task<string> RunHostAsync(Func<Fu01ApiFactory, Task> act)
    {
        Environment.SetEnvironmentVariable("FileLog__Enabled", "true");
        Environment.SetEnvironmentVariable("FileLog__Directory", _directory);
        try
        {
            await using var factory = new Fu01ApiFactory();
            await act(factory);
        }
        finally
        {
            Environment.SetEnvironmentVariable("FileLog__Enabled", null);
            Environment.SetEnvironmentVariable("FileLog__Directory", null);
        }

        return ReadAll();
    }

    private string ReadAll() => string.Concat(Directory.GetFiles(_directory, "*.jsonl").Order(StringComparer.Ordinal).Select(File.ReadAllText));

    private static List<JsonElement> Lines(string text) =>
        text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(l => JsonDocument.Parse(l).RootElement.Clone()).ToList();

    private static IConfiguration Settings(params (string Key, string? Value)[] values) =>
        new ConfigurationBuilder().AddInMemoryCollection(values.ToDictionary(v => v.Key, v => v.Value)).Build();

    private sealed class HostEnvironment(string name, string root) : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = name;
        public string ApplicationName { get; set; } = "crm";
        public string ContentRootPath { get; set; } = root;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }

    /// <summary>Every call fails with a driver-like message that repeats stored data.</summary>
    public class ThrowingAccounts : DispatchProxy
    {
        private string _message = string.Empty;

        public static Diten.CrmService.Domain.Repositories.IAccountRepository Create(string message)
        {
            var proxy = Create<Diten.CrmService.Domain.Repositories.IAccountRepository, ThrowingAccounts>();
            ((ThrowingAccounts)(object)proxy)._message = message;
            return proxy;
        }

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) => throw new InvalidOperationException(_message);
    }
}
