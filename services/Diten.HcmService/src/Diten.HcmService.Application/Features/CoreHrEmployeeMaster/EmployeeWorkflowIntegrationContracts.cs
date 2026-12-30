namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

public interface IWorkflowStartClient
{
    Task<WorkflowStartClientResult> StartAsync(WorkflowStartClientRequest request, CancellationToken cancellationToken);
}

public sealed record WorkflowStartClientRequest(
    string DefinitionKey,
    string SubjectModule,
    string SubjectType,
    Guid SubjectId,
    string BusinessKey,
    string RequestedDecisionMode,
    WorkflowCallbackContract Callback,
    IReadOnlyDictionary<string, string> Metadata,
    string IdempotencyKey);

public sealed record WorkflowCallbackContract(
    string Type,
    string EventName);

public sealed record WorkflowStartClientResult(
    bool IsSuccessful,
    int StatusCode,
    Guid? WorkflowInstanceId,
    string? DefinitionKey,
    int? DefinitionVersion,
    string? Status,
    string? ETag,
    string? ReasonCode)
{
    public static WorkflowStartClientResult Success(
        int statusCode,
        Guid workflowInstanceId,
        string definitionKey,
        int definitionVersion,
        string status,
        string? etag)
        => new(true, statusCode, workflowInstanceId, definitionKey, definitionVersion, status, etag, null);

    public static WorkflowStartClientResult Failed(int statusCode, string reasonCode)
        => new(false, statusCode, null, null, null, null, null, reasonCode);
}
