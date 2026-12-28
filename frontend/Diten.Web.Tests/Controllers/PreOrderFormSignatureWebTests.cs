using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Xunit;

namespace Diten.Web.Tests.Controllers;

/// <summary>
/// MOD-0168-FU02 DL-1 (AC-42, F-29, F-30, F-33) — the pharmacist's signature on the pre-order form after the depot, a line or the
/// selling distributor changed: the production scripts driven in Node by <c>tests/pre-order-form-harness.js</c> (the vitest file
/// beside it asks the same scenarios).
/// </summary>
public sealed class PreOrderFormSignatureWebTests
{
    private const string Reason = "the distributor changed: sign again";

    [Fact]
    public void F1_a_submission_refused_for_the_signature_reads_the_draft_again_and_the_new_version_is_signed_and_sent()
    {
        var r = Run("refused()");

        Assert.Equal((true, "First Signer"), (Flag(r, "start", "sendOpen"), Text(r.GetProperty("start"), "signedBy")));
        Assert.Equal(2, r.GetProperty("reads").GetInt32());                                             // the first read and the one after the refusal
        var after = r.GetProperty("after");
        Assert.Equal((Reason, "", "drawing:", 7), (Text(after, "alert"), Text(after, "signer"), Text(after, "drawing"), after.GetProperty("version").GetInt32()));
        Assert.Equal((true, true, false, false, false), (Flag(after, "alertVisible"), Flag(after, "padOpen"), Flag(after, "signedShown"), Flag(after, "saveOpen"), Flag(after, "sendOpen")));

        Assert.True(r.GetProperty("previews").GetInt32() > 0);                                          // F-30: the preview answered and the reason is still there
        Assert.Equal((Reason, true), (Text(r.GetProperty("later"), "alert"), Flag(r, "later", "alertVisible")));
        Assert.False(Flag(r, "emptySaved"));                                                            // no empty drawing is ever sent

        Assert.True(Flag(r, "signed"));
        var signature = r.GetProperty("signature");
        Assert.Equal(("Second Signer", "drawing:7", 7), (Text(signature, "signerName"), Text(signature, "imageBase64"), signature.GetProperty("expectedVersion").GetInt32()));
        Assert.False(Flag(r, "reasonGone", "alertVisible"));
        Assert.True(Flag(r, "sent"));
        Assert.Equal((8, "pending_approval", 0), (r.GetProperty("submitVersion").GetInt32(), Text(r, "status"), r.GetProperty("saves").GetInt32()));
    }

    [Fact]
    public void F2_a_preview_message_replaces_the_reason_only_while_it_lasts()
    {
        var r = Run("previewError()");

        Assert.Equal(("unavailable", Reason), (Text(r.GetProperty("during"), "alert"), Text(r.GetProperty("after"), "alert")));
    }

    [Theory]
    [InlineData("depot")]
    [InlineData("line")]
    public void F3_on_a_signed_draft_a_change_drops_the_old_drawing_at_once_and_a_new_signature_is_saved_in_one_go(string what)
    {
        var r = Run($"changed('{what}')");

        Assert.Equal((false, true), (Flag(r, "start", "padOpen"), Flag(r, "start", "signedShown")));
        var after = r.GetProperty("after");
        Assert.Equal(("", "drawing:"), (Text(after, "signer"), Text(after, "drawing")));
        Assert.Equal((true, false, false), (Flag(after, "padOpen"), Flag(after, "signedShown"), Flag(after, "saveOpen")));

        Assert.True(Flag(r, "signed"));
        var signature = r.GetProperty("signature");
        Assert.Equal(("New Signer", "drawing:9", 6), (Text(signature, "signerName"), Text(signature, "imageBase64"), signature.GetProperty("expectedVersion").GetInt32()));
        Assert.Equal(1, r.GetProperty("saves").GetInt32());
        Assert.Equal(("New Signer", 7), (Text(r.GetProperty("end"), "signedBy"), r.GetProperty("end").GetProperty("version").GetInt32()));
        Assert.Equal((true, "pending_approval"), (Flag(r, "sent"), Text(r, "status")));
    }

    [Fact]
    public void F4_a_note_or_the_same_depot_again_keeps_the_signature_and_the_drawing()
    {
        var r = Run("untouched()");

        Assert.Equal((false, true), (Flag(r, "signed", "padOpen"), Flag(r, "signed", "signedShown")));
        var drawing = r.GetProperty("drawing");
        Assert.Equal(("Signer", "drawing:4", true), (Text(drawing, "signer"), Text(drawing, "drawing"), Flag(drawing, "saveOpen")));
    }

    private static string? Text(JsonElement e, string name) => e.GetProperty(name).GetString();

    private static bool Flag(JsonElement e, params string[] path) => path.Aggregate(e, (x, name) => x.GetProperty(name)).GetBoolean();

    /// <summary>One scenario of the harness, in Node (the machine must have it: no silent skip).</summary>
    private static JsonElement Run(string scenario)
    {
        var harness = Path.Combine(WebRoot(), "tests", "pre-order-form-harness.js").Replace("\\", "/");
        var start = new ProcessStartInfo("node")
        {
            RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, StandardOutputEncoding = Encoding.UTF8
        };
        start.ArgumentList.Add("-e");
        start.ArgumentList.Add($"require('{harness}').scenarios.{scenario}.then((r) => process.stdout.write(JSON.stringify(r)), (e) => {{ console.error(e); process.exit(1); }});");
        using var process = Process.Start(start)!;
        var error = process.StandardError.ReadToEndAsync();
        var output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();
        Assert.True(process.ExitCode == 0, error.Result);
        return JsonDocument.Parse(output).RootElement;
    }

    private static string WebRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            var candidate = Path.Combine(directory.FullName, "frontend", "Diten.Web");
            if (Directory.Exists(Path.Combine(candidate, "wwwroot", "assets", "js", "Commercial")))
            {
                return candidate;
            }
        }

        throw new DirectoryNotFoundException("frontend/Diten.Web");
    }
}
