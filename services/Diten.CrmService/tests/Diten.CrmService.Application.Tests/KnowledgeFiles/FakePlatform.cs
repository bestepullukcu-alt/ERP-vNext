using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;

namespace Diten.CrmService.Application.Tests.KnowledgeFiles;

public sealed class FakeVersion
{
    public Guid Id { get; } = Guid.NewGuid();
    public int Number { get; init; }
    public string Status { get; set; } = "ACTIVE";
    public required byte[] Bytes { get; init; }
    public string FileName { get; set; } = "Sunum Ürün.pdf";
    public string MediaType { get; set; } = "application/pdf";
    public DateTimeOffset UploadedAt { get; set; } = new(2025, 6, 1, 0, 0, 0, TimeSpan.Zero);
    public string Checksum { get; set; } = string.Empty;
}

public sealed class FakeDocument
{
    public Guid Id { get; } = Guid.NewGuid();
    public Guid TenantId { get; init; }
    public string Status { get; set; } = "ACTIVE";
    public List<FakeVersion> Versions { get; } = [];
    public FakeVersion Current => Versions[^1];

    /// <summary>Uploads a version; as on the Platform it becomes current and supersedes the previous one.</summary>
    public FakeVersion Upload(int size = 5000, DateTimeOffset? at = null)
    {
        foreach (var older in Versions)
        {
            older.Status = "SUPERSEDED";
        }

        var bytes = RandomNumberGenerator.GetBytes(size);
        var version = new FakeVersion
        {
            Number = Versions.Count + 1, Bytes = bytes, Checksum = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()
        };
        if (at is { } moment)
        {
            version.UploadedAt = moment;
        }

        Versions.Add(version);
        return version;
    }
}

public sealed record PlatformCall(string Path, string Query, string? Bearer, bool HasInternalKey, string? Range)
{
    public bool IsInternal => Path.StartsWith("/api/internal/", StringComparison.Ordinal);
    public bool IsContent => Path.EndsWith("/content", StringComparison.Ordinal);
}

/// <summary>The Platform as CRM meets it: its internal version endpoints (key, no user token, tenant and module from the
/// query, ranges) and its user endpoints (a user token; the view and the download right are separate).</summary>
public sealed class FakePlatform : HttpMessageHandler
{
    private readonly Dictionary<Guid, FakeDocument> _documents = [];

    public List<PlatformCall> Calls { get; } = [];
    public List<CountingStream> ProbeBodies { get; } = [];

    /// <summary>The tokens that may not see, or may see but not download, any document.</summary>
    public HashSet<string> CannotView { get; } = [];
    public HashSet<string> CannotDownload { get; } = [];
    public bool Down { get; set; }

    /// <summary>The answer of the user download endpoint instead of the right check; 0 = it never answers.</summary>
    public int? ProbeStatus { get; set; }

    /// <summary>Another answer than the fake's own to the calls it is given; null = the fake's own.</summary>
    public Func<PlatformCall, HttpResponseMessage?>? Answer { get; set; }

    /// <summary>The download endpoint takes the call and sends nothing, not even headers.</summary>
    public bool DownloadStalls { get; set; }

    /// <summary>How many internal version reads answer 503 before the real answer.</summary>
    public int TransientFailures { get; set; }

    public void Reset()
    {
        _documents.Clear();
        Calls.Clear();
        ProbeBodies.Clear();
        CannotView.Clear();
        CannotDownload.Clear();
        Down = false;
        ProbeStatus = null;
        Answer = null;
        DownloadStalls = false;
        TransientFailures = 0;
    }

    public FakeDocument Document(Guid tenant, int versions = 1)
    {
        var document = new FakeDocument { TenantId = tenant };
        for (var i = 0; i < versions; i++)
        {
            document.Upload();
        }

        _documents[document.Id] = document;
        return document;
    }

    public void Remove(FakeDocument document) => _documents.Remove(document.Id);

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var uri = request.RequestUri!;
        var bearer = request.Headers.Authorization?.Parameter;
        var key = request.Headers.TryGetValues("X-Internal-Api-Key", out var keys) ? keys.Single() : null;
        Calls.Add(new PlatformCall(uri.AbsolutePath, uri.Query, bearer, key is not null, request.Headers.Range?.ToString()));
        if (Down)
        {
            throw new HttpRequestException("connection refused");
        }

        if (Answer?.Invoke(Calls[^1]) is { } other)
        {
            return Task.FromResult(other);
        }

        if (DownloadStalls && uri.AbsolutePath.EndsWith("/download", StringComparison.Ordinal))
        {
            return NeverAsync(cancellationToken);
        }

        var parts = uri.AbsolutePath.Trim('/').Split('/');
        var at = Array.IndexOf(parts, "controlled-documents");
        var documentId = Guid.Parse(parts[at + 1]);
        Guid? versionId = parts.Length > at + 3 ? Guid.Parse(parts[at + 3]) : null;
        var tail = parts.Length > at + 4 ? parts[at + 4] : null;
        _documents.TryGetValue(documentId, out var document);
        var version = document?.Versions.FirstOrDefault(v => v.Id == versionId);
        return Task.FromResult(uri.Host == "platform.test"
            ? Internal(request, uri, bearer, key, document, version, tail)
            : UserFacing(bearer, document, versionId, version, tail));
    }

    private static async Task<HttpResponseMessage> NeverAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
        throw new InvalidOperationException();
    }

    private HttpResponseMessage Internal(HttpRequestMessage request, Uri uri, string? bearer, string? key,
        FakeDocument? document, FakeVersion? version, string? tail)
    {
        if (key != KnowledgeFileApiFactory.InternalKey || bearer is not null)
        {
            return new HttpResponseMessage(HttpStatusCode.Unauthorized);
        }

        if (tail is null && TransientFailures > 0)
        {
            TransientFailures--;
            return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
        }

        var query = System.Web.HttpUtility.ParseQueryString(uri.Query);
        if (document is null || version is null || query["sourceModule"] != "CRM"
            || query["tenantId"] != document.TenantId.ToString("D"))
        {
            return NotFound();
        }

        if (tail is null)
        {
            return Json(new
            {
                documentId = document.Id, versionId = version.Id, versionNumber = version.Number,
                versionStatus = version.Status, documentStatus = document.Status, fileName = version.FileName,
                mediaType = version.MediaType, byteSize = version.Bytes.Length, checksum = version.Checksum,
                checksumAlgorithm = "sha256", uploadedAt = version.UploadedAt
            });
        }

        var bytes = version.Bytes;
        if (request.Headers.Range is not { } range)
        {
            return Bytes(HttpStatusCode.OK, bytes);
        }

        var only = range.Ranges.Single();
        var from = only.From ?? bytes.Length - only.To!.Value;
        var to = only.From is null ? bytes.Length - 1 : Math.Min(only.To ?? long.MaxValue, bytes.Length - 1);
        var part = Bytes(HttpStatusCode.PartialContent, bytes[(int)from..(int)(to + 1)]);
        part.Content.Headers.ContentRange = new ContentRangeHeaderValue(from, to, bytes.Length);
        return part;
    }

    private HttpResponseMessage UserFacing(
        string? bearer, FakeDocument? document, Guid? versionId, FakeVersion? version, string? tail)
    {
        if (bearer is null)
        {
            return new HttpResponseMessage(HttpStatusCode.Unauthorized);
        }

        if (document is null || CannotView.Contains(bearer) || (versionId is not null && version is null))
        {
            return new HttpResponseMessage(HttpStatusCode.NotFound);
        }

        if (version is null)
        {
            return Json(new { id = document.Id, currentVersionId = document.Current.Id, status = document.Status });
        }

        if (tail is null)
        {
            return Json(new
            {
                id = version.Id, documentId = document.Id, versionNumber = version.Number, uploadedAt = version.UploadedAt,
                file = new
                {
                    fileName = version.FileName, mediaType = version.MediaType, byteSize = version.Bytes.Length,
                    checksum = version.Checksum
                }
            });
        }

        if (ProbeStatus == 0)
        {
            throw new TaskCanceledException("timeout");
        }

        var body = new CountingStream(version.Bytes);
        ProbeBodies.Add(body);
        return new HttpResponseMessage(
            ProbeStatus is { } forced ? (HttpStatusCode)forced
            : CannotDownload.Contains(bearer) ? HttpStatusCode.Forbidden : HttpStatusCode.OK)
        {
            Content = new StreamContent(body)
        };
    }

    /// <summary>The Platform's own "not found", as its internal endpoints write it.</summary>
    public static HttpResponseMessage NotFound() => new(HttpStatusCode.NotFound)
    {
        Content = JsonContent.Create(new
        {
            statusCode = 404, isSuccessful = false, errors = new[] { "Not found." }, reason_code = "NOT_FOUND_NON_LEAKAGE"
        })
    };

    private static HttpResponseMessage Json(object data)
        => new(HttpStatusCode.OK) { Content = JsonContent.Create(new { data, statusCode = 200, isSuccessful = true }) };

    /// <summary>The bytes with a media type of the wire's own, so a consumer that passes it on is seen.</summary>
    private static HttpResponseMessage Bytes(HttpStatusCode status, byte[] bytes)
    {
        var response = new HttpResponseMessage(status) { Content = new ByteArrayContent(bytes) };
        response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        return response;
    }

    /// <summary>Both typed clients share this handler: the end of one of them does not end it.</summary>
    protected override void Dispose(bool disposing)
    {
    }
}

/// <summary>A body whose bytes do not come: a read ends with its token, or with <paramref name="failure"/>. It keeps the
/// token it was read with.</summary>
public sealed class StalledStream(Exception? failure = null) : MemoryStream
{
    public CancellationToken? Token { get; private set; }

    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        Token = cancellationToken;
        if (failure is not null)
        {
            throw failure;
        }

        await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
        return 0;
    }

    public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        => ReadAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();

    public override async Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
        => await ReadAsync(new byte[1], cancellationToken);
}

/// <summary>Records how much of a body was read, and that it was closed.</summary>
public sealed class CountingStream(byte[] bytes) : MemoryStream(bytes)
{
    public long BytesRead { get; private set; }
    public bool Closed { get; private set; }

    public override int Read(Span<byte> buffer) => Count(base.Read(buffer));

    public override int Read(byte[] buffer, int offset, int count) => Count(base.Read(buffer, offset, count));

    public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        => Task.FromResult(Read(buffer, offset, count));

    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        => ValueTask.FromResult(Read(buffer.Span));

    public override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
    {
        BytesRead += Length;
        return base.CopyToAsync(destination, bufferSize, cancellationToken);
    }

    protected override void Dispose(bool disposing)
    {
        Closed = true;
        base.Dispose(disposing);
    }

    private int Count(int read)
    {
        BytesRead += read;
        return read;
    }
}
