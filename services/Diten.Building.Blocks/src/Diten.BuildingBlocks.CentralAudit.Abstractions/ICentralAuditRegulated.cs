namespace Diten.BuildingBlocks.CentralAudit;

/// <summary>
/// MOD-0021-FU03 DL-2 (G-c, K-5) — a REGULATED (GxP / K2) write command: its failures are recorded too, and it never
/// succeeds without its central-audit event committed in its own Mongo transaction (F-8).
/// <list type="bullet">
/// <item>An unknown <see cref="CentralAuditMetadata.Category"/> / <see cref="CentralAuditMetadata.Operation"/> name is
/// refused before the command runs (<c>CentralAuditDeclarationUnknown</c>).</item>
/// <item>It cannot also be <see cref="ICentralAuditOutsideTransaction"/> (<c>CentralAuditDeclarationInvalid</c>).</item>
/// <item>A failed result (the command threw, or answered a failed envelope) is handed to <see cref="ClassifyFailure"/>; the
/// class it returns decides whether a <c>Failed</c> / <c>Denied</c> record is written OUTSIDE the command's aborted
/// transaction, or nothing (<see cref="CentralAuditFailureClass.NotRecorded"/> — a validation answer is not recorded).</item>
/// <item>A success that enlisted nothing (no <c>CentralAuditTransaction.EnlistAsync</c>, no <c>DeclareNoChange</c>) is
/// not returned: <c>CentralAuditNotEnlistedException</c>.</item>
/// </list>
/// A declaration without this marker behaves as before: a failed command leaves nothing.
/// </summary>
public interface ICentralAuditRegulated : ICentralAuditDeclaration
{
    /// <summary>
    /// Classifies a FAILED result: the response the command answered (null when it threw) and the exception it threw (null
    /// when it answered). Only the returned reason code reaches the record — never the response, the exception's message or
    /// its stack. The library never derives a class from an envelope itself: the service knows its own validation codes.
    /// </summary>
    CentralAuditFailureClass ClassifyFailure(object? response, Exception? exception);
}
