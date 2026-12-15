using System.Runtime.ExceptionServices;

namespace Diten.BuildingBlocks.CentralAudit;

/// <summary>
/// MOD-0021-FU03 DL-1 — the request-scoped <see cref="ICentralAuditCommandRunner"/> over the command's
/// <see cref="CentralAuditRecorder"/>. Registered by <c>AddCentralAuditCore</c> (and so by <c>AddCentralAudit</c>).
/// </summary>
public sealed class CentralAuditCommandRunner : ICentralAuditCommandRunner
{
    private readonly CentralAuditRecorder _recorder;

    public CentralAuditCommandRunner(CentralAuditRecorder recorder)
    {
        _recorder = recorder;
    }

    public async Task<T> RunAsync<T>(
        ICentralAuditDeclaration declaration,
        string requestType,
        Func<CancellationToken, Task<T>> body,
        Func<T, CentralAuditEnding> classify,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        ArgumentException.ThrowIfNullOrWhiteSpace(requestType);
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(classify);

        var pending = _recorder.Begin(declaration, requestType);
        if (pending is null)
        {
            return await body(cancellationToken);
        }

        T result = default!;
        ExceptionDispatchInfo? failure = null;
        var outer = CentralAuditRecorder.Ambient.Value;
        CentralAuditRecorder.Ambient.Value = _recorder;
        try
        {
            result = await body(cancellationToken);
        }
        catch (Exception exception)
        {
            failure = ExceptionDispatchInfo.Capture(exception);
        }
        finally
        {
            CentralAuditRecorder.Ambient.Value = outer;
        }

        // Completion and abandonment run AFTER the ambient event is restored: nothing they do can enlist again.
        if (failure is not null)
        {
            await _recorder.AbandonAsync(pending);
            failure.Throw();
        }

        var ending = classify(result);
        if (ending is not { IsSucceeded: true })
        {
            await _recorder.AbandonAsync(pending);
            return result;
        }

        await _recorder.CompleteAsync(pending, ending.EntityId, cancellationToken);
        return result;
    }
}
