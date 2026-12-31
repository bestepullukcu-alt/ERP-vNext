using System.Text.Json;
using System.Text.RegularExpressions;

namespace Diten.Platform.Application.Features.Workflow.Validators;

/// <summary>
/// MOD-0023-FU06 (DL-2, AC-10) — what a RESTRICTED-content template's definition may say, checked when its version is
/// published (and when the catalog is loaded, so a bad entry never reaches a tenant).
///
/// <para>A restricted approval is a plain "named users decide" step: no time limit or escalation (<c>sla</c>), no FU05
/// routing (<c>role:</c> / <c>manager:</c> candidates, <c>when</c>, <c>decision</c>, parallel / branch constructs), and no
/// signature, comment or evidence requirement (and no "a rejection must say why" option). Anything the check cannot read as
/// one of those is left alone; anything it reads as one of them is a violation.</para>
///
/// <para>Violations are PLACES (<c>stages[0].steps[1].sla</c>), built from the structure and fixed key names only — never a
/// value from the definition — so the answer to a rejected publish can be shown and logged.</para>
/// </summary>
public static class RestrictedWorkflowDefinitionRules
{
    /// <summary>Keys no restricted definition may carry at any depth (a JSON null counts as absent).</summary>
    private static readonly string[] ForbiddenKeys = ["sla", "decision", "when", "parallel", "branches"];

    /// <summary>Requirement flags that must not be switched on.</summary>
    private static readonly string[] ForbiddenRequirementFlags = ["commentRequired", "evidenceRequired", "signatureRequired"];

    private static readonly string[] ForbiddenCandidatePrefixes = ["role:", "manager:"];

    private static readonly Regex ReasonCodeShape = new("^[A-Za-z0-9][A-Za-z0-9._-]{0,63}$", RegexOptions.CultureInvariant);

    public const int MaxReasonCodes = 64;

    /// <summary>The places in the definition JSON a restricted definition may not use; empty = acceptable. Text that is not
    /// JSON is not this check's business (publish refuses it before): it returns no violation.</summary>
    public static IReadOnlyList<string> Violations(string definitionJson)
    {
        var found = new List<string>();
        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(definitionJson);
        }
        catch (JsonException)
        {
            return found;
        }

        using (document)
        {
            var root = document.RootElement;
            ScanForbiddenKeys(root, "$", found);

            if (root.ValueKind == JsonValueKind.Object
                && root.TryGetProperty("options", out var options)
                && options.ValueKind == JsonValueKind.Object
                && IsOn(options, "rejectCommentRequired"))
            {
                found.Add("options.rejectCommentRequired");
            }

            if (root.ValueKind == JsonValueKind.Object
                && root.TryGetProperty("stages", out var stages)
                && stages.ValueKind == JsonValueKind.Array)
            {
                var stageIndex = 0;
                foreach (var stage in stages.EnumerateArray())
                {
                    if (stage.ValueKind == JsonValueKind.Object
                        && stage.TryGetProperty("steps", out var steps)
                        && steps.ValueKind == JsonValueKind.Array)
                    {
                        var stepIndex = 0;
                        foreach (var step in steps.EnumerateArray())
                        {
                            ScanStep(step, $"stages[{stageIndex}].steps[{stepIndex}]", found);
                            stepIndex++;
                        }
                    }

                    stageIndex++;
                }
            }
        }

        return found.Distinct(StringComparer.Ordinal).ToList();
    }

    /// <summary>The problems with a restricted template's reason code list; empty = acceptable. The list is required (at
    /// least one code), at most <see cref="MaxReasonCodes"/>, each a short code of letters, digits, dot, underscore, hyphen,
    /// no code twice (ordinal).</summary>
    public static IReadOnlyList<string> ReasonCodeViolations(IReadOnlyList<string>? reasonCodes)
    {
        var found = new List<string>();
        if (reasonCodes is null || reasonCodes.Count == 0)
        {
            found.Add("reasonCodes");
            return found;
        }

        if (reasonCodes.Count > MaxReasonCodes)
        {
            found.Add("reasonCodes");
        }

        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (var i = 0; i < reasonCodes.Count; i++)
        {
            var code = reasonCodes[i];
            if (code is null || !ReasonCodeShape.IsMatch(code) || !seen.Add(code))
            {
                found.Add($"reasonCodes[{i}]");
            }
        }

        return found;
    }

    private static void ScanStep(JsonElement step, string path, List<string> found)
    {
        if (step.ValueKind != JsonValueKind.Object)
        {
            return;
        }

        if (step.TryGetProperty("requirements", out var requirements) && requirements.ValueKind == JsonValueKind.Object)
        {
            foreach (var flag in ForbiddenRequirementFlags)
            {
                if (IsOn(requirements, flag))
                {
                    found.Add($"{path}.requirements.{flag}");
                }
            }

            if (requirements.TryGetProperty("signatureMeaning", out var meaning)
                && meaning.ValueKind is not (JsonValueKind.Null or JsonValueKind.Undefined))
            {
                found.Add($"{path}.requirements.signatureMeaning");
            }
        }

        if (step.TryGetProperty("assignment", out var assignment)
            && assignment.ValueKind == JsonValueKind.Object
            && assignment.TryGetProperty("candidatePrincipalIds", out var candidates)
            && candidates.ValueKind == JsonValueKind.Array)
        {
            var index = 0;
            foreach (var candidate in candidates.EnumerateArray())
            {
                if (candidate.ValueKind == JsonValueKind.String
                    && candidate.GetString() is { } text
                    && ForbiddenCandidatePrefixes.Any(prefix => text.TrimStart().StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
                {
                    found.Add($"{path}.assignment.candidatePrincipalIds[{index}]");
                }

                index++;
            }
        }
    }

    private static void ScanForbiddenKeys(JsonElement element, string path, List<string> found)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    var child = $"{path}.{SegmentOf(property.Name)}";
                    if (property.Value.ValueKind != JsonValueKind.Null
                        && ForbiddenKeys.Contains(property.Name, StringComparer.Ordinal))
                    {
                        found.Add(PlaceOf(child));
                    }
                    else
                    {
                        ScanForbiddenKeys(property.Value, child, found);
                    }
                }

                break;
            case JsonValueKind.Array:
                var index = 0;
                foreach (var item in element.EnumerateArray())
                {
                    ScanForbiddenKeys(item, $"{path}[{index}]", found);
                    index++;
                }

                break;
        }
    }

    /// <summary>The place without the "$." root marker.</summary>
    private static string PlaceOf(string path) => path.StartsWith("$.", StringComparison.Ordinal) ? path[2..] : path;

    /// <summary>The names the definition schema itself defines (and the forbidden keys) appear in a place as they are; any
    /// other property name — the definition's own invention, possibly personal data — is shown as <c>*</c>, so a violation
    /// never repeats text from the definition.</summary>
    private static string SegmentOf(string propertyName) =>
        KnownSegments.Contains(propertyName, StringComparer.Ordinal) ? propertyName : "*";

    private static readonly string[] KnownSegments =
        ["stages", "steps", "assignment", "requirements", "options", "candidatePrincipalIds", .. ForbiddenKeys];

    private static bool IsOn(JsonElement source, string property) =>
        source.TryGetProperty(property, out var value)
        && (value.ValueKind == JsonValueKind.True
            || (value.ValueKind == JsonValueKind.String && bool.TryParse(value.GetString(), out var parsed) && parsed));
}
