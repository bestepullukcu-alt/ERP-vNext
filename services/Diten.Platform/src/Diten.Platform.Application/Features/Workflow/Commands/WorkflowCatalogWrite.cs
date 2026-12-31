namespace Diten.Platform.Application.Features.Workflow.Commands;

/// <summary>
/// MOD-0023-FU06 (DL-2) — the ONE channel through which a definition write says "this comes from the product catalog". Only
/// <c>--ensure-workflow-templates</c> builds one; the tenant API controller cannot (the type and the command property are
/// <c>internal</c> to the Application assembly, and no request field can carry it), and an architecture test pins that no
/// other source file names it. The catalog is the only writer of a restricted template's flag and of the reason code list.
/// </summary>
/// <param name="RestrictedContent">The catalog entry's restricted flag: set on create, and checked against the stored
/// template on publish (it can never be changed afterwards).</param>
/// <param name="ReasonCodes">The entry's fixed reason code list (publish only; empty for a template that is not restricted).</param>
internal sealed record WorkflowCatalogWrite(bool RestrictedContent, IReadOnlyList<string> ReasonCodes);
