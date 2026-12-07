using System.Xml.Linq;
using Diten.Web.Tests.Traceability;
using Xunit;

namespace Diten.Web.Tests.Warehouse;

/// <summary>
/// MOD-0181 DL-7 — the four-eyes text (pack r9 / 9b §11 r9 table, owner decision AA-7 / D-26; AC-58 (a)–(d)), measured byte for byte on the real
/// resx files (no normalisation; ar is stored in logical order with no direction marks):
/// <list type="bullet">
/// <item>(a) <c>CycleCount.Error.COUNT_SELF_APPROVAL_FORBIDDEN</c> is in all four families (CountVariancesIndex, CountEvidenceExportsIndex, CountSheet,
/// CycleCountsIndex) in the seven languages, and the four families carry the same text in each language;</item>
/// <item>(b) each of the 28 files carries the §11 r9 string of its language;</item>
/// <item>(c) <c>SelfApprovalNote</c> (CountVariancesIndex × 7) carries the §11 r9 string of its language;</item>
/// <item>(d) neither key carries the r8 text any more (the r8 strings are the pack's §11 "r8 metinleri" table, held here as constants).</item>
/// </list>
/// AC-58 (e) — the contract half — is the CT's WmsCountBundleContractTests and the CodeProblem measurement of the 403 in the InventoryService
/// CycleCountRejectFourEyesTests (AC-53 / AC-54).
/// </summary>
public sealed class CycleCountRejectFourEyesTextTests
{
    private const string ErrorKey = "CycleCount.Error.COUNT_SELF_APPROVAL_FORBIDDEN";
    private const string NoteKey = "SelfApprovalNote";

    private static readonly (string Folder, string Marker)[] Families =
    [
        ("CountVariances", "CountVariancesIndex"), ("CountEvidenceExports", "CountEvidenceExportsIndex"), ("CycleCounts", "CountSheet"),
        ("CycleCounts", "CycleCountsIndex")
    ];

    // pack §11 r9 — the error text (four families, the same text) and SelfApprovalNote
    private static readonly IReadOnlyDictionary<string, string> R9Error = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["en"] = "You cannot approve or reject a variance you counted or submitted.",
        ["tr"] = "Saydığınız ya da gönderdiğiniz bir fark için onay ya da ret kararı veremezsiniz.",
        ["fr"] = "Vous ne pouvez ni approuver ni rejeter un écart que vous avez compté ou soumis.",
        ["es"] = "No puede aprobar ni rechazar una diferencia que usted contó o envió.",
        ["zh"] = "您不能审批或驳回自己盘点或提交的差异。",
        ["ar"] = "لا يمكنك اعتماد أو رفض فرق قمت بجرده أو إرساله.",
        ["ru"] = "Нельзя утвердить или отклонить расхождение, которое вы подсчитали или отправили.",
    };

    private static readonly IReadOnlyDictionary<string, string> R9Note = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["en"] = "You counted or submitted this line, so another person must approve or reject it.",
        ["tr"] = "Bu satırı siz saydınız ya da gönderdiniz; onay ya da ret kararını başka biri vermelidir.",
        ["fr"] = "Vous avez compté ou soumis cette ligne : une autre personne doit l'approuver ou la rejeter.",
        ["es"] = "Usted contó o envió esta línea; otra persona debe aprobarla o rechazarla.",
        ["zh"] = "该行由您盘点或提交，须由他人审批或驳回。",
        ["ar"] = "أنت من جرد هذا السطر أو أرسله، لذا يجب أن يعتمده أو يرفضه شخص آخر.",
        ["ru"] = "Вы считали или отправили эту строку, утвердить или отклонить её должен другой сотрудник.",
    };

    // pack §11 — the r8 texts (the "differs from the old text" guard)
    private static readonly IReadOnlyDictionary<string, string> R8Error = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["en"] = "You cannot approve a variance you counted or submitted.",
        ["tr"] = "Saydığınız ya da gönderdiğiniz bir farkı onaylayamazsınız.",
        ["fr"] = "Vous ne pouvez pas approuver un écart que vous avez compté ou soumis.",
        ["es"] = "No puede aprobar una diferencia que usted contó o envió.",
        ["zh"] = "您不能审批自己盘点或提交的差异。",
        ["ar"] = "لا يمكنك اعتماد فرق قمت بجرده أو إرساله.",
        ["ru"] = "Нельзя утвердить расхождение, которое вы подсчитали или отправили.",
    };

    private static readonly IReadOnlyDictionary<string, string> R8Note = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["en"] = "You counted or submitted this line, so another person must approve it.",
        ["tr"] = "Bu satırı siz saydınız ya da gönderdiniz; onayı başka biri vermelidir.",
        ["fr"] = "Vous avez compté ou soumis cette ligne : une autre personne doit l'approuver.",
        ["es"] = "Usted contó o envió esta línea; otra persona debe aprobarla.",
        ["zh"] = "该行由您盘点或提交，须由他人审批。",
        ["ar"] = "أنت من جرد هذا السطر أو أرسله، لذا يجب أن يعتمده شخص آخر.",
        ["ru"] = "Вы считали или отправили эту строку, утвердить её должен другой сотрудник.",
    };

    public static readonly TheoryData<string> Languages = new() { "en", "tr", "fr", "es", "zh", "ar", "ru" };

    private static string? Value(string folder, string marker, string language, string key)
        => XDocument.Load(Path.Combine(TraceViewRenderer.WebRoot, "Resources", "Views", "Warehouse", folder, $"{marker}.{language}.resx")).Root!
            .Elements("data").Where(d => (string?)d.Attribute("name") == key).Select(d => d.Element("value")?.Value).SingleOrDefault();

    [Theory]
    [MemberData(nameof(Languages))]
    public void AC58a_the_error_text_is_in_all_four_families_and_the_same_in_each(string language)
    {
        var values = Families.Select(f => (f.Marker, Text: Value(f.Folder, f.Marker, language, ErrorKey))).ToList();
        Assert.All(values, v => Assert.False(string.IsNullOrEmpty(v.Text), $"{v.Marker}.{language}.resx has no {ErrorKey}"));
        Assert.True(values.Select(v => v.Text).Distinct(StringComparer.Ordinal).Count() == 1,
            $"{language}: the four families differ — {string.Join(" | ", values.Select(v => $"{v.Marker}: {v.Text}"))}");
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public void AC58b_each_of_the_28_files_carries_the_r9_error_text_of_its_language(string language)
    {
        foreach (var (folder, marker) in Families)
            Assert.True(R9Error[language] == Value(folder, marker, language, ErrorKey),
                $"{marker}.{language}.resx {ErrorKey} is not the pack §11 r9 string: '{Value(folder, marker, language, ErrorKey)}'");
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public void AC58c_SelfApprovalNote_carries_the_r9_text_of_its_language(string language)
        => Assert.True(R9Note[language] == Value("CountVariances", "CountVariancesIndex", language, NoteKey),
            $"CountVariancesIndex.{language}.resx {NoteKey} is not the pack §11 r9 string: '{Value("CountVariances", "CountVariancesIndex", language, NoteKey)}'");

    [Theory]
    [MemberData(nameof(Languages))]
    public void AC58d_neither_key_carries_the_r8_text_any_more(string language)
    {
        Assert.NotEqual(R8Error[language], R9Error[language]); // the constants themselves differ
        Assert.NotEqual(R8Note[language], R9Note[language]);
        foreach (var (folder, marker) in Families)
            Assert.True(R8Error[language] != Value(folder, marker, language, ErrorKey), $"{marker}.{language}.resx {ErrorKey} is still the r8 text");
        Assert.True(R8Note[language] != Value("CountVariances", "CountVariancesIndex", language, NoteKey),
            $"CountVariancesIndex.{language}.resx {NoteKey} is still the r8 text");
    }
}
