using System.Reflection;
using Diten.Web.Controllers;
using Diten.Web.Models.TaskTypes;
using Xunit;

namespace Diten.Web.Tests.Controllers;

/// <summary>
/// MOD-0040-FU02 DL-4 (AC-83, the form step; Q-25 B; sabotage S-135) — how the task type CREATE form treats its code
/// input, decided from the code preview's answer by the controller's private static helper.
///
/// <para>Modelled on <see cref="TaskTypeConcurrencyFormTests"/>: asserted against the REAL helper and the real payload
/// builders by reflection, never a copy of the rule.</para>
/// </summary>
public sealed class TaskTypeRecordCodeFormTests
{
    private static TaskTypeCodeFormState State(int statusCode, string? reasonCode, string? suggestedCode)
    {
        var method = typeof(TaskTypesController).GetMethod("ToCodeFormState", BindingFlags.NonPublic | BindingFlags.Static);
        Assert.NotNull(method);
        return Assert.IsType<TaskTypeCodeFormState>(method!.Invoke(null, [statusCode, reasonCode, suggestedCode]));
    }

    private static object? CreatePayloadValue(TaskTypeEditViewModel model, string property)
    {
        var method = typeof(TaskTypesController).GetMethod("ToCreatePayload", BindingFlags.NonPublic | BindingFlags.Static);
        Assert.NotNull(method);
        var payload = method!.Invoke(null, [model])!;
        var prop = payload.GetType().GetProperty(property);
        Assert.NotNull(prop);
        return prop!.GetValue(payload);
    }

    [Theory]
    [InlineData("GROUP_PREFIX_MISSING")]
    [InlineData("GROUP_PREFIX_MISMATCH")]
    public void AC83_without_a_usable_group_prefix_the_code_is_required_with_no_placeholder_and_the_warning(string reasonCode)
    {
        // The preview may still carry a body; a refused preview never offers a code.
        var state = State(409, reasonCode, "GMG-TTY-000001");

        Assert.True(state.CodeRequired);
        Assert.Null(state.Placeholder);
        Assert.Equal("RecordCodeManualRequired", state.WarningKey);
    }

    [Fact]
    public void AC83_a_preview_that_answers_makes_the_code_optional_and_the_suggestion_the_placeholder()
    {
        var state = State(200, null, "GMG-TTY-000001");

        Assert.False(state.CodeRequired);
        Assert.Equal("GMG-TTY-000001", state.Placeholder);
        Assert.Null(state.WarningKey);
    }

    [Theory]
    [InlineData(503, "RECORD_CODE_UNAVAILABLE")]
    [InlineData(403, "RECORD_CODE_PERMISSION_MISSING")]
    [InlineData(403, "RECORD_CODE_TENANT_NOT_ACTIVE")]
    [InlineData(409, "RECORD_CODE_IMMUTABLE")]
    [InlineData(500, null)]
    [InlineData(0, null)]
    public void AC83_any_other_answer_leaves_the_code_optional_with_no_placeholder(int statusCode, string? reasonCode)
    {
        var state = State(statusCode, reasonCode, "GMG-TTY-000001");

        Assert.False(state.CodeRequired);
        Assert.Null(state.Placeholder);
        Assert.Null(state.WarningKey);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(404)]
    public void AC83_the_group_prefix_codes_count_only_on_a_409(int statusCode)
    {
        // The rule is the preview's refusal, not a word in some other body.
        Assert.False(State(statusCode, "GROUP_PREFIX_MISSING", null).CodeRequired);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AC83_a_200_without_a_suggestion_shows_no_placeholder(string? suggestedCode)
    {
        var state = State(200, null, suggestedCode);

        Assert.False(state.CodeRequired);
        Assert.Null(state.Placeholder);
    }

    [Fact]
    public void AC83_the_warning_key_exists_in_all_seven_languages()
    {
        var key = State(409, "GROUP_PREFIX_MISSING", null).WarningKey!;

        foreach (var language in new[] { "en", "tr", "fr", "es", "zh", "ar", "ru" })
        {
            var path = Path.Combine(RepoRoot(), "frontend", "Diten.Web", "Resources", "Views", "Tasks", "TaskTypes",
                $"TaskTypesIndex.{language}.resx");
            var values = System.Xml.Linq.XDocument.Load(path).Root!
                .Elements("data")
                .ToDictionary(e => (string)e.Attribute("name")!, e => (string?)e.Element("value") ?? string.Empty, StringComparer.Ordinal);
            Assert.True(values.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value), $"{language}:{key} missing");
        }
    }

    [Fact]
    public void AC83_a_blank_code_is_sent_as_null_and_takes_no_reason_with_it()
    {
        var model = new TaskTypeEditViewModel { Code = "  ", Name = "No code", CodeReason = "A reason nobody asked for" };

        Assert.Null(CreatePayloadValue(model, "code"));
        Assert.Null(CreatePayloadValue(model, "codeReason"));
    }

    [Fact]
    public void AC83_a_typed_code_travels_with_its_reason()
    {
        var model = new TaskTypeEditViewModel { Code = "denetim", Name = "Typed", CodeReason = "Ekip kısaltması kullanılıyor" };

        Assert.Equal("denetim", CreatePayloadValue(model, "code"));
        Assert.Equal("Ekip kısaltması kullanılıyor", CreatePayloadValue(model, "codeReason"));
    }

    [Fact]
    public void AC83_the_code_change_payload_carries_the_code_and_version_the_page_was_drawn_with()
    {
        var method = typeof(TaskTypesController).GetMethod("ToCodeChangePayload", BindingFlags.NonPublic | BindingFlags.Static);
        Assert.NotNull(method);
        var payload = method!.Invoke(null,
        [
            new TaskTypeCodeChangeForm
            {
                ExpectedCurrentCode = "GMG-TTY-000001", NewCode = "denetim", Reason = "Ekip kısaltmasına geçildi", ExpectedVersion = 4
            }
        ])!;

        object? Value(string name) => payload.GetType().GetProperty(name)!.GetValue(payload);
        Assert.Equal("GMG-TTY-000001", Value("expectedCurrentCode"));
        Assert.Equal("denetim", Value("newCode"));
        Assert.Equal("Ekip kısaltmasına geçildi", Value("reason"));
        Assert.Equal(4, Value("expectedVersion"));
    }

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "frontend", "Diten.Web", "Resources")))
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? throw new InvalidOperationException("Repository root not found.");
    }
}
