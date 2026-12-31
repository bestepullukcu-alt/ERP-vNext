using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using Diten.CrmService.Api.Controllers.CRM;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Diten.CrmService.Application.Tests.KnowledgeFiles;

/// <summary>MOD-0162-FU06 — what the two file endpoints serve: the pinned version, of consumable content only.</summary>
[Collection(KnowledgeFileApiCollection.Name)]
public sealed class KnowledgeContentFileTests(KnowledgeFileApiFactory host) : KnowledgeFileApiTest(host)
{
    [Fact]
    public async Task Pdf_download_headers_and_hash()
    {
        var document = Platform.Document(Tenant);
        var content = await FileContentAsync(document);
        var version = document.Current;

        var response = await DownloadAsync(content.Id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/pdf", response.Content.Headers.ContentType!.ToString());
        // Asked raw first: the ContentLength property would fill a missing header in from the buffered body.
        Assert.True(response.Content.Headers.NonValidated.Contains("Content-Length"), "no Content-Length was sent");
        Assert.Equal(version.Bytes.Length, response.Content.Headers.ContentLength);
        Assert.Equal($"\"{version.Checksum}\"", response.Headers.ETag!.ToString());
        Assert.Equal("bytes", Assert.Single(response.Headers.AcceptRanges));
        Assert.True(response.Headers.CacheControl!.Private);
        Assert.True(response.Headers.CacheControl.NoCache);
        Assert.Equal("nosniff", Assert.Single(response.Headers.GetValues("X-Content-Type-Options")));
        Assert.Equal("attachment", response.Content.Headers.ContentDisposition!.DispositionType);
        Assert.Equal(version.FileName, response.Content.Headers.ContentDisposition.FileNameStar);
        Assert.Equal(version.Checksum, await HashAsync(response));
    }

    [Fact]
    public async Task File_information_names_the_pinned_version_and_the_download_path()
    {
        var document = Platform.Document(Tenant);
        var content = await FileContentAsync(document);

        var response = await GetAsync(FileUrl(content.Id), Rep);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await JsonAsync(response)).GetProperty("data");
        Assert.Equal(DownloadUrl(content.Id), data.GetProperty("downloadPath").GetString());
        var file = data.GetProperty("file");
        Assert.Equal(document.Current.Id, file.GetProperty("versionId").GetGuid());
        Assert.Equal(document.Current.Checksum, file.GetProperty("checksum").GetString());
        Assert.Equal("sha256", file.GetProperty("checksumAlgorithm").GetString());
    }

    [Fact]
    public async Task Serves_pinned_version_when_newer_exists()
    {
        var document = Platform.Document(Tenant);
        var pinned = document.Current;
        var content = await FileContentAsync(document);
        document.Upload();

        var response = await DownloadAsync(content.Id);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(pinned.Checksum, await HashAsync(response));
        Assert.Equal($"\"{pinned.Checksum}\"", response.Headers.ETag!.ToString());
        Assert.All(Platform.Calls, c => Assert.Contains(pinned.Id.ToString("D"), c.Path, StringComparison.Ordinal));
    }

    [Theory]
    [MemberData(nameof(NonConsumableStates))]
    public async Task Not_available_for_each_non_consumable_state(string state)
    {
        var content = await FileContentAsync(Platform.Document(Tenant), set: NonConsumable[state]);

        // The author too: the endpoints serve consumable content only, whoever asks.
        foreach (var token in new[] { Rep, Author })
        {
            await RefusedAsync(await GetAsync(FileUrl(content.Id), token), 404, "knowledge_file_not_available");
            await RefusedAsync(await DownloadAsync(content.Id, token), 404, "knowledge_file_not_available");
        }

        Assert.Empty(Platform.Calls);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("free text reference")]
    public async Task Not_available_without_a_document(string? fileRef)
    {
        var content = await ContentAsync(c => c.FileRef = fileRef);

        await RefusedAsync(await DownloadAsync(content.Id), 404, "knowledge_file_not_available");
        Assert.Empty(Platform.Calls);
    }

    [Theory]
    [InlineData(PathRead)]
    [InlineData(PathManage)]
    [InlineData(PathPublish)]
    public async Task Future_effective_file_is_404_for_path_author(string key)
    {
        var content = await FileContentAsync(Platform.Document(Tenant), set: c => c.EffectiveFrom = Later);
        var token = Host.Token(Tenant, Read, key);

        Assert.Equal(HttpStatusCode.OK, (await GetAsync(ContentUrl(content.Id), token)).StatusCode);
        await RefusedAsync(await GetAsync(FileUrl(content.Id), token), 404, "knowledge_file_not_available");
        await RefusedAsync(await DownloadAsync(content.Id, token), 404, "knowledge_file_not_available");
    }

    [Fact]
    public async Task Checksum_mismatch_is_502_and_no_bytes()
    {
        var document = Platform.Document(Tenant);
        var content = await FileContentAsync(document);
        document.Current.Checksum = new string('a', 64);

        await RefusedAsync(await DownloadAsync(content.Id), 502, "knowledge_file_integrity_mismatch");
        await RefusedAsync(await GetAsync(FileUrl(content.Id), Rep), 502, "knowledge_file_integrity_mismatch");
        Assert.DoesNotContain(Platform.Calls, c => c.IsContent);
    }

    /// <summary>Production code writes neither a Draft nor an Archived version; both are seeded here (F-12).</summary>
    [Theory]
    [InlineData("ACTIVE", "ACTIVE", 200)]
    [InlineData("SUPERSEDED", "ACTIVE", 200)]
    [InlineData("DRAFT", "ACTIVE", 404)]
    [InlineData("ARCHIVED", "ACTIVE", 404)]
    [InlineData("SOMETHING_NEW", "ACTIVE", 404)]
    [InlineData("ACTIVE", "ARCHIVED", 404)]
    [InlineData("ACTIVE", "DRAFT", 404)]
    public async Task Qms_status_for_each_version_status(string version, string document, int expected)
    {
        var stored = Platform.Document(Tenant);
        var content = await FileContentAsync(stored);
        stored.Current.Status = version;
        stored.Status = document;

        var response = await DownloadAsync(content.Id);

        Assert.Equal(expected, (int)response.StatusCode);
        if (expected == 404)
        {
            Assert.Equal("knowledge_file_unavailable", await CodeAsync(response));
            Assert.DoesNotContain(Platform.Calls, c => c.IsContent);
        }
    }

    [Fact]
    public async Task Deleted_document_is_404_unavailable()
    {
        var document = Platform.Document(Tenant);
        var content = await FileContentAsync(document);
        Platform.Remove(document);

        await RefusedAsync(await DownloadAsync(content.Id), 404, "knowledge_file_unavailable");
    }

    /// <summary>A 404 that is not the Platform's own answer — an older Platform without the route, or something in
    /// between — says nothing about the document: "cannot reach", not "no longer available".</summary>
    [Theory]
    [InlineData("application/problem+json", """{"title":"Not Found","status":404}""")]
    [InlineData("application/json", """{"statusCode":404,"errors":["Not found."],"reason_code":"TENANT_NOT_FOUND"}""")]
    [InlineData("application/json", """{"reason_code":404}""")]
    [InlineData("application/json", "[]")]
    [InlineData("text/plain", "Status Code: 404; Not Found")]
    [InlineData("text/plain", "")]
    public async Task Not_found_that_is_not_the_platforms_own_is_503(string mediaType, string body)
    {
        var content = await FileContentAsync(Platform.Document(Tenant));
        HttpResponseMessage Stranger() => new(HttpStatusCode.NotFound)
        {
            Content = new StringContent(body, System.Text.Encoding.UTF8, mediaType)
        };

        Platform.Answer = c => c.IsContent ? null : Stranger();
        await RefusedAsync(await GetAsync(FileUrl(content.Id), Rep), 503, "knowledge_file_dependency_unavailable");
        await RefusedAsync(await DownloadAsync(content.Id), 503, "knowledge_file_dependency_unavailable");

        Platform.Answer = c => c.IsContent ? Stranger() : null;
        await RefusedAsync(await DownloadAsync(content.Id), 503, "knowledge_file_dependency_unavailable");

        Platform.Answer = c => c.IsContent ? FakePlatform.NotFound() : null; // its own answer to the content call
        await RefusedAsync(await DownloadAsync(content.Id), 404, "knowledge_file_unavailable");
    }

    [Fact]
    public async Task Unpinned_legacy_is_404_until_saved()
    {
        var document = Platform.Document(Tenant);
        var content = await ContentAsync(c => c.FileRef = document.Id.ToString("D"));

        await RefusedAsync(await DownloadAsync(content.Id), 404, "knowledge_file_version_not_pinned");
        await RefusedAsync(await GetAsync(FileUrl(content.Id), Rep), 404, "knowledge_file_version_not_pinned");
        Assert.Empty(Platform.Calls);

        await SavedAsync(content.Id);

        var response = await DownloadAsync(content.Id);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(document.Current.Checksum, await HashAsync(response));
    }

    [Fact]
    public async Task Platform_down_is_503_and_a_transient_answer_is_retried_once()
    {
        var content = await FileContentAsync(Platform.Document(Tenant));

        Platform.TransientFailures = 1;
        Assert.Equal(HttpStatusCode.OK, (await DownloadAsync(content.Id)).StatusCode);

        Platform.TransientFailures = 2;
        await RefusedAsync(await DownloadAsync(content.Id), 503, "knowledge_file_dependency_unavailable");

        Platform.TransientFailures = 0;
        Platform.Down = true;
        await RefusedAsync(await DownloadAsync(content.Id), 503, "knowledge_file_dependency_unavailable");
    }

    [Fact]
    public async Task Platform_is_called_with_the_service_key_the_token_tenant_and_no_user_token()
    {
        var content = await FileContentAsync(Platform.Document(Tenant));

        Assert.Equal(HttpStatusCode.OK, (await DownloadAsync(content.Id)).StatusCode);

        Assert.Equal(2, Platform.Calls.Count);
        Assert.All(Platform.Calls, c =>
        {
            Assert.True(c.IsInternal && c.HasInternalKey);
            Assert.Null(c.Bearer);
            Assert.Equal($"?tenantId={Tenant:D}&sourceModule=CRM", c.Query);
        });
    }

    [Fact]
    public async Task File_reads_write_no_central_audit_record()
    {
        var content = await FileContentAsync(Platform.Document(Tenant));

        await GetAsync(FileUrl(content.Id), Rep);
        await DownloadAsync(content.Id);

        Assert.DoesNotContain(Host.Audit.Rows, r => r.TenantId == Tenant);
    }

    internal static async Task<string> HashAsync(HttpResponseMessage response)
        => Convert.ToHexString(SHA256.HashData(await response.Content.ReadAsByteArrayAsync())).ToLowerInvariant();
}

[Collection(KnowledgeFileApiCollection.Name)]
public sealed class KnowledgeContentFileRangeTests(KnowledgeFileApiFactory host) : KnowledgeFileApiTest(host)
{
    [Fact]
    public async Task Range_returns_206_with_content_range()
    {
        var document = Platform.Document(Tenant);
        var content = await FileContentAsync(document);

        var response = await DownloadAsync(content.Id, headers: ("Range", "bytes=0-1023"));

        Assert.Equal(HttpStatusCode.PartialContent, response.StatusCode);
        Assert.Equal("bytes 0-1023/5000", response.Content.Headers.ContentRange!.ToString());
        Assert.Equal(1024, response.Content.Headers.ContentLength);
        Assert.Equal(document.Current.Bytes[..1024], await response.Content.ReadAsByteArrayAsync());
    }

    [Theory]
    [InlineData("bytes=4000-", "bytes 4000-4999/5000", 1000)]
    [InlineData("bytes=-10", "bytes 4990-4999/5000", 10)]
    [InlineData("bytes=4990-9999", "bytes 4990-4999/5000", 10)]
    public async Task Open_suffix_and_over_long_ranges_are_served(string range, string contentRange, int length)
    {
        var content = await FileContentAsync(Platform.Document(Tenant));

        var response = await DownloadAsync(content.Id, headers: ("Range", range));

        Assert.Equal(HttpStatusCode.PartialContent, response.StatusCode);
        Assert.Equal(contentRange, response.Content.Headers.ContentRange!.ToString());
        Assert.Equal(length, (await response.Content.ReadAsByteArrayAsync()).Length);
    }

    [Theory]
    [InlineData("bytes=5000-")]
    [InlineData("bytes=0-1,5-6")]
    [InlineData("bytes=-0")]
    [InlineData("items=0-1")]
    [InlineData("nonsense")]
    public async Task Range_that_cannot_be_served_is_416_and_sends_no_document_bytes(string range)
    {
        var content = await FileContentAsync(Platform.Document(Tenant));

        var response = await DownloadAsync(content.Id, headers: ("Range", range));

        Assert.Equal(HttpStatusCode.RequestedRangeNotSatisfiable, response.StatusCode);
        Assert.Equal("bytes */5000", response.Content.Headers.ContentRange!.ToString());
        // The body is the service's own error description (UseStatusCodePages), never a piece of the file.
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        Assert.DoesNotContain(Platform.Calls, c => c.IsContent);
    }

    [Fact]
    public async Task Etag_is_checksum_and_304_on_match()
    {
        var document = Platform.Document(Tenant);
        var content = await FileContentAsync(document);
        var etag = $"\"{document.Current.Checksum}\"";

        foreach (var header in new[] { etag, "W/" + etag, "\"other\", " + etag, "*" })
        {
            Platform.Calls.Clear();
            var match = await DownloadAsync(content.Id, headers: ("If-None-Match", header));
            Assert.Equal(HttpStatusCode.NotModified, match.StatusCode);
            Assert.Equal(etag, match.Headers.ETag!.ToString());
            Assert.Empty(await match.Content.ReadAsByteArrayAsync());
            Assert.DoesNotContain(Platform.Calls, c => c.IsContent);
        }

        var other = await DownloadAsync(content.Id, headers: ("If-None-Match", $"\"{document.Current.Id}\""));
        Assert.Equal(HttpStatusCode.OK, other.StatusCode);
    }

    [Fact]
    public async Task If_range_match_is_206()
    {
        var document = Platform.Document(Tenant);
        var content = await FileContentAsync(document);

        var response = await DownloadAsync(content.Id, null,
            ("Range", "bytes=0-9"), ("If-Range", $"\"{document.Current.Checksum}\""));

        Assert.Equal(HttpStatusCode.PartialContent, response.StatusCode);
        Assert.Equal("bytes=0-9", Platform.Calls.Single(c => c.IsContent).Range);
    }

    [Theory]
    [InlineData("\"another-version\"")]
    [InlineData("Wed, 21 Oct 2026 07:28:00 GMT")]
    [InlineData("weak")]
    public async Task If_range_mismatch_is_full_200_and_range_not_forwarded(string ifRange)
    {
        var document = Platform.Document(Tenant);
        var content = await FileContentAsync(document);

        var response = await DownloadAsync(content.Id, null, ("Range", "bytes=0-9"),
            ("If-Range", ifRange == "weak" ? $"W/\"{document.Current.Checksum}\"" : ifRange));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(document.Current.Checksum, await KnowledgeContentFileTests.HashAsync(response));
        Assert.Null(Platform.Calls.Single(c => c.IsContent).Range);
    }
}

[Collection(KnowledgeFileApiCollection.Name)]
public sealed class KnowledgeContentFileCrossTenantTests(KnowledgeFileApiFactory host) : KnowledgeFileApiTest(host)
{
    [Fact]
    public async Task Foreign_content_is_404_owner_is_200()
    {
        var content = await FileContentAsync(Platform.Document(Tenant));
        var stranger = Guid.NewGuid();
        var foreign = Host.Token(stranger, Read);

        foreach (var url in new[] { FileUrl(content.Id), DownloadUrl(content.Id) })
        {
            var refused = await SendAsync(HttpMethod.Get, url, foreign, tenantHeader: stranger);
            await RefusedAsync(refused, 404, "knowledge_file_not_available");
        }

        Assert.Empty(Platform.Calls);
        Assert.Equal(HttpStatusCode.OK, (await GetAsync(FileUrl(content.Id), Rep)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await DownloadAsync(content.Id)).StatusCode);
    }
}

[Collection(KnowledgeFileApiCollection.Name)]
public sealed class KnowledgeContentFilesControllerTests(KnowledgeFileApiFactory host) : KnowledgeFileApiTest(host)
{
    [Fact]
    public async Task Tokenless_tenant_is_400()
    {
        var content = await FileContentAsync(Platform.Document(Tenant));
        var token = Host.Token(null, Read);

        foreach (var url in new[] { FileUrl(content.Id), DownloadUrl(content.Id) })
        {
            // The header alone names the right tenant: it is not enough here.
            Assert.Equal(HttpStatusCode.BadRequest, (await GetAsync(url, token)).StatusCode);
        }

        Assert.Empty(Platform.Calls);
    }

    [Fact]
    public async Task Endpoints_take_no_document_input()
    {
        var actions = typeof(KnowledgeContentFilesController)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => typeof(Task<IActionResult>).IsAssignableFrom(m.ReturnType))
            .ToList();
        Assert.Equal(["DownloadFile", "GetFile"], actions.Select(a => a.Name).Order(StringComparer.Ordinal));
        Assert.All(actions, a => Assert.Equal(
            ["contentId"],
            a.GetParameters().Where(p => p.ParameterType != typeof(CancellationToken)).Select(p => p.Name)));

        var document = Platform.Document(Tenant);
        var content = await FileContentAsync(document);
        var other = Platform.Document(Tenant);
        var response = await GetAsync(
            $"{DownloadUrl(content.Id)}?documentId={other.Id}&versionId={other.Current.Id}", Rep);
        Assert.Equal(document.Current.Checksum, await KnowledgeContentFileTests.HashAsync(response));

        await RefusedAsync(await DownloadAsync(Guid.NewGuid()), 404, "knowledge_file_not_available");
        await RefusedAsync(await DownloadAsync(other.Id), 404, "knowledge_file_not_available");
    }

    [Fact]
    public async Task Read_key_only()
    {
        var content = await FileContentAsync(Platform.Document(Tenant));

        foreach (var url in new[] { FileUrl(content.Id), DownloadUrl(content.Id) })
        {
            Assert.Equal(HttpStatusCode.OK, (await GetAsync(url, Rep)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await GetAsync(url, Host.Token(Tenant, "crm.account.read"))).StatusCode);
        }
    }
}
