using Diten.Platform.Domain.Entities.Workflow;
using Diten.Platform.Domain.Repositories;

namespace Diten.Platform.Application.Features.Workflow;

/// <summary>
/// MOD-0023-FU06 (DL-3, AC-13) — what the read models say about restricted content: whether the instance's template is
/// restricted (<c>restrictedContent</c>) and the fixed reason code list its decisions may name (<c>reasonCodes</c>, from the
/// template version the instance is pinned to). A template that is not restricted answers <c>false</c> and an empty list.
/// </summary>
public sealed record WorkflowRestrictedContentView(bool RestrictedContent, IReadOnlyList<string> ReasonCodes)
{
    public static WorkflowRestrictedContentView NotRestricted { get; } = new(false, []);
}

/// <summary>
/// MOD-0023-FU06 (DL-3, AC-13) — reads the restricted-content flag and reason code list for the instance / task read models.
/// Tenant isolation comes from the tenant-scoped repositories. Each template and each version is read once per call.
/// <para>The flag is the template's <see cref="WorkflowTemplate.RestrictedContent"/>. Only a restricted template's version
/// carries reason codes (the catalog refuses them on any other entry), so a pinned version that carries codes is also read as
/// restricted: when the template itself cannot be read the answer leans to "restricted", never to "free text allowed".</para>
/// <para>A task whose instance is soft-deleted reads the flag and codes of that instance's template and pinned version, as a
/// live one does. Only a task whose instance row is not in this tenant at all is read as restricted with an empty reason code
/// list: its template cannot be known, so it leans to "restricted" and no reason code is invented.</para>
/// </summary>
public static class WorkflowRestrictedContentReads
{
    // A task whose instance row is not in this tenant: restricted, with no reason code (none is invented).
    private static readonly WorkflowRestrictedContentView UnreadableInstance = new(true, []);

    public static async Task<WorkflowRestrictedContentView> ForInstanceAsync(
        WorkflowInstance instance,
        IWorkflowTemplateRepository templates,
        IWorkflowTemplateVersionRepository versions,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(instance);
        return (await ForInstancesAsync([instance], templates, versions, ct))[instance.Id];
    }

    /// <summary>The view of every given instance, keyed by instance id.</summary>
    public static async Task<IReadOnlyDictionary<Guid, WorkflowRestrictedContentView>> ForInstancesAsync(
        IReadOnlyCollection<WorkflowInstance> instances,
        IWorkflowTemplateRepository templates,
        IWorkflowTemplateVersionRepository versions,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(instances);
        ArgumentNullException.ThrowIfNull(templates);
        ArgumentNullException.ThrowIfNull(versions);

        var templateById = new Dictionary<Guid, WorkflowTemplate?>();
        var versionById = new Dictionary<Guid, WorkflowTemplateVersion?>();
        var result = new Dictionary<Guid, WorkflowRestrictedContentView>();
        foreach (var instance in instances)
        {
            var templateId = TemplateIdOf(instance);
            if (!templateById.TryGetValue(templateId, out var template))
            {
                template = templateId == Guid.Empty ? null : await templates.GetByIdAsync(templateId, ct);
                templateById[templateId] = template;
            }

            WorkflowTemplateVersion? version = null;
            if (instance.TemplateVersionId is { } versionId && !versionById.TryGetValue(versionId, out version))
            {
                version = await versions.GetByIdAsync(versionId, ct);
                versionById[versionId] = version;
            }

            result[instance.Id] = Resolve(templateId, template, version);
        }

        return result;
    }

    /// <summary>The view of every given task, keyed by task id (through the task's instance).</summary>
    public static async Task<IReadOnlyDictionary<Guid, WorkflowRestrictedContentView>> ForTasksAsync(
        IReadOnlyCollection<ApprovalTask> tasks,
        IWorkflowInstanceRepository instances,
        IWorkflowTemplateRepository templates,
        IWorkflowTemplateVersionRepository versions,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(tasks);
        ArgumentNullException.ThrowIfNull(instances);

        var result = new Dictionary<Guid, WorkflowRestrictedContentView>();
        if (tasks.Count == 0)
        {
            return result;
        }

        var instanceIds = tasks.Select(t => t.WorkflowInstanceId).Distinct().ToList();
        var rows = (await instances.ListByIdsAsync(instanceIds, ct)).ToList();

        // A soft-deleted instance still names its template: only the ids the live read did not find are read again with
        // the deleted rows of this tenant included. Only the flag and the codes come from that row, nothing else.
        var live = rows.Select(x => x.Id).ToHashSet();
        var missing = instanceIds.Where(id => !live.Contains(id)).ToList();
        if (missing.Count > 0)
        {
            var wanted = missing.ToHashSet();
            rows.AddRange((await instances.ListByIdsAllRowsAsync(missing, ct)).Where(x => wanted.Contains(x.Id)));
        }

        var byInstance = await ForInstancesAsync(rows, templates, versions, ct);
        foreach (var task in tasks)
        {
            result[task.Id] = byInstance.TryGetValue(task.WorkflowInstanceId, out var view)
                ? view
                : UnreadableInstance;
        }

        return result;
    }

    /// <summary>The view from the template and the instance's pinned version. A version of another template is ignored.</summary>
    public static WorkflowRestrictedContentView Resolve(
        Guid templateId,
        WorkflowTemplate? template,
        WorkflowTemplateVersion? version)
    {
        var reasonCodes = version is not null && version.TemplateId == templateId ? version.ReasonCodes ?? [] : [];
        var restricted = template?.RestrictedContent == true || reasonCodes.Count > 0;
        return restricted
            ? new WorkflowRestrictedContentView(true, reasonCodes.ToList())
            : WorkflowRestrictedContentView.NotRestricted;
    }

    // The same template id rule as the instance read model (WorkflowDefinitionMapper.ToInstance).
    private static Guid TemplateIdOf(WorkflowInstance instance)
        => instance.TemplateId == Guid.Empty ? instance.WorkflowTemplateId : instance.TemplateId;
}
