using System.Diagnostics;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using static Diten.Web.Tests.Controllers.KnowledgeGateway;

namespace Diten.Web.Tests.Controllers;

/// <summary>
/// MOD-0162-FU06 DL-3 (AC-21, K-FU06-25) — "can be shown to doctors" on the content form: what is drawn, what goes to CRM and
/// what a failed save keeps. The clearing itself is form.js: <see cref="KnowledgeFormHcpFacingScriptTests"/>.
/// </summary>
public sealed class KnowledgeFormHcpFacingTests(WebApplicationFactory<Program> factory)
    : KnowledgeWebHost(factory), IClassFixture<WebApplicationFactory<Program>>
{
    private const string Create = "/CRM/Knowledge/Create";
    private static readonly (int, string[]) Down = (503, ["knowledge_file_dependency_unavailable", "The document system is not available."]);

    [Theory]
    [InlineData("auto")]
    [InlineData("yes")]
    [InlineData("no")]
    public async Task The_stored_value_is_drawn_and_the_options_come_from_the_contract(string stored)
    {
        Gateway.Setting = stored;
        Gateway.HcpFacingSettings = ["no", "yes", "auto", "later"]; // a value this web build has no label for

        var form = await EditAsync();

        Assert.Equal((stored, "", false), (form["HcpFacingSetting"], form["HcpFacingState"], form.Shows("hcpFacingReconfirm")));
        Assert.Equal(["", "no", "yes", "auto", "later"], form.Options("HcpFacingSetting").Select(o => o.Value));
        Assert.Equal(["No", "Yes", "Automatic (by MLR approval)", "later"], form.Options("HcpFacingSetting").Skip(1).Select(o => o.Label));
    }

    [Fact]
    public async Task Create_starts_automatic_without_a_pinned_row_and_without_the_repin_box()
    {
        var form = await OpenAsync(Create);

        Assert.Equal(("auto", ""), (form["HcpFacingSetting"], form["HcpFacingState"]));
        Assert.False(form.Has("RepinFileVersion"));
        Assert.False(form.Shows("pinnedFileVersion") || form.Shows("fileVersionNotPinned"));
    }

    [Theory]
    [InlineData("auto")]
    [InlineData("yes")]
    [InlineData("no")]
    public async Task Untouched_setting_is_not_sent_to_crm(string stored)
    {
        Gateway.Setting = stored;
        var form = await EditAsync();
        form["ContentTitle"] = "Changed";

        var sent = await SaveAsync(form);

        Assert.Equal("Changed", sent.GetProperty("contentTitle").GetString());
        Assert.Equal(JsonValueKind.Null, sent.GetProperty("hcpFacingSetting").ValueKind);
        Assert.False(sent.GetProperty("repinFileVersion").GetBoolean());
        Assert.False(sent.TryGetProperty("hcpFacingState", out _)); // the companion never leaves the web tier
    }

    // ---------- a failed save (W-1 … W-3) ----------

    [Theory]
    [InlineData("auto", "no")]
    [InlineData("yes", "auto")]
    [InlineData("no", "yes")]
    public async Task Failed_save_keeps_author_choice(string chosen, string stored)
    {
        Gateway.Setting = stored;
        Gateway.Refuse = Down;

        var again = await FailAsync((await EditAsync()).Choose(chosen));

        Assert.Equal((chosen, "chosen"), (again["HcpFacingSetting"], again["HcpFacingState"]));
        Assert.Equal(chosen, Setting(Assert.Single(Gateway.Writes)));
        Assert.Equal(chosen, Setting(await SaveAsync(again)));
    }

    [Theory]
    [InlineData("web")]
    [InlineData("400")]
    [InlineData("no-answer")]
    public async Task Every_kind_of_failed_save_keeps_author_choice(string failure)
    {
        Gateway.Refuse = failure == "400" ? (400, ["Something is wrong."]) : (0, []);
        var form = (await EditAsync()).Choose("yes");
        if (failure == "web")
        {
            form["ContentTitle"] = "";
        }

        var again = await FailAsync(form);

        Assert.Equal(failure == "web" ? 0 : 1, Gateway.Writes.Count);
        Assert.Equal(("yes", "chosen"), (again["HcpFacingSetting"], again["HcpFacingState"]));
        again["ContentTitle"] = "Title";
        Assert.Equal("yes", Setting(await SaveAsync(again)));
    }

    [Fact]
    public async Task Failed_create_keeps_author_choice()
    {
        Gateway.Refuse = Down;
        var form = (await OpenAsync(Create)).Choose("yes");
        form["ContentTitle"] = "New";
        form["ContentType"] = "brochure";
        form["SubjectId"] = SubjectId.ToString();
        form["FileRef"] = DocumentId.ToString();

        var again = await FailAsync(form);

        Assert.Equal(("yes", "chosen", DocumentId.ToString()), (again["HcpFacingSetting"], again["HcpFacingState"], again["FileRef"]));
        var sent = await SaveAsync(again);
        Assert.Equal("yes", Setting(sent));
        Assert.False(sent.TryGetProperty("repinFileVersion", out _));
    }

    [Fact]
    public async Task Failed_save_keeps_pending_reconfirm()
    {
        Gateway.Setting = "yes";
        Gateway.Refuse = Down;
        var form = await EditAsync();
        form["HcpFacingSetting"] = ""; // form.js cleared it
        form["HcpFacingState"] = "reconfirm";

        var again = await FailAsync(form);

        Assert.Equal(("", "reconfirm", true), (again["HcpFacingSetting"], again["HcpFacingState"], again.Shows("hcpFacingReconfirm")));
        Assert.Null(Setting(await SaveAsync(again)));
        Assert.All(Gateway.Writes, w => Assert.Null(Setting(w)));
    }

    [Fact]
    public async Task Failed_save_keeps_an_untouched_value_untouched()
    {
        Gateway.Setting = "yes";
        Gateway.Refuse = Down;

        var again = await FailAsync(await EditAsync());

        Assert.Equal(("yes", "", false), (again["HcpFacingSetting"], again["HcpFacingState"], again.Shows("hcpFacingReconfirm")));
        Assert.Null(Setting(await SaveAsync(again)));
    }

    [Theory]
    [InlineData("auto", "Automatic (by MLR approval)")]
    [InlineData("yes", "Yes")]
    [InlineData("no", "No")]
    public async Task Failed_save_without_contract_keeps_author_choice(string chosen, string label)
    {
        var again = await FailWithoutContractAsync(f => f.Choose(chosen));

        Assert.Equal((chosen, label), again.Options("HcpFacingSetting").Single(o => o.Value.Length > 0));
        Assert.Equal((chosen, "chosen"), (again["HcpFacingSetting"], again["HcpFacingState"]));
        Assert.Equal(chosen, Setting(await SaveAsync(again)));
    }

    [Fact]
    public async Task Failed_save_without_contract_adds_no_option_for_a_cleared_choice()
    {
        var again = await FailWithoutContractAsync(f =>
        {
            f["HcpFacingSetting"] = "";
            f["HcpFacingState"] = "reconfirm";
        });

        Assert.Equal("", Assert.Single(again.Options("HcpFacingSetting")).Value);
        Assert.True(again.Shows("hcpFacingReconfirm"));
    }

    [Fact]
    public async Task Failed_save_without_contract_keeps_document_and_required_selections()
    {
        var again = await FailWithoutContractAsync(f => f["ContentType"] = "video");

        Assert.Equal(("video", "Video"), again.Options("ContentType").Single(o => o.Value.Length > 0));
        Assert.Equal((DocumentId.ToString(), DocumentId.ToString()), again.Options("FileRef").Single(o => o.Value.Length > 0));
        var sent = await SaveAsync(again);
        Assert.Equal(
            ("video", "published", "manual", SubjectId.ToString(), DocumentId.ToString()),
            (Text(sent, "contentType"), Text(sent, "contentStatus"), Text(sent, "source"), Text(sent, "subjectId"), Text(sent, "fileRef")));
    }

    public static TheoryData<string, Guid> OptionalSelections() => new()
    {
        { "TopicId", TopicId }, { "AudienceProfileId", AudienceProfileId }, { "ConceptNodeId", ConceptNodeId }, { "ProductId", ProductId }, { "CampaignId", CampaignId }
    };

    [Theory]
    [MemberData(nameof(OptionalSelections))]
    public async Task Failed_save_without_contract_keeps_optional_selections(string name, Guid value)
    {
        var again = await FailWithoutContractAsync(_ => { });

        Assert.Equal(value.ToString(), again[name]);
        Assert.Equal(value.ToString(), Text(await SaveAsync(again), char.ToLowerInvariant(name[0]) + name[1..]));
    }

    [Fact]
    public async Task Failed_save_keeps_repin_box()
    {
        Gateway.Refuse = Down;
        var form = await EditAsync();
        Assert.Equal("false", form["RepinFileVersion"]);
        form["RepinFileVersion"] = "true";

        var again = await FailAsync(form.Choose("yes"));

        Assert.Equal("true", again["RepinFileVersion"]);
        var sent = await SaveAsync(again);
        Assert.Equal((true, "yes"), (sent.GetProperty("repinFileVersion").GetBoolean(), Setting(sent)));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Failed_save_rereads_pinned_version(bool contractDown)
    {
        Gateway.Refuse = Down;
        var form = await EditAsync();
        Gateway.ContractDown = contractDown;

        var again = await FailAsync(form);
        Assert.Equal("Pinned version: v2 · brochure.pdf · 1.5 MB", again.Text("pinnedFileVersion"));

        Gateway.ContentDown = true;
        var blind = await FailAsync(again);
        Assert.False(blind.Shows("pinnedFileVersion") || blind.Shows("fileVersionNotPinned"));
    }

    // ---------- the pinned row and the coded refusals ----------

    [Fact]
    public async Task The_pinned_row_says_when_the_document_has_a_newer_version()
    {
        Assert.False((await EditAsync()).Shows("newerDocumentVersion"));

        Gateway.CurrentVersionNumber = 5;
        Assert.Equal("The document has a newer version (v5)", (await EditAsync()).Text("newerDocumentVersion"));

        Gateway.DocumentsDown = true;
        var form = await EditAsync();
        Assert.True(form.Shows("pinnedFileVersion"));
        Assert.False(form.Shows("newerDocumentVersion"));
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)] // free text is no document
    public async Task An_unpinned_document_is_said_to_be_unpinned(bool document, bool warned)
    {
        Gateway.Pinned = false;
        Gateway.FileRef = document ? DocumentId.ToString() : "free text";

        var form = await EditAsync();

        Assert.Equal(warned, form.Shows("fileVersionNotPinned"));
        Assert.False(form.Shows("pinnedFileVersion"));
    }

    [Theory]
    [InlineData(400, "knowledge_file_document_not_found", "The document was not found or you cannot see it.")]
    [InlineData(400, "knowledge_file_download_not_permitted", "You are not allowed to download this document")]
    [InlineData(503, "knowledge_file_dependency_unavailable", "The document system cannot be reached right now.")]
    public async Task A_file_that_could_not_be_bound_is_one_sentence_never_the_code(int status, string code, string sentence)
    {
        Gateway.Refuse = (status, [code, "CRM text"]);

        var again = await FailAsync(await EditAsync());

        Assert.Contains(sentence, WebUtility.HtmlDecode(again.Html));
        Assert.DoesNotContain(code, again.Page);
        Assert.DoesNotContain("CRM text", again.Page);
    }

    private async Task<ContentForm> FailWithoutContractAsync(Action<ContentForm> change)
    {
        Gateway.Refuse = Down;
        var form = await EditAsync();
        change(form);
        Gateway.ContractDown = true;
        var again = await FailAsync(form);
        Gateway.Requests.Clear();
        return again;
    }

    private static string? Setting(JsonElement sent) => Text(sent, "hcpFacingSetting");

    private static string? Text(JsonElement sent, string name) => sent.GetProperty(name).GetString();
}

/// <summary>MOD-0162-FU06 DL-3 (AC-22) — the detail page opens the pinned version; a call without a version the current one.</summary>
public sealed class KnowledgeDocumentPreviewTests(WebApplicationFactory<Program> factory)
    : KnowledgeWebHost(factory), IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly string Preview = $"/CRM/Knowledge/document-preview/{DocumentId}";

    [Fact]
    public async Task Uses_pinned_version()
    {
        Gateway.CurrentVersionNumber = 5; // uploaded after the pin

        var html = await DetailsAsync();
        Assert.Contains($"src=\"{Preview}?versionId={PinnedVersionId}\"", html);
        Assert.Contains($"href=\"{Preview}?versionId={PinnedVersionId}\"", html);
        Assert.DoesNotContain($"{Preview}\"", html);

        using var pinned = await GetAsync($"{Preview}?versionId={PinnedVersionId}");
        Assert.Equal("pinned", await pinned.Content.ReadAsStringAsync());
        Assert.Equal("inline", pinned.Content.Headers.ContentDisposition!.DispositionType);
        using var current = await GetAsync(Preview); // list thumbnail, path form (K-FU06-16)
        Assert.Equal("current", await current.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData(true, "manual", "Yes Manual")]
    [InlineData(false, "manual", "No Manual")]
    [InlineData(true, "mlr", "Yes MLR approval")]
    [InlineData(false, "none", "No —")]
    public async Task The_detail_says_the_effective_value_its_source_and_the_pinned_version(bool facing, string source, string shown)
    {
        Gateway.HcpFacing = (facing, source);

        var html = await DetailsAsync();

        Assert.Equal(shown, Text(html, "hcpFacingValue"));
        Assert.Equal("Pinned version: v2, SHA-256 0123456789ab", Text(html, "pinnedFileVersion"));
        Assert.DoesNotContain("id=\"fileVersionNotPinned\"", html);
    }

    [Fact]
    public async Task An_unpinned_record_is_warned_about_and_previews_the_current_version()
    {
        Gateway.Pinned = false;

        var html = await DetailsAsync();

        Assert.Equal("Version not pinned — save the content", Text(html, "fileVersionNotPinned"));
        Assert.Contains($"href=\"{Preview}\"", html);
    }

    private async Task<string> DetailsAsync()
    {
        using var page = await GetAsync($"/CRM/Knowledge/Details/{ContentId}");
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        return await page.Content.ReadAsStringAsync();
    }

    private static string Text(string html, string id)
    {
        var m = System.Text.RegularExpressions.Regex.Match(html, $"<div[^>]*id=\"{id}\"[^>]*>(.*?)</div>", System.Text.RegularExpressions.RegexOptions.Singleline);
        var text = System.Text.RegularExpressions.Regex.Replace(m.Groups[1].Value, "<[^>]+>", " ");
        return WebUtility.HtmlDecode(System.Text.RegularExpressions.Regex.Replace(text, "\\s+", " ")).Trim();
    }
}

/// <summary>MOD-0162-FU06 DL-3 (AC-26) — without <c>crm.knowledge.manage</c> no form and no field; in place, no redirect.</summary>
public sealed class KnowledgeFormAuthorizationTests(WebApplicationFactory<Program> factory)
    : KnowledgeWebHost(factory), IClassFixture<WebApplicationFactory<Program>>
{
    [Theory]
    [InlineData("Create")]
    [InlineData("Edit")]
    public async Task No_manage_no_field(string page)
    {
        var url = page == "Create" ? "/CRM/Knowledge/Create" : $"/CRM/Knowledge/Edit/{ContentId}";
        Assert.True((await OpenAsync(url)).Has("HcpFacingSetting"));
        Gateway.Requests.Clear();

        using var response = await GetAsync(url, Read);
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Null(response.Headers.Location);
        Assert.DoesNotContain("HcpFacing", html);
        Assert.DoesNotContain("knowledgeForm", html);
        Assert.DoesNotContain(Gateway.Requests, r => r.Contains("/api/crm/knowledge/"));
    }
}

/// <summary>MOD-0162-FU06 DL-3 (AC-21, S-58) — form.js itself, driven in Node by
/// <c>tests/knowledge-form-hcp-facing-harness.js</c> (the vitest file beside it asks the same scenarios).</summary>
public sealed class KnowledgeFormHcpFacingScriptTests
{
    private static readonly (string?, string?, bool) Cleared = ("", "reconfirm", true);

    [Theory]
    [InlineData("document", "stored", true)]
    [InlineData("document", "picked", true)]
    [InlineData("documentEmptied", "stored", true)]
    [InlineData("url", "stored", true)]
    [InlineData("url", "picked", true)]
    [InlineData("sourceEmptiesDocument", "stored", true)]
    [InlineData("sourceEmptiesUrl", "stored", true)]
    [InlineData("repinChecked", "stored", true)]
    [InlineData("repinUnchecked", "picked", true)]
    [InlineData("document", "picked", false)] // Create
    [InlineData("url", "picked", false)]
    [InlineData("sourceEmptiesDocument", "picked", false)]
    [InlineData("sourceEmptiesUrl", "picked", false)]
    public void Yes_must_be_confirmed_again_after_the_material_changes(string what, string how, bool edit)
    {
        var r = Run($"material('{what}', 'yes', '{how}', {{ edit: {(edit ? "true" : "false")} }})");

        Assert.Equal(("yes", how == "picked" ? "chosen" : "", false), Look(r.GetProperty("before")));
        Assert.Equal(Cleared, Look(r.GetProperty("after")));
    }

    [Theory]
    [InlineData("no")]
    [InlineData("auto")]
    public void No_and_auto_are_never_cleared(string value)
    {
        foreach (var what in new[] { "document", "documentEmptied", "url", "sourceEmptiesDocument", "sourceEmptiesUrl", "repinChecked", "repinUnchecked" })
        {
            Assert.Equal((value, "", false), Look(Run($"material('{what}', '{value}', 'stored')").GetProperty("after")));
            Assert.Equal((value, "chosen", false), Look(Run($"material('{what}', '{value}', 'picked', {{ value: 'yes' }})").GetProperty("after")));
        }
    }

    [Theory]
    [InlineData("body-asset")]
    [InlineData("refresh")]
    [InlineData("refresh-gone")]
    [InlineData("same-pick")]
    [InlineData("other-field")]
    public void Yes_stays_when_nothing_it_was_given_for_changed(string what)
        => Assert.Equal(("yes", "", false), Look(Run($"kept('{what}')")));

    [Fact]
    public void A_new_choice_is_sent_and_another_change_asks_again()
    {
        Assert.Equal(("yes", "chosen", false), Look(Run("again('yes')").GetProperty("after")));
        Assert.Equal(("no", "chosen", false), Look(Run("again('no')").GetProperty("after")));
        Assert.Equal(Cleared, Look(Run("back()"))); // back to the first document is a change too
    }

    [Fact]
    public void Leaving_the_document_source_unchecks_the_repin_box_and_keeps_its_value()
    {
        var r = Run("leaves()");
        Assert.Equal((false, "true", ""), (r.GetProperty("repin").GetBoolean(), r.GetProperty("repinValue").GetString(), r.GetProperty("fileRef").GetString()));
    }

    [Theory]
    [InlineData("yes", "chosen")]
    [InlineData("yes", "")]
    [InlineData("", "reconfirm")]
    public void A_redrawn_form_keeps_what_it_was_drawn_with(string value, string state)
        => Assert.Equal((value, state, state == "reconfirm"), Look(Run($"redrawn('{value}', '{state}')").GetProperty("after")));

    private static (string?, string?, bool) Look(JsonElement e)
        => (e.GetProperty("value").GetString(), e.GetProperty("state").GetString(), e.GetProperty("warning").GetBoolean());

    /// <summary>One scenario of the harness, in Node (the machine must have it: no silent skip).</summary>
    private static JsonElement Run(string scenario)
    {
        var harness = Path.Combine(WebRoot(), "tests", "knowledge-form-hcp-facing-harness.js").Replace("\\", "/");
        var start = new ProcessStartInfo("node")
        {
            RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, StandardOutputEncoding = Encoding.UTF8
        };
        start.ArgumentList.Add("-e");
        start.ArgumentList.Add($"Promise.resolve(require('{harness}').scenarios.{scenario}).then((r) => process.stdout.write(JSON.stringify(r)), (e) => {{ console.error(e); process.exit(1); }});");
        using var process = Process.Start(start)!;
        var error = process.StandardError.ReadToEndAsync();
        var output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();
        Assert.True(process.ExitCode == 0, error.Result);
        return JsonDocument.Parse(output).RootElement;
    }

    internal static string WebRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            var candidate = Path.Combine(directory.FullName, "frontend", "Diten.Web");
            if (File.Exists(Path.Combine(candidate, "Diten.Web.csproj")))
            {
                return candidate;
            }
        }

        throw new DirectoryNotFoundException("frontend/Diten.Web");
    }
}

/// <summary>MOD-0162-FU06 DL-3 (AC-24) — the page's new texts in the seven tenant languages.</summary>
public sealed class KnowledgeFileResourceTests
{
    private static readonly string[] Keys =
    [
        "HcpFacing", "HcpFacingHint", "HcpFacingAuto", "HcpFacingYes", "HcpFacingNo", "HcpFacingSourceManual", "HcpFacingSourceMlr",
        "HcpFacingSourceNone", "HcpFacingReconfirm", "PinnedFileVersion", "NewerDocumentVersionAvailable", "RepinFileVersion",
        "FileVersionNotPinned", "FileDocumentNotFound", "FileDownloadNotPermitted", "FileDependencyUnavailable"
    ];

    [Theory]
    [InlineData("en")]
    [InlineData("tr")]
    [InlineData("fr")]
    [InlineData("es")]
    [InlineData("zh")]
    [InlineData("ar")]
    [InlineData("ru")]
    public void Every_new_text_exists_and_is_translated(string language)
    {
        var english = Values("en");
        var values = Values(language);
        foreach (var key in Keys)
        {
            Assert.True(values.TryGetValue(key, out var text) && !string.IsNullOrWhiteSpace(text), $"{language}: {key}");
            Assert.Equal(key == "NewerDocumentVersionAvailable", text!.Contains("{0}"));
            // "—" is the same everywhere, and the Spanish "No" is "No".
            if (language != "en" && key != "HcpFacingSourceNone" && (language, key) != ("es", "HcpFacingNo"))
            {
                Assert.NotEqual(english[key], text);
            }
        }
    }

    /// <summary>AC-25: the three pages keep the tenant shell and stay the only pages of the form.</summary>
    [Theory]
    [InlineData("Create.cshtml")]
    [InlineData("Edit.cshtml")]
    [InlineData("Details.cshtml")]
    public void The_page_keeps_the_tenant_shell(string view)
        => Assert.Contains("Layout = \"_LayoutTenantShell\";", File.ReadAllText(
            Path.Combine(KnowledgeFormHcpFacingScriptTests.WebRoot(), "Views", "CRM", "Knowledge", view)));

    private static Dictionary<string, string> Values(string language)
        => XDocument.Load(Path.Combine(KnowledgeFormHcpFacingScriptTests.WebRoot(), "Resources", "Views", "CRM", "Knowledge", $"KnowledgeIndex.{language}.resx"))
            .Root!.Elements("data").ToDictionary(d => (string)d.Attribute("name")!, d => (string)d.Element("value")!);
}
