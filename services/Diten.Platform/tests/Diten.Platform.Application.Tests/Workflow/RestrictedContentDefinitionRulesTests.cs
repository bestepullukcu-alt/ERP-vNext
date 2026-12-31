using System.Text.Json.Nodes;
using Diten.Platform.Application.Features.Workflow.Operations;
using Diten.Platform.Application.Features.Workflow.Validators;
using Xunit;

namespace Diten.Platform.Application.Tests.Workflow;

/// <summary>
/// MOD-0023-FU06 DL-2 (AC-10, AC-7 catalog shape) — what a restricted template's definition may say, and what a catalog entry
/// must carry to be restricted. Pure: no database.
/// </summary>
public sealed class RestrictedContentDefinitionRulesTests
{
    private const string Clean = """
        {"stages":[{"code":"review","name":"Review","steps":[{"code":"approve","name":"Approve","type":"approval",
         "assignment":{"candidatePrincipalIds":["user:11111111-1111-1111-1111-111111111111"]},
         "requirements":{"commentRequired":false,"evidenceRequired":false,"signatureRequired":false}}]}]}
        """;

    [Fact(DisplayName = "[MOD-0023-FU06:AC-10] A plain named user definition is acceptable")]
    public void A_plain_named_user_definition_is_acceptable()
    {
        Assert.Empty(RestrictedWorkflowDefinitionRules.Violations(Clean));
        Assert.Empty(RestrictedWorkflowDefinitionRules.Violations(
            """{"stages":[{"code":"s","steps":[{"code":"a","name":"A","type":"approval"}]}]}"""));
    }

    // [MOD-0023-FU06:AC-10] each thing a restricted definition may not carry is named (by place), one by one.
    [Theory(DisplayName = "[MOD-0023-FU06:AC-10] Each forbidden element is refused and named by place")]
    [InlineData("""{"stages":[{"code":"s","steps":[{"code":"a","sla":{"dueInMinutes":60}}]}]}""", "stages[0].steps[0].sla")]
    [InlineData("""{"stages":[{"code":"s","steps":[{"code":"a","sla":{"escalationPrincipalIds":["user:x"]}}]}]}""", "stages[0].steps[0].sla")]
    [InlineData("""{"stages":[{"code":"s","steps":[{"code":"a","assignment":{"candidatePrincipalIds":["role:hr"]}}]}]}""", "stages[0].steps[0].assignment.candidatePrincipalIds[0]")]
    [InlineData("""{"stages":[{"code":"s","steps":[{"code":"a","assignment":{"candidatePrincipalIds":["user:u","Manager:requester"]}}]}]}""", "stages[0].steps[0].assignment.candidatePrincipalIds[1]")]
    [InlineData("""{"stages":[{"code":"s","steps":[{"code":"a","assignment":{"candidatePrincipalIds":["manager:requester:2"]}}]}]}""", "stages[0].steps[0].assignment.candidatePrincipalIds[0]")]
    [InlineData("""{"stages":[{"code":"s","steps":[{"code":"a","when":"amount > 5"}]}]}""", "stages[0].steps[0].when")]
    [InlineData("""{"stages":[{"code":"s","when":"amount > 5","steps":[{"code":"a"}]}]}""", "stages[0].when")]
    [InlineData("""{"stages":[{"code":"s","steps":[{"code":"a","decision":{"mode":"all"}}]}]}""", "stages[0].steps[0].decision")]
    [InlineData("""{"stages":[{"code":"s","steps":[{"code":"a","parallel":[{"code":"b"}]}]}]}""", "stages[0].steps[0].parallel")]
    [InlineData("""{"stages":[{"code":"s","branches":[{"code":"b"}],"steps":[{"code":"a"}]}]}""", "stages[0].branches")]
    [InlineData("""{"stages":[{"code":"s","steps":[{"code":"a","requirements":{"commentRequired":true}}]}]}""", "stages[0].steps[0].requirements.commentRequired")]
    [InlineData("""{"stages":[{"code":"s","steps":[{"code":"a","requirements":{"commentRequired":"true"}}]}]}""", "stages[0].steps[0].requirements.commentRequired")]
    [InlineData("""{"stages":[{"code":"s","steps":[{"code":"a","requirements":{"evidenceRequired":true}}]}]}""", "stages[0].steps[0].requirements.evidenceRequired")]
    [InlineData("""{"stages":[{"code":"s","steps":[{"code":"a","requirements":{"signatureRequired":true,"signatureMeaning":"approve"}}]}]}""", "stages[0].steps[0].requirements.signatureRequired")]
    [InlineData("""{"stages":[{"code":"s","steps":[{"code":"a","requirements":{"signatureMeaning":"approve"}}]}]}""", "stages[0].steps[0].requirements.signatureMeaning")]
    [InlineData("""{"options":{"rejectCommentRequired":true},"stages":[{"code":"s","steps":[{"code":"a"}]}]}""", "options.rejectCommentRequired")]
    public void Each_forbidden_element_is_refused_and_named_by_place(string definition, string place)
    {
        Assert.Contains(place, RestrictedWorkflowDefinitionRules.Violations(definition));
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-10] A violation never repeats text from the definition")]
    public void A_violation_never_repeats_text_from_the_definition()
    {
        // The invented property names and values (could be personal data) are not echoed: a place names only the schema's own words.
        const string secret = "ada.lovelace@example.test";
        var definition = """{"stages":[{"code":"s","steps":[{"code":"a","extra":{"SECRET":{"sla":{"dueInMinutes":1}}},"assignment":{"candidatePrincipalIds":["role:SECRET"]}}]}]}"""
            .Replace("SECRET", secret);

        var violations = RestrictedWorkflowDefinitionRules.Violations(definition);

        Assert.NotEmpty(violations);
        Assert.All(violations, place => Assert.DoesNotContain(secret, place, StringComparison.OrdinalIgnoreCase));
        Assert.Contains("stages[0].steps[0].*.*.sla", violations);
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-10] A forbidden key holding null or false is not a violation")]
    public void A_forbidden_key_holding_null_or_false_is_not_a_violation()
    {
        Assert.Empty(RestrictedWorkflowDefinitionRules.Violations(
            """{"stages":[{"code":"s","steps":[{"code":"a","sla":null,"requirements":{"commentRequired":false,"signatureMeaning":null}}]}],"options":{"rejectCommentRequired":false}}"""));
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-10] Text that is not JSON is left to the publishs own 400")]
    public void Text_that_is_not_JSON_is_left_to_the_publishs_own_400()
    {
        Assert.Empty(RestrictedWorkflowDefinitionRules.Violations("{ not json"));
    }

    [Theory(DisplayName = "[MOD-0023-FU06:AC-7] A restricted template needs a reason code list")]
    [InlineData(null)]
    [InlineData("")]
    public void A_restricted_template_needs_a_reason_code_list(string? marker)
    {
        IReadOnlyList<string>? codes = marker is null ? null : [];
        Assert.Equal(["reasonCodes"], RestrictedWorkflowDefinitionRules.ReasonCodeViolations(codes));
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-7] Reason codes are short distinct codes")]
    public void Reason_codes_are_short_distinct_codes()
    {
        Assert.Empty(RestrictedWorkflowDefinitionRules.ReasonCodeViolations(["WITHDRAWN", "DATA_ENTRY_ERROR", "a.b-c"]));
        Assert.Equal(["reasonCodes[1]"], RestrictedWorkflowDefinitionRules.ReasonCodeViolations(["A", "A"]));
        Assert.Equal(["reasonCodes[0]"], RestrictedWorkflowDefinitionRules.ReasonCodeViolations(["has space"]));
        Assert.Equal(["reasonCodes[0]"], RestrictedWorkflowDefinitionRules.ReasonCodeViolations([" A"]));
        Assert.Equal(["reasonCodes[0]"], RestrictedWorkflowDefinitionRules.ReasonCodeViolations([new string('A', 65)]));
        Assert.Equal(["reasonCodes"], RestrictedWorkflowDefinitionRules.ReasonCodeViolations(
            Enumerable.Range(0, RestrictedWorkflowDefinitionRules.MaxReasonCodes + 1).Select(i => $"C{i}").ToList()));
    }

    // ── the catalog file: an entry is restricted only with a valid list and a definition the rules accept ──────────

    [Fact(DisplayName = "[MOD-0023-FU06:AC-7] A catalog entry carries the restricted flag and the fixed list")]
    public void A_catalog_entry_carries_the_restricted_flag_and_the_fixed_list()
    {
        var catalog = LoadCatalog(Entry("R-1", restricted: true, reasonCodes: ["WITHDRAWN", "DATA_ENTRY_ERROR"]), Entry("P-1", restricted: false));

        var restricted = catalog.Templates.Single(t => t.TemplateCode == "R-1");
        Assert.True(restricted.RestrictedContent);
        Assert.Equal(["WITHDRAWN", "DATA_ENTRY_ERROR"], restricted.ReasonCodes);
        Assert.True(restricted.MatchesReasonCodes(["WITHDRAWN", "DATA_ENTRY_ERROR"]));
        Assert.False(restricted.MatchesReasonCodes(["DATA_ENTRY_ERROR", "WITHDRAWN"])); // the order is part of the list
        Assert.False(restricted.MatchesReasonCodes([]));

        var plain = catalog.Templates.Single(t => t.TemplateCode == "P-1");
        Assert.False(plain.RestrictedContent);
        Assert.Empty(plain.ReasonCodes);
        Assert.True(plain.MatchesReasonCodes(null));
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-7] The shipped catalog entries are not restricted here")]
    public void The_shipped_catalog_entries_are_not_restricted_here()
    {
        // The hire-onboarding entry is the next work package's (plan Ek-6); an entry without the new keys loads as before.
        var shipped = WorkflowTemplateCatalog.Load(Path.Combine(AppContext.BaseDirectory, WorkflowTemplateCatalog.RelativePath));

        Assert.All(shipped.Templates.Where(t => !t.RestrictedContent), t => Assert.Empty(t.ReasonCodes));
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-10] A restricted entry with a definition the rules refuse stops the load")]
    public void A_restricted_entry_with_a_definition_the_rules_refuse_stops_the_load()
    {
        var failure = Assert.Throws<InvalidDataException>(() => LoadCatalog(
            Entry("R-BAD", restricted: true, reasonCodes: ["X"], stepExtra: """, "sla": {"dueInMinutes": 30}""")));

        Assert.Contains("R-BAD", failure.Message);
        Assert.Contains("stages[0].steps[0].sla", failure.Message);
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-7] A restricted entry without a list and a plain entry with one stop the load")]
    public void A_restricted_entry_without_a_list_and_a_plain_entry_with_one_stop_the_load()
    {
        Assert.Throws<InvalidDataException>(() => LoadCatalog(Entry("R-NOLIST", restricted: true, reasonCodes: null)));
        Assert.Throws<InvalidDataException>(() => LoadCatalog(Entry("P-LIST", restricted: false, reasonCodes: ["X"])));
        Assert.Throws<InvalidDataException>(() => LoadCatalog(Entry("R-DUP", restricted: true, reasonCodes: ["X", "X"])));
    }

    /// <summary>One catalog entry as a JSON object (the test's own entry: the product catalog is not touched).</summary>
    internal static JsonObject Entry(string code, bool restricted, string[]? reasonCodes = null, string stepExtra = "")
    {
        var entry = new JsonObject
        {
            ["templateCode"] = code,
            ["name"] = code + " name",
            ["schemaVersion"] = "1.0",
            ["expressionVersion"] = "1.0"
        };
        if (restricted)
        {
            entry["restrictedContent"] = true;
        }

        if (reasonCodes is not null)
        {
            entry["reasonCodes"] = new JsonArray(reasonCodes.Select(c => (JsonNode)JsonValue.Create(c)!).ToArray());
        }

        var step = "{\"code\":\"approve\",\"name\":\"Approve\",\"type\":\"approval\"" + stepExtra + "}";
        entry["definition"] = JsonNode.Parse("{\"stages\":[{\"code\":\"review\",\"name\":\"Review\",\"steps\":[" + step + "]}]}");
        return entry;
    }

    internal static WorkflowTemplateCatalog LoadCatalog(params JsonObject[] entries)
    {
        var path = Path.Combine(Path.GetTempPath(), "fu06-catalog-" + Guid.NewGuid().ToString("N") + ".json");
        try
        {
            File.WriteAllText(path, new JsonObject { ["catalogVersion"] = 1, ["templates"] = new JsonArray(entries.Select(e => (JsonNode)e).ToArray()) }.ToJsonString());
            return WorkflowTemplateCatalog.Load(path);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
