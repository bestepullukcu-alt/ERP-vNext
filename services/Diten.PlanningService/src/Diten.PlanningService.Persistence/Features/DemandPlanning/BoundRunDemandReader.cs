using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Diten.PlanningService.Application.Features.DemandPlanning;
using Diten.PlanningService.Domain.Features.DemandPlanning;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace Diten.PlanningService.Persistence.Features.DemandPlanning;

// bound-run 1.0.0 §7: service-internal historical read of the revision a MOD-0189
// run is bound to. There is no HTTP surface. Before every page the binding (seam),
// the actor, the revision lifecycle, the series, the row count and the digest are
// verified again; any doubt yields no content.
public sealed class BoundRunDemandReader(
    IBoundRunBindingReader bindings, IInternalSnapshotReadAuthority userAuthority,
    PublishedRevisionMongoStore store, IConfiguration configuration,
    TimeProvider clock) : IInternalBoundRunDemandReader
{
    private const string CursorVersion = "MOD0188-BOUND-RUN-CURSOR-1";
    private static readonly TimeSpan CursorLifetime = TimeSpan.FromMinutes(30);
    private static readonly string[] DefinitionIds =
        ["MOD0188-CANONICAL-1/SHA-256", "MOD0188-CANONICAL-2/SHA-256"];
    private readonly byte[]? _signingKey = DeriveSigningKey(configuration);

    public async Task<BoundRunReadResult> ReadPageAsync(Guid tenantId,
        Guid legalEntityId, Guid runId, Guid skuId, Guid warehouseId,
        BoundRunReadActor actor, int? pageSize, string? cursor,
        CancellationToken cancellationToken)
    {
        if (tenantId == Guid.Empty || legalEntityId == Guid.Empty ||
            runId == Guid.Empty || skuId == Guid.Empty || warehouseId == Guid.Empty ||
            actor is null || actor.ActorId == Guid.Empty ||
            !Enum.IsDefined(actor.Kind))
            return new(BoundRunReadOutcome.NotFound);
        var size = pageSize ?? IInternalBoundRunDemandReader.DefaultPageSize;
        if (size is < 1 or > IInternalBoundRunDemandReader.MaximumPageSize)
            return new(BoundRunReadOutcome.InvalidPageSize);
        if (_signingKey is null)
            return new(BoundRunReadOutcome.AuthorityUnavailable);

        // 1. The durable binding is asked again for every page (contract §7 item 6).
        BoundRunBindingLookup lookup;
        try
        {
            lookup = await bindings.ReadAsync(tenantId, legalEntityId, runId, skuId,
                warehouseId, cancellationToken);
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            return new(BoundRunReadOutcome.AuthorityUnavailable);
        }
        switch (lookup?.Outcome)
        {
            case BoundRunBindingLookupOutcome.Bound when lookup.Binding is not null:
                break;
            case BoundRunBindingLookupOutcome.RunRevisionMismatch:
                return new(BoundRunReadOutcome.BindingMismatch);
            case BoundRunBindingLookupOutcome.ScopeRevoked:
                return new(BoundRunReadOutcome.ScopeRevoked);
            case BoundRunBindingLookupOutcome.SourceUnavailable:
                return new(BoundRunReadOutcome.AuthorityUnavailable);
            default:
                return new(BoundRunReadOutcome.NotBound);
        }
        var binding = lookup.Binding;
        if (binding.RunId != runId || binding.TenantId != tenantId ||
            binding.LegalEntityId != legalEntityId ||
            binding.DemandRevisionId == Guid.Empty ||
            binding.PlanningCycleId == Guid.Empty ||
            binding.SkuId == Guid.Empty || binding.WarehouseId == Guid.Empty ||
            binding.DemandExpectedRowCount < 1 || binding.DemandStateVersion < 1 ||
            binding.DemandIntegrity is null ||
            !DefinitionIds.Contains(binding.DemandIntegrity.DefinitionId, StringComparer.Ordinal) ||
            !IsUpperHexDigest(binding.DemandIntegrity.Digest))
            return new(BoundRunReadOutcome.BindingMismatch);

        // 2. Series: a bound read never goes wider than the run's own series.
        var requested = (SkuId: skuId, WarehouseId: warehouseId);
        var bound = (SkuId: binding.SkuId, WarehouseId: binding.WarehouseId);
        if (actor.Kind == BoundRunReaderKind.System)
        {
            if (requested != bound)
                return new(BoundRunReadOutcome.OutOfSeries);
        }
        else
        {
            if (requested != bound)
                return new(BoundRunReadOutcome.OutOfSeries);
            // Inside a user request the requesting user is the reader (Q-5):
            // demand.plans.consume and current scope are checked before Mongo.
            var denied = await VerifyUserAsync(tenantId, legalEntityId,
                binding.DemandRevisionId, actor.ActorId, requested, cancellationToken);
            if (denied is not null)
                return new(denied.Value);
        }

        // 3. Whole revision in one Mongo snapshot; the store recomputes the digest
        // from the persisted bytes (no warehouse reformatting, K-3).
        (PublishedRevisionManifest Manifest, PublishedRevisionPart[] Parts)? snapshot;
        try
        {
            snapshot = await store.ReadSnapshotAsync(tenantId, legalEntityId,
                binding.DemandRevisionId, cancellationToken);
        }
        catch (InvalidDataException)
        {
            return new(BoundRunReadOutcome.InvalidSnapshot);
        }
        catch (MongoException)
        {
            return new(BoundRunReadOutcome.StoreUnavailable);
        }
        if (snapshot is null)
            return new(BoundRunReadOutcome.NotFound);
        var (manifest, parts) = snapshot.Value;
        if (manifest.PlanningCycleId != binding.PlanningCycleId ||
            manifest.ContentVersion != binding.DemandContentVersion ||
            manifest.StateVersion < binding.DemandStateVersion ||
            !string.Equals(manifest.ChecksumScheme, binding.DemandIntegrity.DefinitionId,
                StringComparison.Ordinal) ||
            !string.Equals(manifest.Checksum, binding.DemandIntegrity.Digest,
                StringComparison.Ordinal))
            return new(BoundRunReadOutcome.BindingMismatch);
        // Published or later Superseded only; Invalidated stays on the audit path.
        if (manifest.State is not (DemandRevisionState.Published or DemandRevisionState.Superseded))
            return new(BoundRunReadOutcome.StateDenied);
        // 4. No partial page when the total does not match the bound row count.
        var totalRows = parts.Sum(part => part.Rows.Count);
        if (totalRows != binding.DemandExpectedRowCount ||
            totalRows != manifest.ExpectedRowCount)
            return new(BoundRunReadOutcome.RowCountMismatch);

        // 5. Producer warehouse text is resolved to a UUID at this boundary; an
        // unresolvable value for the run's SKU is a closed error (K-3).
        var candidates = parts.Where(part => part.SkuId == requested.SkuId).ToArray();
        var matches = new List<PublishedRevisionPart>();
        foreach (var part in candidates)
        {
            if (!Guid.TryParse(part.WarehouseId, out var parsed))
                return new(BoundRunReadOutcome.InvalidWarehouseId);
            if (parsed == requested.WarehouseId)
                matches.Add(part);
        }
        if (matches.Count == 0)
            return new(BoundRunReadOutcome.BindingMismatch);
        if (matches.Count > 1)
            return new(BoundRunReadOutcome.InvalidSnapshot);
        var series = matches[0];
        var rows = series.Rows.OrderBy(x => x.Number).Select(row =>
            new InternalSnapshotRow(series.SkuId, series.WarehouseId, series.BaseUomId,
                row.Number, row.WeekStart, row.WeekEnd, row.ValueKind, row.Quantity,
                row.Source, row.ManualReason, row.ManualActorId, row.ManualAt,
                row.MethodProvenance?.Copy())).ToArray();
        if (rows.Length == 0)
            return new(BoundRunReadOutcome.RowCountMismatch);

        // 6. Cursor bound to run, revision, scope, series, digest, versions, size.
        var position = 0;
        if (!string.IsNullOrEmpty(cursor))
        {
            var decoded = Decode(cursor);
            if (decoded is null || decoded.Version != CursorVersion ||
                decoded.RunId != runId || decoded.TenantId != tenantId ||
                decoded.LegalEntityId != legalEntityId ||
                decoded.RevisionId != manifest.RevisionId ||
                decoded.SkuId != requested.SkuId ||
                decoded.WarehouseId != requested.WarehouseId ||
                decoded.DefinitionId != manifest.ChecksumScheme ||
                decoded.Digest != manifest.Checksum ||
                decoded.ContentVersion != manifest.ContentVersion ||
                decoded.StateVersion != manifest.StateVersion ||
                decoded.PageSize != size ||
                decoded.Position <= 0 || decoded.Position >= rows.Length ||
                decoded.PreviousRowKey != RowKey(rows[decoded.Position - 1]) ||
                decoded.ExpiresAt <= clock.GetUtcNow())
                return new(BoundRunReadOutcome.InvalidCursor);
            position = decoded.Position;
        }
        var pageRows = rows.Skip(position).Take(size).ToArray();
        var next = position + pageRows.Length;
        var nextCursor = next < rows.Length
            ? Encode(new CursorPayload(CursorVersion, runId, tenantId, legalEntityId,
                manifest.RevisionId, requested.SkuId, requested.WarehouseId,
                manifest.ChecksumScheme, manifest.Checksum, manifest.ContentVersion,
                manifest.StateVersion, size, next, RowKey(rows[next - 1]),
                clock.GetUtcNow().Add(CursorLifetime)))
            : null;
        return new(BoundRunReadOutcome.Found, new BoundRunDemandPage(runId,
            manifest.RevisionId, manifest.PlanningCycleId, manifest.PlanningPeriodKey,
            manifest.State, manifest.StateVersion, manifest.ContentVersion,
            new BoundRunDemandIntegrity(manifest.ChecksumScheme, manifest.Checksum),
            series.SkuId, series.WarehouseId, series.BaseUomId, pageRows, nextCursor));
    }

    private async Task<BoundRunReadOutcome?> VerifyUserAsync(Guid tenantId,
        Guid legalEntityId, Guid revisionId, Guid actorId,
        (Guid SkuId, Guid WarehouseId) requested, CancellationToken cancellationToken)
    {
        SnapshotReadAuthorityEvidence evidence;
        try
        {
            evidence = await userAuthority.VerifyAsync(tenantId, legalEntityId,
                revisionId, actorId, cancellationToken);
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            return BoundRunReadOutcome.AuthorityUnavailable;
        }
        if (evidence is null || !evidence.SourceAvailable)
            return BoundRunReadOutcome.AuthorityUnavailable;
        if (!evidence.HasReadPermission)
            return BoundRunReadOutcome.PermissionDenied;
        if (!evidence.RevisionScopeVerified || evidence.TenantId != tenantId ||
            evidence.LegalEntityId != legalEntityId || evidence.RevisionId != revisionId ||
            evidence.AuthorizedSeries is null ||
            !evidence.AuthorizedSeries.Any(series => series.SkuId == requested.SkuId &&
                Guid.TryParse(series.WarehouseId, out var parsed) &&
                parsed == requested.WarehouseId))
            return BoundRunReadOutcome.NotFound;
        return null;
    }

    private static bool IsUpperHexDigest(string? value) =>
        value is { Length: 64 } && value.All(c => c is >= '0' and <= '9' or >= 'A' and <= 'F');

    private static string RowKey(InternalSnapshotRow row) =>
        $"{row.SkuId:D}|{row.WarehouseId}|{row.WeekNumber:D2}";

    private string Encode(CursorPayload value)
    {
        var data = JsonSerializer.SerializeToUtf8Bytes(value);
        var signature = HMACSHA256.HashData(_signingKey!, data);
        return $"{Base64Url(data)}.{Base64Url(signature)}";
    }

    private CursorPayload? Decode(string cursor)
    {
        if (cursor.Length > 4096) return null;
        var segments = cursor.Split('.');
        if (segments.Length != 2) return null;
        try
        {
            var data = FromBase64Url(segments[0]);
            var suppliedSignature = FromBase64Url(segments[1]);
            var expectedSignature = HMACSHA256.HashData(_signingKey!, data);
            if (suppliedSignature.Length != expectedSignature.Length ||
                !CryptographicOperations.FixedTimeEquals(suppliedSignature, expectedSignature))
                return null;
            return JsonSerializer.Deserialize<CursorPayload>(data);
        }
        catch (Exception error) when (error is FormatException or JsonException)
        {
            return null;
        }
    }

    // A separate key derived from the snapshot cursor secret: a normal snapshot
    // cursor never verifies as a bound-run cursor and vice versa.
    private static byte[]? DeriveSigningKey(IConfiguration configuration)
    {
        var value = configuration["DemandPlanning:SnapshotCursorSigningKey"];
        if (string.IsNullOrEmpty(value) || Encoding.UTF8.GetByteCount(value) < 32)
            return null;
        return HMACSHA256.HashData(Encoding.UTF8.GetBytes(value),
            Encoding.UTF8.GetBytes(CursorVersion));
    }

    private static string Base64Url(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static byte[] FromBase64Url(string value)
    {
        var base64 = value.Replace('-', '+').Replace('_', '/');
        return Convert.FromBase64String(base64.PadRight((base64.Length + 3) / 4 * 4, '='));
    }

    private sealed record CursorPayload(string Version, Guid RunId, Guid TenantId,
        Guid LegalEntityId, Guid RevisionId, Guid SkuId, Guid WarehouseId,
        string DefinitionId, string Digest, int ContentVersion, int StateVersion,
        int PageSize, int Position, string PreviousRowKey, DateTimeOffset ExpiresAt);
}
