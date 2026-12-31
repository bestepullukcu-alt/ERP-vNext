using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Diten.BuildingBlocks.CentralAudit;
using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Tests.CentralAudit;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Persistence.Repositories;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using Xunit;
using Claim = System.Security.Claims.Claim;

namespace Diten.CrmService.Application.Tests.KnowledgeFiles;

/*
 * MOD-0162-FU06 DL-2 — the real CRM host (Program.cs, the real pipeline, repositories and HTTP adapters) on a test-owned
 * mongod. One thing is faked: the wire to the Platform (FakePlatform), below both typed clients. So a sabotage in the
 * handlers, the controller, the class maps, the repositories or the adapters is all visible from here.
 */
public sealed class KnowledgeFileApiFactory : WebApplicationFactory<Program>
{
    public const string InternalKey = "knowledge-file-tests-internal-key";
    private const string Issuer = "diten-auth-service";
    private const string Audience = "diten-erp";
    private const string DatabaseName = "crm_knowledge_file_tests";

    private static readonly object EnvironmentGate = new();
    private readonly DisposableCrmMongod _mongod = new();
    private readonly string _secret = "crm-knowledge-file-tests-only-signing-key-" + Guid.NewGuid().ToString("N");

    public FakePlatform Platform { get; } = new();
    public InMemoryCentralAuditOutboxStore Audit { get; } = new();

    /// <summary>The host's own database; asking for it starts the host (class maps, indexes).</summary>
    public IMongoDatabase Database
    {
        get
        {
            _ = Services;
            return new MongoClient(_mongod.ConnectionString).GetDatabase(DatabaseName);
        }
    }

    private Dictionary<string, string?> Settings => new(StringComparer.Ordinal)
    {
        ["ASPNETCORE_ENVIRONMENT"] = "Testing",
        ["Mongo__ConnectionString"] = _mongod.ConnectionString,
        ["Mongo__DatabaseName"] = DatabaseName,
        ["JwtSettings__Secret"] = _secret,
        ["JwtSettings__Issuer"] = Issuer,
        ["JwtSettings__Audience"] = Audience,
        ["AuthService__InternalApiKey"] = InternalKey,
        ["PlatformService__BaseUrl"] = "http://platform.test",
        ["Gateway__BaseUrl"] = "http://gateway.test",
        ["CentralAudit__DispatcherEnabled"] = "false",
        ["PlatformRegistration__BaseUrl"] = string.Empty,
        ["PlatformRegistration__InternalApiKey"] = string.Empty
    };

    public string Token(Guid? tenant, params string[] permissions)
    {
        var claims = new Dictionary<string, object> { ["sub"] = Guid.NewGuid().ToString(), ["permission"] = permissions };
        if (tenant is { } id)
        {
            claims["tenant_id"] = id.ToString();
        }

        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = Issuer,
            Audience = Audience,
            Claims = claims,
            Expires = DateTime.UtcNow.AddMinutes(20),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secret)), SecurityAlgorithms.HmacSha256)
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        lock (EnvironmentGate)
        {
            var settings = Settings;
            var previous = settings.Keys.ToDictionary(k => k, Environment.GetEnvironmentVariable);
            foreach (var (key, value) in settings)
            {
                Environment.SetEnvironmentVariable(key, value);
            }

            try
            {
                return base.CreateHost(builder);
            }
            finally
            {
                foreach (var (key, value) in previous)
                {
                    Environment.SetEnvironmentVariable(key, value);
                }
            }
        }
    }

    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
        => builder.ConfigureTestServices(services =>
        {
            services.AddHttpClient("IControlledDocumentFileReader").ConfigurePrimaryHttpMessageHandler(() => Platform);
            services.AddHttpClient("IKnowledgeFileVersionResolver").ConfigurePrimaryHttpMessageHandler(() => Platform);
            services.AddScoped<ICentralAuditOutboxStore>(_ => Audit);
        });

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _mongod.Dispose();
        }
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        _mongod.Dispose();
    }
}

[CollectionDefinition(Name)]
public sealed class KnowledgeFileApiCollection : ICollectionFixture<KnowledgeFileApiFactory>
{
    public const string Name = "knowledge-file-api";
}

/// <summary>One tenant of its own per test, a rep and an author in it, and the rows a test puts there.</summary>
public abstract class KnowledgeFileApiTest
{
    protected const string Read = "crm.knowledge.read";
    protected const string Manage = "crm.knowledge.manage";
    protected const string PathRead = "crm.knowledge.path.read";
    protected const string PathManage = "crm.knowledge.path.manage";
    protected const string PathPublish = "crm.knowledge.path.publish";

    protected static readonly DateTimeOffset Past = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
    protected static readonly DateTimeOffset Later = DateTimeOffset.UtcNow.AddYears(1);

    private Guid? _subjectId;

    protected KnowledgeFileApiTest(KnowledgeFileApiFactory host)
    {
        Host = host;
        Platform.Reset();
        Rep = host.Token(Tenant, Read);
        Author = host.Token(Tenant, Read, Manage);
    }

    protected KnowledgeFileApiFactory Host { get; }
    protected FakePlatform Platform => Host.Platform;
    protected Guid Tenant { get; } = Guid.NewGuid();
    protected string Rep { get; }
    protected string Author { get; }

    protected KnowledgeContentRepository Contents => new(Host.Database);
    protected KnowledgePathRepository Paths => new(Host.Database);
    protected KnowledgePathRevisionRepository Revisions => new(Host.Database);

    // ---------- rows ----------

    protected async Task<Guid> SubjectAsync()
    {
        if (_subjectId is null)
        {
            var subject = new Subject
            {
                TenantId = Tenant, SubjectCode = "SUB", SubjectName = "Subject", Status = "active", EffectiveFrom = Past
            };
            await new SubjectRepository(Host.Database).InsertAsync(subject, default);
            _subjectId = subject.Id;
        }

        return _subjectId.Value;
    }

    /// <summary>A published, effective content; <paramref name="set"/> makes it something else.</summary>
    protected async Task<KnowledgeContent> ContentAsync(Action<KnowledgeContent>? set = null, Guid? tenant = null)
    {
        var content = new KnowledgeContent
        {
            TenantId = tenant ?? Tenant,
            ContentCode = "KC-" + Guid.NewGuid().ToString("N")[..10],
            ContentTitle = "Title",
            ContentType = KnowledgeContentTypes.Presentation,
            ContentStatus = KnowledgeContentStatuses.Published,
            SubjectId = await SubjectAsync(),
            LanguageCode = "tr",
            ContentVersion = "1.0",
            ContentBodyRef = "body-1",
            EffectiveFrom = Past,
            IsSourceLanguage = true,
            TranslationStatus = ContentTranslationStatuses.Current,
            CreatedAt = DateTimeOffset.UtcNow.AddDays(-30)
        };
        content.ContentSetId = content.Id;
        set?.Invoke(content);
        await Contents.InsertAsync(content, default);
        return content;
    }

    /// <summary>A content whose file is pinned to the document's version number <paramref name="version"/>.</summary>
    protected Task<KnowledgeContent> FileContentAsync(
        FakeDocument document, int version = 1, Action<KnowledgeContent>? set = null)
        => ContentAsync(c =>
        {
            c.FileRef = document.Id.ToString("D");
            c.PinnedFile = Pin(document, version);
            set?.Invoke(c);
        }, document.TenantId);

    protected static KnowledgeContentFilePin Pin(FakeDocument document, int version = 1)
    {
        var v = document.Versions.Single(x => x.Number == version);
        return new KnowledgeContentFilePin
        {
            DocumentId = document.Id, VersionId = v.Id, VersionNumber = v.Number, FileName = v.FileName,
            MediaType = v.MediaType, ByteSize = v.Bytes.Length, Checksum = v.Checksum, UploadedAt = v.UploadedAt,
            PinnedAt = Past, PinnedBy = "author"
        };
    }

    /// <summary>A released revision on a published path whose one step is the content as it stands; each state is a knob.
    /// <paramref name="recorded"/> false = a revision sent before FU06 (the four step fields are absent).</summary>
    protected async Task<(KnowledgePath Path, KnowledgePathRevision Revision)> ApprovedAsync(
        KnowledgeContent content, bool recorded = true, string? state = KnowledgePathReleaseStates.Released,
        DateTimeOffset? submittedAt = null, DateTimeOffset? stateAt = null,
        string status = KnowledgePathRevisionStatuses.Approved, Action<KnowledgePath>? path = null)
    {
        var owner = new KnowledgePath
        {
            TenantId = content.TenantId, PathCode = "KP-" + Guid.NewGuid().ToString("N")[..8], PathName = "Path",
            SubjectId = content.SubjectId, PathVersion = "1.0", PathStatus = KnowledgePathStatuses.Published,
            EffectiveFrom = Past, CreatedAt = Past, UpdatedAt = Past
        };
        path?.Invoke(owner);
        await Paths.InsertAsync(owner, default);

        var step = new KnowledgePathRevisionStep { StepId = Guid.NewGuid(), StepCode = "S1", ContentId = content.Id };
        if (recorded)
        {
            step.FileVersionRecorded = true;
            step.FileVersionId = content.PinnedFile?.VersionId;
            step.FileRef = content.FileRef;
            step.Url = content.Url;
        }

        var revision = new KnowledgePathRevision
        {
            TenantId = content.TenantId, PathId = owner.Id, PathCode = owner.PathCode, PathVersion = "1.0", RevisionNumber = 1,
            Status = status,
            Snapshot = new KnowledgePathRevisionSnapshot { Steps = { step } },
            ReviewRound = new ClaimReviewRound { SubmittedAt = submittedAt ?? Past },
            ReleaseState = state is null ? null : new KnowledgePathReleaseState { State = state, At = stateAt ?? Past }
        };
        await Revisions.InsertAsync(revision, default);
        return (owner, revision);
    }

    protected async Task<KnowledgeContent> StoredAsync(Guid id)
        => (await Contents.GetByIdAsync(Tenant, id, default))!;

    // ---------- calls ----------

    protected async Task<HttpResponseMessage> SendAsync(
        HttpMethod method, string url, string token, object? body = null, Guid? tenantHeader = null,
        params (string Name, string Value)[] headers)
    {
        using var client = Host.CreateClient();
        using var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Headers.Add("X-Tenant-Id", (tenantHeader ?? Tenant).ToString());
        foreach (var (name, value) in headers)
        {
            request.Headers.TryAddWithoutValidation(name, value);
        }

        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        return await client.SendAsync(request);
    }

    protected Task<HttpResponseMessage> GetAsync(string url, string token, params (string, string)[] headers)
        => SendAsync(HttpMethod.Get, url, token, headers: headers);

    protected static string ContentUrl(Guid id) => $"/api/crm/knowledge/contents/{id}";
    protected static string FileUrl(Guid id) => ContentUrl(id) + "/file";
    protected static string DownloadUrl(Guid id) => ContentUrl(id) + "/file/download";

    protected Task<HttpResponseMessage> DownloadAsync(Guid id, string? token = null, params (string, string)[] headers)
        => GetAsync(DownloadUrl(id), token ?? Rep, headers);

    protected static async Task<JsonElement> JsonAsync(HttpResponseMessage response)
    {
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return body.RootElement.Clone();
    }

    /// <summary>The first error of a refused call: the machine code.</summary>
    protected static async Task<string?> CodeAsync(HttpResponseMessage response)
        => (await JsonAsync(response)).GetProperty("errors")[0].GetString();

    protected static async Task RefusedAsync(HttpResponseMessage response, int status, string code)
    {
        Assert.Equal(status, (int)response.StatusCode);
        Assert.Equal(code, await CodeAsync(response));
    }

    protected async Task<(List<Guid> Ids, int Total, JsonElement Data)> ListAsync(string token, string query = "")
    {
        var response = await GetAsync("/api/crm/knowledge/contents" + query, token);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await JsonAsync(response)).GetProperty("data");
        return (data.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("contentId").GetGuid()).ToList(),
            data.GetProperty("total").GetInt32(), data);
    }

    protected async Task<JsonElement> ReadAsync(Guid id, string? token = null)
    {
        var response = await GetAsync(ContentUrl(id), token ?? Author);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await JsonAsync(response)).GetProperty("data");
    }

    protected async Task<(bool HcpFacing, string? Source)> HcpAsync(Guid id)
    {
        var data = await ReadAsync(id);
        return (data.GetProperty("hcpFacing").GetBoolean(), data.GetProperty("hcpFacingSource").GetString());
    }

    /// <summary>The whole update body of the row as it is stored, as the form sends it: without the FU06 fields.</summary>
    protected static Dictionary<string, object?> Body(KnowledgeContent c) => new()
    {
        ["contentCode"] = c.ContentCode, ["contentTitle"] = c.ContentTitle, ["contentType"] = c.ContentType,
        ["contentStatus"] = c.ContentStatus, ["subjectId"] = c.SubjectId, ["languageCode"] = c.LanguageCode,
        ["contentVersion"] = c.ContentVersion, ["effectiveFrom"] = c.EffectiveFrom, ["effectiveTo"] = c.EffectiveTo,
        ["summary"] = c.Summary, ["contentBodyRef"] = c.ContentBodyRef, ["contentAssetRef"] = c.ContentAssetRef,
        ["fileRef"] = c.FileRef, ["url"] = c.Url, ["productId"] = c.ProductId
    };

    protected async Task<HttpResponseMessage> UpdateAsync(
        Guid id, Action<Dictionary<string, object?>>? change = null, string? token = null)
    {
        var body = Body(await StoredAsync(id));
        change?.Invoke(body);
        return await SendAsync(HttpMethod.Put, ContentUrl(id), token ?? Author, body);
    }

    protected async Task SavedAsync(Guid id, Action<Dictionary<string, object?>>? change = null)
    {
        var response = await UpdateAsync(id, change);
        Assert.True(response.StatusCode == HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
    }

    /// <summary>A command without an endpoint, through the real MediatR pipeline as a request leaves it.</summary>
    protected async Task<TResponse> SendCommandAsync<TResponse>(IRequest<TResponse> command)
    {
        using var scope = Host.Services.CreateScope();
        var http = scope.ServiceProvider.GetRequiredService<IHttpContextAccessor>();
        http.HttpContext = new DefaultHttpContext
        {
            RequestServices = scope.ServiceProvider,
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim("sub", Guid.NewGuid().ToString()), new Claim("tenant_id", Tenant.ToString())], "Test"))
        };
        http.HttpContext.Request.Headers.Authorization = "Bearer " + Author;
        scope.ServiceProvider.GetRequiredService<TenantContext>().SetTenant(Tenant);
        try
        {
            return await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command);
        }
        finally
        {
            http.HttpContext = null;
        }
    }

    /// <summary>The states a reader never gets, each as the change that makes a published content one of them.</summary>
    protected static readonly IReadOnlyDictionary<string, Action<KnowledgeContent>> NonConsumable =
        new Dictionary<string, Action<KnowledgeContent>>
        {
            ["draft"] = c => c.ContentStatus = KnowledgeContentStatuses.Draft,
            ["review"] = c => c.ContentStatus = KnowledgeContentStatuses.Review,
            ["approved"] = c => c.ContentStatus = KnowledgeContentStatuses.Approved,
            ["inactive"] = c => c.ContentStatus = KnowledgeContentStatuses.Inactive,
            ["archived"] = c =>
            {
                c.ContentStatus = KnowledgeContentStatuses.Archived;
                c.ArchivedAt = Past;
            },
            ["expired"] = c => c.EffectiveTo = DateTimeOffset.UtcNow.AddDays(-1),
            ["not-yet-effective"] = c => c.EffectiveFrom = Later
        };

    public static TheoryData<string> NonConsumableStates() => States(NonConsumable.Keys);

    public static TheoryData<string> NeverPublishedOrExpiredStates()
        => States(NonConsumable.Keys.Where(k => k != "not-yet-effective"));

    private static TheoryData<string> States(IEnumerable<string> names)
    {
        var data = new TheoryData<string>();
        foreach (var name in names)
        {
            data.Add(name);
        }

        return data;
    }
}
