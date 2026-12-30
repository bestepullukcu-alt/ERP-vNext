using Diten.BuildingBlocks.CentralAudit;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Application.Common.Protection;

namespace Diten.HcmService.Application.Common.Audit;

/// <summary>What every audited command of this service declares in the same way.</summary>
public static class HcmAudit
{
    private const string Category = "MasterData";
    private const string SourceModule = "HCM-EMPLOYEE-MASTER";

    public static CentralAuditMetadata Metadata(string operation, string entityType)
        => new(Category, operation, entityType, SourceModule);

    /// <summary>
    /// The one place that says whether a refused or failed command is recorded, and why it failed.
    /// </summary>
    /// <param name="response">What the command answered; nothing when it threw.</param>
    /// <param name="exception">What the command threw; nothing when it answered.</param>
    /// <param name="isSystemCommand">
    /// A background job tries again by itself. A failure that passes is not recorded for it, or every attempt would leave a row.
    /// </param>
    public static CentralAuditFailureClass Classify(object? response, Exception? exception, bool isSystemCommand = false)
        => exception switch
        {
            EmployeeProtectedFieldUnreadableException => CentralAuditFailureClass.Failed(HcmAuditReasons.ProtectedFieldUnreadable),
            HcmWriteConflictException or HcmStoreUnavailableException or OperationCanceledException when isSystemCommand => CentralAuditFailureClass.NotRecorded,

            // The work may be stored, so a row that says "failed" could be wrong. The job writes what it knows to its log.
            HcmCommitResultUnknownException when isSystemCommand => CentralAuditFailureClass.NotRecorded,
            HcmWriteConflictException => CentralAuditFailureClass.Failed(HcmAuditReasons.Conflict),
            not null => CentralAuditFailureClass.Failed(HcmAuditReasons.Unexpected),
            null => ClassifyAnswer(response as IResponse, isSystemCommand)
        };

    private static CentralAuditFailureClass ClassifyAnswer(IResponse? response, bool isSystemCommand)
        => response?.StatusCode switch
        {
            400 => CentralAuditFailureClass.NotRecorded,
            403 or 404 => CentralAuditFailureClass.Denied(HcmAuditReasons.AccessRefused),
            409 or 503 when isSystemCommand => CentralAuditFailureClass.NotRecorded,
            409 when response.Errors?.Contains(HcmResponseCodes.SubmitNotEnabled, StringComparer.Ordinal) == true
                => CentralAuditFailureClass.Failed(HcmAuditReasons.SubmitNotEnabled),
            409 => CentralAuditFailureClass.Failed(HcmAuditReasons.Conflict),
            503 => CentralAuditFailureClass.Failed(HcmAuditReasons.DependencyUnavailable),
            _ => CentralAuditFailureClass.Failed(HcmAuditReasons.Unexpected)
        };
}
