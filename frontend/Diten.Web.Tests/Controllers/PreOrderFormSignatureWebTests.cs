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

        Assert.Equal(new[] { "POST /orders/o1/submit", "GET /orders/o1", "POST /preview" }, Texts(r, "calls")); // F-30: the preview is asked again and the reason is still there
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
    [InlineData("pharmacy")]
    [InlineData("product")]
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

    [Fact]
    public void F5_a_removed_line_drops_the_old_drawing_too()
    {
        var after = Run("removed()");

        Assert.Equal(("", "drawing:"), (Text(after, "signer"), Text(after, "drawing")));
        Assert.Equal((true, false, false), (Flag(after, "padOpen"), Flag(after, "saveOpen"), Flag(after, "sendOpen")));
    }

    // "depot" asks again on purpose (CT, F-33's first way): the drawing was made before the save told the page who sells now, so the
    // form stops, says why and wants a new drawing
    [Theory]
    [InlineData("note")]
    [InlineData("sign")]
    [InlineData("draft")]
    [InlineData("depot")]
    public void F6_a_save_that_finds_another_distributor_drops_the_drawing_signs_nothing_and_says_why_until_a_new_signature(string how)
    {
        var r = Run($"resold('{how}')");

        Assert.True(Flag(r, "before", "saveOpen"));                                                     // a drawing and a name are on the page
        var after = r.GetProperty("after");
        Assert.Equal((Reason, "", "drawing:", 7), (Text(after, "alert"), Text(after, "signer"), Text(after, "drawing"), after.GetProperty("version").GetInt32()));
        Assert.Equal((true, false, false, false), (Flag(after, "padOpen"), Flag(after, "signedShown"), Flag(after, "saveOpen"), Flag(after, "sendOpen")));
        Assert.Equal((0, null), (r.GetProperty("sentEarly").GetInt32(), Text(after, "signedBy")));
        Assert.Equal((false, "Second Signer", true), (Flag(r, "end", "alertVisible"), Text(r.GetProperty("end"), "signedBy"), Flag(r, "end", "sendOpen")));
        Assert.Equal("pending_approval", Text(r, "status"));
    }

    [Theory]
    [InlineData("opened", "", "drawing:", "First Signer")]
    [InlineData("drawn", "", "drawing:2", null)]
    [InlineData("named", "First Signer", "drawing:", null)]
    public void F6b_a_saved_signature_a_drawing_or_a_name_alone_is_enough_to_say_why(string how, string signer, string drawing, string? signedBy)
    {
        var r = Run($"resold('{how}')");

        var before = r.GetProperty("before");
        Assert.Equal(("", signer, drawing, signedBy), (Text(before, "alert"), Text(before, "signer"), Text(before, "drawing"), Text(before, "signedBy")));
        var after = r.GetProperty("after");
        Assert.Equal((Reason, "", "drawing:", null), (Text(after, "alert"), Text(after, "signer"), Text(after, "drawing"), Text(after, "signedBy")));
        Assert.Equal((true, false), (Flag(after, "padOpen"), Flag(after, "sendOpen")));
    }

    [Fact]
    public void F7_under_the_same_distributor_a_drawing_made_after_the_change_survives_the_save_and_an_unsigned_draft_shows_no_reason()
    {
        var r = Run("kept()");

        var saved = r.GetProperty("saved");
        Assert.Equal(("New Signer", "drawing:9", 6), (Text(saved, "signer"), Text(saved, "drawing"), saved.GetProperty("version").GetInt32()));
        Assert.Equal((false, true, true), (Flag(saved, "alertVisible"), Flag(saved, "padOpen"), Flag(saved, "saveOpen")));
        Assert.Equal("New Signer", Text(r.GetProperty("end"), "signedBy"));
        Assert.Equal((false, 6), (Flag(r, "unsigned", "alertVisible"), r.GetProperty("unsigned").GetProperty("version").GetInt32()));

        var old = r.GetProperty("old");                                                                 // a draft from before FU02 gets its first distributor: no change
        Assert.Equal((false, "First Signer", 6), (Flag(old, "alertVisible"), Text(old, "signedBy"), old.GetProperty("version").GetInt32()));
        Assert.Equal((true, "New Signer", "drawing:6"), (Flag(old, "signedShown"), Text(old, "signer"), Text(old, "drawing")));
    }

    [Fact]
    public void F8_sign_again_opens_an_empty_pad_that_stays_open_until_the_signature_is_saved_and_never_on_a_sent_order()
    {
        var r = Run("resign()");

        var opened = r.GetProperty("opened");
        Assert.Equal((true, "drawing:", false), (Flag(opened, "padOpen"), Text(opened, "drawing"), Flag(opened, "saveOpen")));
        var later = r.GetProperty("later");                                                             // a note was typed and the preview answered
        Assert.Equal((true, "Second Signer", "drawing:4", true), (Flag(later, "padOpen"), Text(later, "signer"), Text(later, "drawing"), Flag(later, "saveOpen")));
        Assert.False(Flag(r, "button"));
        Assert.Equal((false, "Second Signer", true), (Flag(r, "end", "padOpen"), Text(r.GetProperty("end"), "signedBy"), Flag(r, "buttonBack")));
        Assert.False(Flag(r, "locked", "padOpen"));
    }

    [Theory]
    [InlineData("lines")]
    [InlineData("quantity")]
    [InlineData("depot")]
    [InlineData("pharmacy")]
    [InlineData("seller")]
    [InlineData("signed")]
    public void F11_a_drawing_is_never_sent_for_a_draft_that_was_not_on_the_screen(string what)
    {
        var r = Run($"changedElsewhere('{what}')");

        Assert.Equal(new[] { "GET /orders/o1", "POST /preview" }, Texts(r, "calls"));                    // no signature request; the new content is previewed
        var after = r.GetProperty("after");
        Assert.Equal(("", "drawing:", false), (Text(after, "signer"), Text(after, "drawing"), Flag(after, "saveOpen")));
        Assert.Equal(what is "lines" or "quantity" ? "500" : "10", Text(r, "quantity"));
        if (what == "signed")                                                                           // signed elsewhere: nothing to sign again
        {
            Assert.Equal((false, false, "Elsewhere", true), (Flag(after, "alertVisible"), Flag(after, "padOpen"), Text(after, "signedBy"), Flag(after, "sendOpen")));
            return;
        }

        Assert.Equal((Reason, true, null, false), (Text(after, "alert"), Flag(after, "padOpen"), Text(after, "signedBy"), Flag(after, "sendOpen")));
        Assert.Equal("Third Signer", Text(r.GetProperty("end"), "signedBy"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void F12_a_discard_after_an_unread_refusal_reads_first_and_discards_only_the_draft_on_the_screen(bool changedElsewhere)
    {
        var r = Run($"discarded({(changedElsewhere ? "true" : "false")})");

        Assert.Equal(new[] { "GET /orders/o1" }, Texts(r, "unread"));
        Assert.Equal(changedElsewhere ? ["GET /orders/o1"] : new[] { "GET /orders/o1", "POST /orders/o1/discard" }, Texts(r, "read"));
        Assert.Equal(changedElsewhere ? "draft" : "discarded", Text(r, "status"));
    }

    [Fact]
    public void F9_another_422_keeps_the_signature_and_is_told_in_its_own_words()
    {
        var r = Run("otherError()");

        var after = r.GetProperty("after");
        Assert.Equal(("generic", true, true), (Text(after, "alert"), Flag(after, "signedShown"), Flag(after, "sendOpen")));
        Assert.Equal(1, r.GetProperty("reads").GetInt32());
    }

    [Theory]
    [InlineData("sign")]
    [InlineData("typed")]
    [InlineData("overtaken")]
    public void F10_a_draft_that_cannot_be_read_after_the_refusal_is_unsigned_and_closed_and_the_next_attempt_reads_first(string how)
    {
        var r = Run($"unread('{how}')");

        var after = r.GetProperty("after");
        Assert.Equal((Reason + " unavailable", "", "drawing:"), (Text(after, "alert"), Text(after, "signer"), Text(after, "drawing")));
        Assert.Equal((true, false, false), (Flag(after, "padOpen"), Flag(after, "signedShown"), Flag(after, "sendOpen")));
        Assert.Equal(Reason, Text(r.GetProperty("later"), "alert"));

        Assert.Equal(new[] { "GET /orders/o1" }, Texts(r, "again"));                                    // nothing is written with the old version
        var still = r.GetProperty("stillUnread");
        Assert.Equal((Reason + " unavailable", "Second Signer", "drawing:7", false), (Text(still, "alert"), Text(still, "signer"), Text(still, "drawing"), Flag(still, "sendOpen")));

        if (how == "overtaken")                                                                         // somebody else's save is not written over
        {
            Assert.Equal(("generic", 8), (Text(r.GetProperty("saved"), "alert"), r.GetProperty("saved").GetProperty("version").GetInt32()));
            Assert.Equal(("Somebody else", "Typed meanwhile"), (Text(r, "note"), Text(r, "typed")));
            return;
        }

        Assert.Equal(how == "sign" ? ["GET /orders/o1", "POST /orders/o1/signature"] : new[] { "GET /orders/o1", "PUT /orders/o1", "POST /orders/o1/signature" }, Texts(r, "signedBy"));
        Assert.Equal(("Second Signer", "drawing:7"), (Text(r.GetProperty("signature"), "signerName"), Text(r.GetProperty("signature"), "imageBase64")));
        Assert.Equal((false, "Second Signer", true), (Flag(r, "end", "alertVisible"), Text(r.GetProperty("end"), "signedBy"), Flag(r, "end", "sendOpen")));
        Assert.Equal((how == "sign" ? null : "Typed meanwhile", "pending_approval"), (Text(r, "note"), Text(r, "status")));
    }

    private static string?[] Texts(JsonElement e, string name) => e.GetProperty(name).EnumerateArray().Select(x => x.GetString()).ToArray();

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
