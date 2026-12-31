using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
using Diten.Platform.API.Controllers;
using Diten.Platform.API.Controllers.Internal;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Contracts.DocumentRepository;
using Diten.Platform.Application.Tests.Audit;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Application.Tests.Tasks;
using Diten.Platform.Common.Authorization;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities;
using Diten.Platform.Domain.Entities.DocumentManagement;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Enums.DocumentManagement;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Authorization;
using Diten.Platform.Infrastructure.Persistence;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using Diten.Platform.Infrastructure.Services;
using Diten.Platform.Infrastructure.Services.DocumentManagement;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace Diten.Platform.Application.Tests.DocumentManagement;

/// <summary>
/// MOD-0162-FU06 DL-1 — <c>api/internal/document-management/controlled-documents/{id}/versions/{id}</c> over real HTTP.
/// Real: the shared tenant-resolution middleware (its <c>/api/internal</c> bypass), the controller, MVC's binder and range
/// handling, <c>AddApplication</c>'s MediatR pipeline, the Mongo repositories (so the tenant and soft-delete filters are the
/// production ones) and the local file storage. Only the tenant registry is a list. Every repository read is counted, so
/// "nothing was read" is measured, not inferred.
/// </summary>
public abstract class InternalControlledDocumentVersionsTestBase : IAsyncLifetime
{
    protected const string ApiKey = "internal-test-key-0162-fu06";

    protected static readonly Guid TenantA = Guid.NewGuid();
    protected static readonly Guid TenantB = Guid.NewGuid();
    protected static readonly Guid Suspended = Guid.NewGuid();

    private readonly string _root = Path.Combine(Path.GetTempPath(), "fu06-dl1-" + Guid.NewGuid().ToString("N"));
    private MongoIntegrationHarness _harness = null!;
    private TestServer _server = null!;
    private LocalFileSystemContentStorageGateway _gateway = null!;

    protected ReadCounter Reads { get; } = new();

    public async Task InitializeAsync()
    {
        _harness = await MongoIntegrationHarness.CreateAsync(SchemaProfile.DocumentManagement);
        _gateway = new LocalFileSystemContentStorageGateway(
            Options.Create(new ContentStorageOptions { RootPath = _root }), NullLogger<LocalFileSystemContentStorageGateway>.Instance);
        _server = new TestServer(new WebHostBuilder()
            .UseEnvironment("Test")
            .ConfigureAppConfiguration(config => config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["AuthService:InternalApiKey"] = ApiKey
            }))
            .ConfigureServices(services =>
            {
                services.AddRouting();
                services.AddLogging();
                services.AddHttpContextAccessor();
                services.AddApplication();
                services.AddScoped<IDataScopeResolver>(_ => new FakeDataScopeResolver());
                services.AddScoped<ITenantAuthorizationContext, JwtTenantAuthorizationContext>();
                services.AddScoped<ICurrentUserContext, CurrentUserContext>();
                services.AddSingleton<IAuditOutboxWriter>(new InMemoryAuditOutbox());
                services.AddScoped<ITenantContext, TenantContext>();
                services.AddSingleton<ITenantRegistryRepository>(new Tenants(Reads));
                services.AddSingleton<IPlatformDbContext>(_harness.DbContext);
                services.AddScoped<IControlledDocumentRepository>(sp => new CountedDocuments(
                    new ControlledDocumentRepository(sp.GetRequiredService<IPlatformDbContext>(), sp.GetRequiredService<ITenantContext>()), Reads));
                services.AddScoped<IControlledDocumentVersionRepository>(sp => new ControlledDocumentVersionRepository(
                    sp.GetRequiredService<IPlatformDbContext>(), sp.GetRequiredService<ITenantContext>()));
                services.AddSingleton<IContentStorageGateway>(_gateway);
                services.AddControllers().ConfigureApplicationPartManager(manager =>
                {
                    manager.ApplicationParts.Clear();
                    manager.ApplicationParts.Add(new AssemblyPart(typeof(InternalControlledDocumentVersionsController).Assembly));
                    manager.FeatureProviders.Add(new OnlyController());
                });
            })
            .Configure(app =>
            {
                app.UseRouting();
                app.UseTenantResolution();
                app.UseEndpoints(endpoints => endpoints.MapControllers());
            }));
    }

    public async Task DisposeAsync()
    {
        _server.Dispose();
        await _harness.DisposeAsync();
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }

    protected sealed record Seeded(Guid Tenant, Guid Document, Guid Version, byte[] Bytes, string Checksum, string ObjectKey);

    /// <summary>A document with one stored version, written through the production repositories and storage.</summary>
    protected async Task<Seeded> SeedAsync(
        Guid tenant, int size = 4096, DocumentVersionStatus status = DocumentVersionStatus.Active,
        ControlledItemStatus documentStatus = ControlledItemStatus.Active)
    {
        var context = new TenantContext();
        context.SetTenant(tenant);
        var document = new ControlledDocument
        {
            TenantId = tenant, DocumentKey = "FU06-" + Guid.NewGuid().ToString("N"), CollectionInstanceId = Guid.NewGuid(),
            CollectionPath = "/fu06", Title = "Brochure", Status = documentStatus
        };
        await new ControlledDocumentRepository(_harness.DbContext, context).CreateAsync(document);
        return await SeedVersionAsync(tenant, document.Id, 1, size, status);
    }

    protected async Task<Seeded> SeedVersionAsync(
        Guid tenant, Guid documentId, int number, int size = 4096, DocumentVersionStatus status = DocumentVersionStatus.Active)
    {
        var context = new TenantContext();
        context.SetTenant(tenant);
        var bytes = Pdf(size, number);
        var versionId = Guid.NewGuid();
        var stored = await _gateway.StoreAsync(new ContentStoreRequest(
            tenant, Guid.NewGuid(), ContentStorageScope.Documents, documentId, versionId, $"brochure-v{number}.pdf", "application/pdf",
            new MemoryStream(bytes), "author"));
        Assert.True(stored.IsSuccessful, string.Join("; ", stored.Errors ?? []));
        var versions = new ControlledDocumentVersionRepository(_harness.DbContext, context);
        await versions.CreateAsync(new ControlledDocumentVersion
        {
            Id = versionId, TenantId = tenant, DocumentId = documentId, VersionNumber = number, Checksum = stored.Data!.Checksum,
            UploadedBy = "author", UploadedAt = new DateTimeOffset(2026, 12, 1, 9, 0, number, TimeSpan.Zero), VersionStatus = status,
            FileRef = new ContentRef
            {
                ContentId = stored.Data.ContentId, StorageProvider = stored.Data.StorageProvider, ObjectKey = stored.Data.ObjectKey,
                FileName = stored.Data.FileName, MediaType = stored.Data.MediaType, ByteSize = stored.Data.ByteSize,
                Checksum = stored.Data.Checksum, VersionId = versionId
            }
        });
        if (status == DocumentVersionStatus.Active)
        {
            await versions.SupersedeActiveVersionsAsync(documentId, versionId);
            var documents = new ControlledDocumentRepository(_harness.DbContext, context);
            var document = await documents.GetByIdAsync(documentId);
            document!.CurrentVersionId = versionId;
            Assert.True(await documents.UpdateAsync(document));
        }

        return new Seeded(tenant, documentId, versionId, bytes, stored.Data.Checksum, stored.Data.ObjectKey);
    }

    protected async Task SoftDeleteDocumentAsync(Guid tenant, Guid documentId)
    {
        var context = new TenantContext();
        context.SetTenant(tenant);
        await new ControlledDocumentRepository(_harness.DbContext, context).SoftDeleteAsync(documentId);
    }

    protected async Task SoftDeleteVersionAsync(Guid tenant, Guid versionId)
    {
        var context = new TenantContext();
        context.SetTenant(tenant);
        await new ControlledDocumentVersionRepository(_harness.DbContext, context).DeleteAsync(versionId);
    }

    protected Task<HttpResponseMessage> GetAsync(
        Guid document, Guid version, string tenant, string? module = "CRM", string? key = ApiKey, string? bearer = null,
        bool content = false, RangeHeaderValue? range = null)
    {
        var url = $"/api/internal/document-management/controlled-documents/{document:D}/versions/{version:D}{(content ? "/content" : string.Empty)}"
                  + $"?tenantId={Uri.EscapeDataString(tenant)}" + (module is null ? string.Empty : $"&sourceModule={Uri.EscapeDataString(module)}");
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Range = range;
        if (key is not null)
        {
            request.Headers.TryAddWithoutValidation("X-Internal-Api-Key", key);
        }

        if (bearer is not null)
        {
            request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + bearer);
        }

        return _server.CreateClient().SendAsync(request);
    }

    protected Task<HttpResponseMessage> GetAsync(Seeded seeded, Guid? tenant = null, bool content = false, RangeHeaderValue? range = null) =>
        GetAsync(seeded.Document, seeded.Version, (tenant ?? seeded.Tenant).ToString("D"), content: content, range: range);

    protected static string Sha256(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();

    private static byte[] Pdf(int size, int seed)
    {
        var bytes = new byte[size];
        "%PDF-1.7\n"u8.CopyTo(bytes);
        for (var i = 9; i < size; i++)
        {
            bytes[i] = (byte)('a' + ((i + seed) % 26));
        }

        return bytes;
    }

    private sealed class OnlyController : ControllerFeatureProvider
    {
        protected override bool IsController(System.Reflection.TypeInfo typeInfo) =>
            typeInfo.AsType() == typeof(InternalControlledDocumentVersionsController);
    }

    protected sealed class ReadCounter
    {
        private int _count;
        public int Count => Volatile.Read(ref _count);
        public void Hit() => Interlocked.Increment(ref _count);
    }

    private sealed class CountedDocuments(IControlledDocumentRepository inner, ReadCounter reads) : IControlledDocumentRepository
    {
        public Task<ControlledDocument?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            reads.Hit();
            return inner.GetByIdAsync(id, ct);
        }

        public Task<ControlledDocument> CreateAsync(ControlledDocument document, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<ControlledDocument?> GetByDocumentKeyAsync(string documentKey, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<ControlledDocument>> GetAllForTenantAsync(CancellationToken ct = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<ControlledDocument>> GetByCompanyAsync(Guid companyId, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<ControlledDocument>> GetByCollectionInstanceAsync(Guid id, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<bool> UpdateAsync(ControlledDocument document, CancellationToken ct = default) => throw new NotSupportedException();
        public Task SoftDeleteAsync(Guid id, CancellationToken ct = default) => throw new NotSupportedException();
    }

    private sealed class Tenants(ReadCounter reads) : ITenantRegistryRepository
    {
        public Task<Tenant?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            reads.Hit();
            return Task.FromResult(id == TenantA || id == TenantB || id == Suspended
                ? new Tenant { Id = id, Code = "T", Slug = "t", Name = "t", DisplayName = "T", Domain = "t.test",
                    Status = id == Suspended ? TenantStatus.Suspended : TenantStatus.Active }
                : null);
        }

        public Task<Tenant?> GetByCodeAsync(string code, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<Tenant?> GetBySlugAsync(string slug, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<Tenant?> GetByDomainAsync(string domain, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<Tenant>> GetActiveTenantsAsync(CancellationToken ct = default) => throw new NotSupportedException();
        public Task<Tenant> CreateAsync(Tenant tenant, CancellationToken ct = default) => throw new NotSupportedException();
        public Task UpdateAsync(Tenant tenant, CancellationToken ct = default) => throw new NotSupportedException();
        public Task DeleteAsync(Guid id, CancellationToken ct = default) => throw new NotSupportedException();
        public Task UpdateStatusAsync(Guid id, TenantStatus status, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<Tenant>> GetAllAsync(CancellationToken ct = default) => throw new NotSupportedException();
        public Task<(IReadOnlyList<Tenant> Items, long TotalCount)> QueryAsync(TenantListQuery query, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<TenantRegistryStats> GetStatsAsync(CancellationToken ct = default) => throw new NotSupportedException();
    }
}

/// <summary>AC-1.</summary>
[Trait("Category", "Mongo")]
public sealed class InternalControlledDocumentVersionsTests : InternalControlledDocumentVersionsTestBase
{
    [Fact]
    public async Task Metadata_fields()
    {
        var seeded = await SeedAsync(TenantA);

        var response = await GetAsync(seeded);

        var body = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.OK, $"{(int)response.StatusCode}: {body}");
        using var json = JsonDocument.Parse(body);
        var data = json.RootElement.GetProperty("data");
        Assert.Equal(
            new[]
            {
                "byteSize", "checksum", "checksumAlgorithm", "documentId", "documentStatus", "fileName", "mediaType", "uploadedAt",
                "versionId", "versionNumber", "versionStatus"
            },
            data.EnumerateObject().Select(p => p.Name).OrderBy(n => n, StringComparer.Ordinal).ToArray());
        Assert.Equal(seeded.Document, data.GetProperty("documentId").GetGuid());
        Assert.Equal(seeded.Version, data.GetProperty("versionId").GetGuid());
        Assert.Equal(1, data.GetProperty("versionNumber").GetInt32());
        Assert.Equal("ACTIVE", data.GetProperty("versionStatus").GetString());
        Assert.Equal("ACTIVE", data.GetProperty("documentStatus").GetString());
        Assert.Equal("brochure-v1.pdf", data.GetProperty("fileName").GetString());
        Assert.Equal("application/pdf", data.GetProperty("mediaType").GetString());
        Assert.Equal(seeded.Bytes.Length, data.GetProperty("byteSize").GetInt64());
        Assert.Equal(Sha256(seeded.Bytes), data.GetProperty("checksum").GetString());
        Assert.Equal("sha256", data.GetProperty("checksumAlgorithm").GetString());
        Assert.Equal(new DateTimeOffset(2026, 12, 1, 9, 0, 1, TimeSpan.Zero), data.GetProperty("uploadedAt").GetDateTimeOffset());
    }

    [Fact]
    public async Task No_object_key_in_response()
    {
        var seeded = await SeedAsync(TenantA);

        var body = await (await GetAsync(seeded)).Content.ReadAsStringAsync();

        Assert.Contains(seeded.Version.ToString("D"), body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("objectKey", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("storageProvider", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(seeded.ObjectKey, body, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>The door reports the statuses; it does not decide on them (pack §2) — CRM does (AC-19).</summary>
    [Theory]
    [InlineData(DocumentVersionStatus.Draft, ControlledItemStatus.Active, "DRAFT", "ACTIVE")]
    [InlineData(DocumentVersionStatus.Superseded, ControlledItemStatus.Active, "SUPERSEDED", "ACTIVE")]
    [InlineData(DocumentVersionStatus.Archived, ControlledItemStatus.Active, "ARCHIVED", "ACTIVE")]
    [InlineData(DocumentVersionStatus.Active, ControlledItemStatus.Archived, "ACTIVE", "ARCHIVED")]
    public async Task Statuses_are_reported_not_judged(
        DocumentVersionStatus version, ControlledItemStatus document, string expectedVersion, string expectedDocument)
    {
        var seeded = await SeedAsync(TenantA, status: version, documentStatus: document);

        using var json = JsonDocument.Parse(await (await GetAsync(seeded)).Content.ReadAsStringAsync());

        Assert.Equal(expectedVersion, json.RootElement.GetProperty("data").GetProperty("versionStatus").GetString());
        Assert.Equal(expectedDocument, json.RootElement.GetProperty("data").GetProperty("documentStatus").GetString());
    }
}

/// <summary>AC-2.</summary>
[Trait("Category", "Mongo")]
public sealed class InternalControlledDocumentVersionsAuthTests : InternalControlledDocumentVersionsTestBase
{
    [Theory]
    [InlineData(null, false)]
    [InlineData(null, true)]
    [InlineData("wrong-key", false)]
    [InlineData("wrong-key", true)]
    [InlineData("", false)]
    [InlineData("", true)]
    public async Task No_key_is_401_before_any_read(string? key, bool content)
    {
        var seeded = await SeedAsync(TenantA);

        var response = await GetAsync(seeded.Document, seeded.Version, TenantA.ToString("D"), key: key, content: content);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(0, Reads.Count);
    }

    /// <summary>A malformed call without the key is still 401: the shape is judged after the key.</summary>
    [Fact]
    public async Task No_key_with_a_malformed_tenant_is_401()
    {
        var response = await GetAsync(Guid.NewGuid(), Guid.NewGuid(), "not-a-guid", module: null, key: null);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_user_token_is_401_even_with_the_key(bool content)
    {
        var seeded = await SeedAsync(TenantA);

        var response = await GetAsync(seeded.Document, seeded.Version, TenantA.ToString("D"), bearer: "eyJ.user.token", content: content);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(0, Reads.Count);
    }

    [Theory]
    [InlineData("HCM", false)]
    [InlineData("HCM", true)]
    [InlineData("MDM", false)]
    [InlineData("MOD-0168", false)]
    [InlineData("MOD-0162", true)]
    public async Task Unlisted_module_is_404(string module, bool content)
    {
        var seeded = await SeedAsync(TenantA);

        var refused = await GetAsync(seeded.Document, seeded.Version, TenantA.ToString("D"), module: module, content: content);
        var allowed = await GetAsync(seeded, content: content);

        Assert.Equal(HttpStatusCode.NotFound, refused.StatusCode);
        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
    }

    /// <summary>AC-9, the Platform half: the representative's CRM key opens none of the user download endpoint.</summary>
    [Theory]
    [InlineData("crm.knowledge.read", false)]
    [InlineData("platform.document-management.controlled-documents.version.view", true)]
    public async Task The_user_download_endpoint_refuses_the_crm_key(string key, bool admitted)
    {
        var http = new DefaultHttpContext
        {
            RequestServices = new ServiceCollection().BuildServiceProvider(),
            User = new ClaimsPrincipal(new ClaimsIdentity([new Claim("permission", key), new Claim("actor_type", "tenant_user")], "Test"))
        };
        var context = new AuthorizationFilterContext(new ActionContext(http, new RouteData(), new ActionDescriptor()), new List<IFilterMetadata>());

        await typeof(DocumentManagementControlledDocumentsController).GetMethod(nameof(DocumentManagementControlledDocumentsController.Download))!
            .GetCustomAttributes(typeof(HasPermissionAttribute), false).Cast<HasPermissionAttribute>().Single().OnAuthorizationAsync(context);

        Assert.Equal(admitted, context.Result is null);
        Assert.Equal(admitted ? null : 403, (context.Result as ObjectResult)?.StatusCode);
    }

    /// <summary>A second reader is a decision of its own (pack §3.1), so the list itself is pinned, not only three refused names.</summary>
    [Fact]
    public void Unlisted_module_is_404_and_the_list_holds_crm_only() =>
        Assert.Equal("CRM", Assert.Single(Application.Features.DocumentManagementControlledDocuments.Internal.InternalControlledDocumentReadAccess.Readers));

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task An_unknown_or_inactive_tenant_is_404(bool content)
    {
        var seeded = await SeedAsync(Suspended);

        Assert.Equal(HttpStatusCode.NotFound, (await GetAsync(seeded, content: content)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await GetAsync(seeded, tenant: Guid.NewGuid(), content: content)).StatusCode);
    }

    [Theory]
    [InlineData("", "CRM")]
    [InlineData("not-a-guid", "CRM")]
    [InlineData("00000000-0000-0000-0000-000000000000", "CRM")]
    [InlineData("valid", null)]
    [InlineData("valid", " ")]
    public async Task A_call_without_a_tenant_or_module_is_400(string tenant, string? module)
    {
        var seeded = await SeedAsync(TenantA);

        var response = await GetAsync(seeded.Document, seeded.Version, tenant == "valid" ? TenantA.ToString("D") : tenant, module: module);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}

/// <summary>AC-3.</summary>
[Trait("Category", "Mongo")]
public sealed class InternalControlledDocumentVersionsTenantTests : InternalControlledDocumentVersionsTestBase
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Foreign_tenant_version_is_404_owner_is_200(bool content)
    {
        var seeded = await SeedAsync(TenantA);

        Assert.Equal(HttpStatusCode.NotFound, (await GetAsync(seeded, tenant: TenantB, content: content)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await GetAsync(seeded, tenant: TenantA, content: content)).StatusCode);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_version_of_another_document_is_404(bool content)
    {
        var first = await SeedAsync(TenantA);
        var second = await SeedAsync(TenantA);

        var mixed = await GetAsync(first.Document, second.Version, TenantA.ToString("D"), content: content);

        Assert.Equal(HttpStatusCode.NotFound, mixed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await GetAsync(second, content: content)).StatusCode);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_deleted_document_or_version_is_404(bool content)
    {
        var deletedDocument = await SeedAsync(TenantA);
        var deletedVersion = await SeedAsync(TenantA);
        Assert.Equal(HttpStatusCode.OK, (await GetAsync(deletedDocument, content: content)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await GetAsync(deletedVersion, content: content)).StatusCode);

        await SoftDeleteDocumentAsync(TenantA, deletedDocument.Document);
        await SoftDeleteVersionAsync(TenantA, deletedVersion.Version);

        foreach (var gone in new[] { deletedDocument, deletedVersion })
        {
            var refused = await GetAsync(gone, content: content);
            Assert.Equal(HttpStatusCode.NotFound, refused.StatusCode);
            // CRM tells this answer from a missing route by its code: part of the contract, name and value.
            using var body = System.Text.Json.JsonDocument.Parse(await refused.Content.ReadAsStringAsync());
            Assert.Equal("NOT_FOUND_NON_LEAKAGE", body.RootElement.GetProperty("reason_code").GetString());
        }
    }
}

/// <summary>AC-4.</summary>
[Trait("Category", "Mongo")]
public sealed class InternalControlledDocumentContentTests : InternalControlledDocumentVersionsTestBase
{
    [Fact]
    public async Task Body_hash_equals_requested_version()
    {
        var first = await SeedAsync(TenantA);
        var newer = await SeedVersionAsync(TenantA, first.Document, 2);
        Assert.NotEqual(first.Checksum, newer.Checksum);

        var response = await GetAsync(first, content: true);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/pdf", response.Content.Headers.ContentType!.MediaType);
        Assert.Equal(first.Bytes.Length, response.Content.Headers.ContentLength);
        Assert.Equal(first.Checksum, Sha256(await response.Content.ReadAsByteArrayAsync()));
        Assert.Equal(newer.Checksum, Sha256(await (await GetAsync(newer, content: true)).Content.ReadAsByteArrayAsync()));
    }

    [Fact]
    public async Task Range_is_206()
    {
        var seeded = await SeedAsync(TenantA);

        var response = await GetAsync(seeded, content: true, range: new RangeHeaderValue(0, 99));

        Assert.Equal(HttpStatusCode.PartialContent, response.StatusCode);
        Assert.Equal($"bytes 0-99/{seeded.Bytes.Length}", response.Content.Headers.ContentRange!.ToString());
        Assert.Equal(seeded.Bytes[..100], await response.Content.ReadAsByteArrayAsync());
    }

    [Fact]
    public async Task An_unsatisfiable_range_is_416()
    {
        var seeded = await SeedAsync(TenantA);

        var response = await GetAsync(seeded, content: true, range: new RangeHeaderValue(seeded.Bytes.Length, null));

        Assert.Equal(HttpStatusCode.RequestedRangeNotSatisfiable, response.StatusCode);
        Assert.Equal($"bytes */{seeded.Bytes.Length}", response.Content.Headers.ContentRange!.ToString());
        Assert.Empty(await response.Content.ReadAsByteArrayAsync());
    }
}
