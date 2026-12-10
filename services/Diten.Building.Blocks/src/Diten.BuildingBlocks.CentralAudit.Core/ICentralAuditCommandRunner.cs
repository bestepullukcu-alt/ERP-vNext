namespace Diten.BuildingBlocks.CentralAudit;

/// <summary>
/// MOD-0021-FU03 DL-1 (G-a) — the ONE central-audit core for a marked command, with or without MediatR. The MediatR
/// pipeline behavior (<c>CentralAuditBehavior</c>) calls it; a service without MediatR calls it around its own handler:
/// <code>
/// var view = await _runner.RunAsync(command, nameof(RecordCaseIntake),
///     ct => _cases.SaveAsync(command, ct),
///     view => CentralAuditEnding.Succeeded(view.Id),
///     ct);
/// </code>
/// Order: open the event → make it the ambient one (<c>CentralAuditTransaction.EnlistAsync</c> reaches it) → run the
/// body → restore the ambient event (always) → classify → complete or abandon. A body that throws abandons the event and
/// the exception reaches the caller unchanged. There is no handle API: completing cannot be forgotten.
/// </summary>
public interface ICentralAuditCommandRunner
{
    /// <param name="declaration">The command's central-audit declaration (category, operation, entity type, module).</param>
    /// <param name="requestType">The command's name as the record carries it (<c>RequestType</c>).</param>
    /// <param name="body">The command itself; it enlists the event in its Mongo transaction when it owns one.</param>
    /// <param name="classify">Says only whether the body's result is a success, and the audited entity's id.</param>
    /// <param name="cancellationToken">Passed to the body and to the completion.</param>
    Task<T> RunAsync<T>(
        ICentralAuditDeclaration declaration,
        string requestType,
        Func<CancellationToken, Task<T>> body,
        Func<T, CentralAuditEnding> classify,
        CancellationToken cancellationToken = default);
}
