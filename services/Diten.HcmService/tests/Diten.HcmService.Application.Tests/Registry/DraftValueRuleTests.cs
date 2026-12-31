using System.Net;
using System.Text.Json;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Persistence;
using Xunit;
using static Diten.HcmService.Application.Tests.TestInfrastructure.DecisionDesk;

namespace Diten.HcmService.Application.Tests.Registry;

/// <summary>AC-106 — which values a draft takes, what the check says of dates that do not fit, and who is told about a hidden date.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class DraftValueRuleTests(HcmReplicaSetFixture mongo)
{
    private static readonly string[] NameFields = ["legalFirstName", "legalMiddleName", "legalLastName"];
    private static readonly string[] DateFields = ["plannedStartDate", "dateOfBirth", "contractEndDate", "probationEndDate", "firstHireDate"];

    private static string[] Findings(JsonElement check, string list)
        => check.GetProperty(list).EnumerateArray().Select(item => $"{item.GetProperty("field").GetString()}:{item.GetProperty("reason").GetString()}").ToArray();

    [Fact]
    public async Task Real_names_of_every_script_are_taken()
    {
        await using var world = new RegistryWorld(mongo, "hcm_rule_names");
        var desk = await OpenAsync(world);
        string[] names =
        [
            "O'Brien", "O\u2019Brien", "Al-Şahin", "Ayşe Nur", "J. R.", "Éloïse", "E\u0301loi\u0308se", "José-María", "Дмитрий", "李小龙",
            "مُحَمَّد", "عبد الله", "می\u200Cخواهم", "क्\u200Dषमा", "Ł", "Γιώργος", "משה", new string('a', 100)
        ];
        foreach (var name in names)
        {
            foreach (var field in NameFields)
            {
                var saved = await desk.TrySaveAsync(field, name);
                Assert.True(saved.Status == HttpStatusCode.OK, $"{field} '{name}': {saved.Status}");
                Assert.Equal(name, saved.Data.GetProperty(field).GetString());
            }
        }

        // Spaces around are taken off, and a blank value empties the field as before.
        Assert.Equal("Ayşe", (await desk.SaveAsync("legalFirstName", "  Ayşe ")).GetProperty("legalFirstName").GetString());
        Assert.Null((await desk.SaveAsync("legalMiddleName", "   ")).GetProperty("legalMiddleName").GetString());
        Assert.True((await desk.CheckAsync()).GetProperty("ready").GetBoolean());

        // Three spaces are not taken as the name a request needs.
        Assert.Null((await desk.SaveAsync("legalFirstName", "   ")).GetProperty("legalFirstName").GetString());
        Assert.False((await desk.CheckAsync()).GetProperty("ready").GetBoolean());
    }

    [Fact]
    public async Task What_is_no_name_is_refused_and_nothing_is_written()
    {
        await using var world = new RegistryWorld(mongo, "hcm_rule_no_names");
        var desk = await OpenAsync(world);
        var before = await desk.StoredAsync();
        foreach (var text in new[]
                 {
                     "123 !!", "x@y", "Ayşe2", "٣", "Ayşe_Nur", "(Ayşe)", "Ayşe, Nur", "...", "-", "' '", "\u0301", "\u0301a", "a \u0301", "\u200Ca", "a-\u200D",
                     "Ayşe\u00A0Nur", "😀", "Ⅷ", new string('a', 101)
                 })
        {
            foreach (var field in NameFields)
            {
                var refused = await desk.TrySaveAsync(field, text);
                Assert.True(refused.Status == HttpStatusCode.BadRequest, $"{field} '{text}': {refused.Status}");
                Assert.Equal([field], refused.Data.GetProperty("fields").EnumerateArray().Select(name => name.GetString()!));
            }
        }

        Assert.Equal(before, await desk.StoredAsync());
    }

    [Theory]
    [InlineData("mobilePhone", "+1 555.123.4567", true)]
    [InlineData("mobilePhone", "(0212) 555-12", true)]
    [InlineData("mobilePhone", "1234567", true)]
    [InlineData("mobilePhone", "123456", false)]
    [InlineData("mobilePhone", "()", false)]
    [InlineData("mobilePhone", "+ - . ( )", false)]
    [InlineData("mobilePhone", "555 123 45 ab", false)]
    [InlineData("mobilePhone", "٠١٢٣٤٥٦٧٨", false)]
    [InlineData("mobilePhone", "12345678901234567890123456789012", true)]
    [InlineData("mobilePhone", "123456789012345678901234567890123", false)]
    [InlineData("workEmail", "ad.soyad@example.test", true)]
    [InlineData("workEmail", "a@b..com", false)]
    [InlineData("workEmail", "x@y", false)]
    [InlineData("workEmail", "a..b@example.test", false)]
    [InlineData("workEmail", "a@example.test.", false)]
    [InlineData("personalEmail", "a@b..com", false)]
    [InlineData("personalEmail", "ad.soyad+is@alt.example.test", true)]
    [InlineData("personalEmail", "ad@example.test", true)]
    public async Task A_phone_and_an_address_have_their_form(string field, string value, bool taken)
    {
        await using var world = new RegistryWorld(mongo, "hcm_rule_contact");
        var desk = await OpenAsync(world);

        var saved = await desk.TrySaveAsync(field, value);

        Assert.True(saved.Status == (taken ? HttpStatusCode.OK : HttpStatusCode.BadRequest), $"{saved.Status}: {saved.Body}");
    }

    [Fact]
    public async Task Every_date_is_between_1900_and_2100()
    {
        await using var world = new RegistryWorld(mongo, "hcm_rule_years");
        var desk = await OpenAsync(world);
        foreach (var field in DateFields)
        {
            foreach (var (day, taken) in new[] { ("0050-01-01", false), ("1899-12-31", false), ("1900-01-01", true), ("2100-12-31", true), ("2101-01-01", false) })
            {
                var saved = await desk.TrySaveAsync(field, day);
                Assert.True(saved.Status == (taken ? HttpStatusCode.OK : HttpStatusCode.BadRequest), $"{field} {day}: {saved.Status}");
            }
        }
    }

    /// <summary>A name copied from a record is not the owner's writing: it is taken as it is and does not stop the next save.</summary>
    [Fact]
    public async Task A_name_that_comes_from_a_record_is_not_asked_for_its_form()
    {
        await using var world = new RegistryWorld(mongo, "hcm_rule_copied");
        var former = await FormerAsync(world, last: "Çalışan 2");
        var desk = await OpenAsync(world);

        var draft = await desk.DecideAsync(former.Id);

        Assert.Equal("Çalışan 2", draft.GetProperty("legalLastName").GetString());
        await desk.SaveAsync("workMode", "part-time");
    }

    [Fact]
    public async Task Dates_that_do_not_fit_are_saved_and_the_check_names_them_and_a_warning_leaves_the_draft_ready()
    {
        await using var world = new RegistryWorld(mongo, "hcm_rule_dates");
        var desk = await OpenAsync(world, "2012-03-01");
        Assert.True((await desk.CheckAsync()).GetProperty("ready").GetBoolean());

        await desk.SaveAsync("dateOfBirth", "2012-03-02");
        var young = await desk.CheckAsync();
        Assert.Equal(["dateOfBirth:belowMinimumAge"], Findings(young, "errors"));
        Assert.False(young.GetProperty("ready").GetBoolean());

        await desk.SaveAsync(new Dictionary<string, object?> { ["dateOfBirth"] = "1990-01-02", ["probationEndDate"] = "2027-09-02" });
        var warned = await desk.CheckAsync();
        Assert.Empty(Findings(warned, "errors"));
        Assert.Equal(["probationEndDate:overSixMonths"], Findings(warned, "warnings"));
        Assert.True(warned.GetProperty("ready").GetBoolean());
        Assert.False(warned.GetProperty("birthDateRulesHidden").GetBoolean());
    }

    /// <summary>
    /// The same request in three worlds that differ only in the date of birth of the record. Without the permission the check
    /// must not tell them apart, not by one byte; with it the broken rules are named.
    /// </summary>
    [Fact]
    public async Task The_check_says_the_same_whatever_a_hidden_date_is()
    {
        var employee = Guid.NewGuid();
        var hidden = new List<string>();
        var shown = new List<string>();
        foreach (var born in new[] { new DateOnly(1960, 5, 6), new DateOnly(2015, 5, 6), new DateOnly(2099, 1, 1) })
        {
            await using var world = new RegistryWorld(mongo, "hcm_rule_hidden");
            await FormerAsync(world, born: born, id: employee);
            var desk = await OpenAsync(world, null);
            await desk.SaveAsync("firstHireDate", "2015-05-06");
            await desk.DecideAsync(employee);

            hidden.Add(await desk.CheckBodyAsync());
            shown.Add(string.Join(',', Findings(await desk.CheckAsync(OwnerSeesSensitive), "errors")));
            using var check = JsonDocument.Parse(hidden[^1]);
            Assert.True(check.RootElement.GetProperty("data").GetProperty("ready").GetBoolean(), hidden[^1]);
            Assert.True(check.RootElement.GetProperty("data").GetProperty("birthDateRulesHidden").GetBoolean());
            Assert.False((await desk.CheckAsync(OwnerSeesSensitive)).GetProperty("birthDateRulesHidden").GetBoolean());
        }

        Assert.Single(hidden.Distinct(StringComparer.Ordinal));
        Assert.Equal(["", "dateOfBirth:belowMinimumAge,firstHireDate:notAfterBirth", "dateOfBirth:notBeforeToday,firstHireDate:notAfterBirth"], shown);
    }

    /// <summary>The rules that do not look at the hidden date are judged as always.</summary>
    [Fact]
    public async Task Another_broken_rule_is_named_beside_a_hidden_date()
    {
        await using var world = new RegistryWorld(mongo, "hcm_rule_beside");
        var former = await FormerAsync(world);
        var desk = await OpenAsync(world, null);
        await desk.DecideAsync(former.Id);

        await desk.SaveAsync("firstHireDate", "2027-03-02");

        var check = await desk.CheckAsync();
        Assert.Equal(["firstHireDate:afterStart"], Findings(check, "errors"));
        Assert.False(check.GetProperty("ready").GetBoolean());
        Assert.Equal("DateOfBirthSource", Assert.Single((await desk.StoredAsync()).Names, name => name == "DateOfBirthSource"));
    }
}
