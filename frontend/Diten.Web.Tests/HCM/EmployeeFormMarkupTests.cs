using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace Diten.Web.Tests.HCM;

/// <summary>
/// MOD-0251 DL-10 — the hiring form as the real application draws it, with the fields that do not work yet shown and
/// hidden. Every text is its key. What is drawn is compared with the two committed pages the script tests run against, so
/// that they never run against a page the application no longer draws. Set HCM_WRITE_FIXTURES=1 to write them again.
/// </summary>
public sealed class EmployeeFormMarkupTests : IClassFixture<EmployeeMarkupApps>
{
    private const string NewForm = "/HCM/Employees/Create";
    private const string SavedForm = "/HCM/Employees/Edit/22222222-3333-4444-5555-666666666666";
    private static readonly Guid Tenant = Guid.Parse("11111111-2222-3333-4444-555555555555");

    /// <summary>The fields of the form that have a place and do not work yet, by name.</summary>
    private static readonly string[] Closed =
    {
        "systemUser",
        "offerDate", "noticeDays", "grade", "workplace", "shift", "cardNumber",
        "country", "city", "district", "postalCode", "addressLine", "emergencyName", "emergencyRelation", "emergencyPhone",
        "salutation", "preferredName", "nationality", "gender", "maritalStatus", "identityNumber", "passportNumber",
        "passportExpiry", "workPermitNumber", "workPermitExpiry", "bloodGroup", "healthInsurance", "salary", "currency",
        "paymentMethod", "bankName", "iban", "costCentre", "dependantName", "dependantRelation", "dependantBirthDate",
        "biography", "school", "fieldOfStudy", "graduationYear", "previousCompany", "previousRole", "previousFrom",
        "previousTo", "skill", "skillLevel", "language", "languageLevel", "certificateName", "certificateIssuer",
        "certificateExpiry",
        "documentType", "documentExpiry"
    };

    private static readonly string[] Working =
    {
        "legalEntityId", "plannedStartDate", "workerType", "legalFirstName", "legalMiddleName", "legalLastName", "dateOfBirth",
        "workEmail", "organizationUnitId", "positionId", "contractType", "workMode", "contractEndDate", "probationEndDate",
        "firstHireDate", "personalEmail", "mobilePhone"
    };

    private readonly EmployeeMarkupApps _apps;

    public EmployeeFormMarkupTests(EmployeeMarkupApps apps) => _apps = apps;

    [Theory]
    [InlineData(true, "employee-form-open.html")]
    [InlineData(false, "employee-form-closed.html")]
    public async Task The_form_the_script_tests_use_is_the_form_the_application_draws(bool shown, string file)
    {
        var page = await FormAsync(shown);
        var fixture = Path.Combine(Fixtures(), file);
        if (Environment.GetEnvironmentVariable("HCM_WRITE_FIXTURES") == "1")
        {
            await File.WriteAllTextAsync(fixture, page);
        }

        Assert.Equal((await File.ReadAllTextAsync(fixture)).ReplaceLineEndings("\n"), page);
    }

    [Theory]
    [InlineData(NewForm)]
    [InlineData(SavedForm)]
    public async Task With_the_setting_on_every_field_that_does_not_work_yet_is_drawn_closed_and_empty(string address)
    {
        var page = await FormAsync(true, address);

        Assert.Equal(
            Closed.Order(StringComparer.Ordinal),
            Regex.Matches(page, "data-closed-field=\"(\\w+)\"").Select(match => match.Groups[1].Value).Order(StringComparer.Ordinal));
        foreach (var name in Closed)
        {
            var control = Regex.Match(page, $"<(input|select|textarea)\\b[^>]*id=\"hcm-x-{name}\"[^>]*>").Value;
            Assert.Contains("disabled", control, StringComparison.Ordinal);
            Assert.DoesNotMatch("\\s(name|value|required)\\b", control);
            Assert.Contains($"for=\"hcm-x-{name}\"", page, StringComparison.Ordinal);
            Assert.DoesNotContain($"data-field=\"{name}\"", page, StringComparison.Ordinal);
        }

        // A closed select offers nothing but its placeholder.
        foreach (Match select in Regex.Matches(page, "<select id=\"hcm-x-\\w+\"[\\s\\S]*?</select>"))
        {
            Assert.Equal("SelectPlaceholder", Assert.Single(Regex.Matches(select.Value, "<option value=\"\">([^<]*)</option>")).Groups[1].Value);
            Assert.Single(Regex.Matches(select.Value, "<option\\b"));
        }

        // The seven buttons that would add one more row are there and closed.
        Assert.Equal(
            new[] { "AddPerson", "AddSchool", "AddJob", "AddSkill", "AddLanguage", "AddCertificate", "AddFile" },
            Regex.Matches(page, "<button type=\"button\" class=\"btn btn-sm btn-label-primary mt-3\" disabled><i [^>]*></i>(\\w+)</button>")
                .Select(match => match.Groups[1].Value));

        Assert.Equal(Working, Fields(page));
        Assert.Equal(new[] { "person", "job", "contact", "personal", "background", "documents", "review" }, Steps(page));
        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7 }, Numbers(page));
        Assert.Equal(new[] { "person", "job", "contact" }, ReviewCards(page));
        Assert.Contains("StepContactAddress", page, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(false, NewForm)]
    [InlineData(null, NewForm)]
    [InlineData(false, SavedForm)]
    [InlineData(null, SavedForm)]
    public async Task With_the_setting_off_or_unset_nothing_of_them_is_drawn(bool? shown, string address)
    {
        // The whole answer, not the form's part of it: nothing of them may reach the browser anywhere.
        var body = await BodyAsync(shown, address);
        var page = Form(body);

        Assert.DoesNotContain("data-closed-field", body, StringComparison.Ordinal);
        Assert.DoesNotContain("hcm-x-", body, StringComparison.Ordinal);
        Assert.DoesNotContain("StepContactAddress", body, StringComparison.Ordinal);
        Assert.DoesNotContain("StepDocuments", body, StringComparison.Ordinal);
        Assert.DoesNotContain("data-closed-field", page, StringComparison.Ordinal);
        Assert.DoesNotContain("hcm-x-", page, StringComparison.Ordinal);
        Assert.DoesNotContain("StepContactAddress", page, StringComparison.Ordinal);
        Assert.DoesNotContain("StepDocuments", page, StringComparison.Ordinal);
        Assert.Equal(Working, Fields(page));
        Assert.Equal(new[] { "person", "job", "contact", "review" }, Steps(page));
        // The numbers follow the steps that are drawn: no gap where one was left out.
        Assert.Equal(new[] { 1, 2, 3, 4 }, Numbers(page));
        // The review has a card for each step that has a field to read, and no empty one.
        Assert.Equal(new[] { "person", "job", "contact" }, ReviewCards(page));
    }

    /// <summary>The cards of the review are drawn as those of the request summary: icon, line under the title, two columns.</summary>
    [Fact]
    public async Task The_cards_of_the_review_have_their_icon_their_line_and_two_columns()
    {
        var page = await FormAsync(false);

        var cards = Regex.Matches(page, "<section class=\"card backbone-preview-section[\\s\\S]*?</section>").Select(match => match.Value).ToArray();
        var expected = new[] { ("bx-buildings", "SummaryPersonText"), ("bx-briefcase", "SummaryJobText"), ("bx-envelope", "SummaryContactText") };
        Assert.Equal(expected.Length, cards.Length);
        foreach (var (card, (icon, line)) in cards.Zip(expected))
        {
            Assert.Matches($"<h6 class=\"card-section-title mb-1\"><i class=\"bx {icon}\"", card);
            Assert.Contains($"<div class=\"card-section-desc\">{line}</div>", card, StringComparison.Ordinal);
            var fields = Regex.Matches(card, "data-preview-field=").Count;
            Assert.Equal(fields, Regex.Matches(card, "<div class=\"col-12 col-md-6\">").Count);
            Assert.Contains(">Fix</button>", card, StringComparison.Ordinal);
        }
    }

    /// <summary>
    /// Nothing stands above the first card of the review: the column holds a result box that is empty until a decision, so
    /// the column has no gap of its own and each card keeps its distance below.
    /// </summary>
    [Fact]
    public async Task The_review_starts_at_the_same_height_as_the_other_steps()
    {
        var page = await FormAsync(false);

        Assert.Contains("<div id=\"hcm-review\">", page, StringComparison.Ordinal);
        Assert.Contains("<section class=\"card mb-4 d-none\" data-review=\"candidates\">", page, StringComparison.Ordinal);
        Assert.Contains("<div class=\"card mb-4 d-none\" data-review=\"status\">", page, StringComparison.Ordinal);
        Assert.Contains("<div id=\"hcm-decision-result\" role=\"status\" aria-live=\"polite\"></div>", page, StringComparison.Ordinal);
    }

    /// <summary>Only the setting of the server decides: nothing sent with the request turns the fields on.</summary>
    [Fact]
    public async Task The_request_cannot_turn_them_on()
    {
        var page = await FormAsync(
            false,
            "/HCM/Employees/Create?ShowPendingFields=true&FeatureFlags:ShowPendingEmployeeFields=true",
            request => request.Headers.Add("ShowPendingFields", "true"));

        Assert.DoesNotContain("data-closed-field", page, StringComparison.Ordinal);
        Assert.Equal(new[] { "person", "job", "contact", "review" }, Steps(page));
    }

    private static string[] Fields(string page)
        => Regex.Matches(page, "data-field=\"(\\w+)\"").Select(match => match.Groups[1].Value).ToArray();

    private static string[] Steps(string page)
        => Regex.Matches(page, "data-step-key=\"(\\w+)\"").Select(match => match.Groups[1].Value).ToArray();

    private static int[] Numbers(string page)
        => Regex.Matches(page, "<span class=\"bs-stepper-circle[^\"]*\">(\\d+)<").Select(match => int.Parse(match.Groups[1].Value)).ToArray();

    private static string[] ReviewCards(string page)
        => Regex.Matches(page, "id=\"hcm-review-fix-(\\w+)\"").Select(match => match.Groups[1].Value).ToArray();

    /// <summary>The form's own part of the page, with line ends and the forgery token made the same every time.</summary>
    private async Task<string> FormAsync(bool? shown, string address = NewForm, Action<HttpRequestMessage>? with = null)
        => Form(await BodyAsync(shown, address, with));

    private static string Form(string html)
    {
        var page = Element(html, "<div id=\"hcm-employee-form-page\"");
        page = Regex.Replace(page, "(name=\"__RequestVerificationToken\" type=\"hidden\" value=\")[^\"]*\"", "$1token-1\"");
        var lines = page.ReplaceLineEndings("\n").Split('\n').Select(line => line.TrimEnd()).Where(line => line.Length > 0);
        return string.Join('\n', lines) + "\n";
    }

    private async Task<string> BodyAsync(bool? shown, string address = NewForm, Action<HttpRequestMessage>? with = null)
    {
        var app = _apps.For(shown);
        var client = app.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = false });
        var settings = app.Services.GetRequiredService<IConfiguration>();
        var token = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
            issuer: settings["JwtSettings:Issuer"],
            audience: settings["JwtSettings:Audience"],
            claims: new[] { "mod0251.employee.create_draft", "mod0251.employee.read-tenant-wide", "mdm.legal-entities.read" }
                .Select(permission => new Claim("permission", permission))
                .Append(new Claim("tenant_id", Tenant.ToString("D")))
                .Append(new Claim("actor_type", "tenant_user"))
                .Append(new Claim("sub", Guid.NewGuid().ToString("D"))),
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings["JwtSettings:Secret"]!)), SecurityAlgorithms.HmacSha256)));
        using var request = new HttpRequestMessage(HttpMethod.Get, address);
        request.Headers.Add("Cookie", $"access_token={token}");
        with?.Invoke(request);

        var answer = await client.SendAsync(request);
        var html = await answer.Content.ReadAsStringAsync();
        Assert.True(answer.StatusCode == HttpStatusCode.OK, answer.StatusCode.ToString());
        return html;
    }

    internal static string Element(string html, string opening)
    {
        var start = html.IndexOf(opening, StringComparison.Ordinal);
        Assert.True(start >= 0, "The form is not on the page.");
        var depth = 0;
        foreach (Match tag in Regex.Matches(html[start..], "<div\\b|</div>"))
        {
            depth += tag.Value == "</div>" ? -1 : 1;
            if (depth == 0)
            {
                return html.Substring(start, tag.Index + tag.Length);
            }
        }

        throw new InvalidOperationException("The form is not closed.");
    }

    internal static string Fixtures()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "Diten.Web.Tests.csproj")))
        {
            folder = folder.Parent;
        }

        Assert.NotNull(folder);
        return Path.Combine(folder!.FullName, "HCM", "Fixtures");
    }

    /// <summary>Every text is the name of its key.</summary>
    internal sealed class Keys : IStringLocalizerFactory, IStringLocalizer
    {
        public LocalizedString this[string name] => new(name, name);

        public LocalizedString this[string name, params object[] arguments] => new(name, name);

        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => Array.Empty<LocalizedString>();

        public IStringLocalizer Create(Type resourceSource) => this;

        public IStringLocalizer Create(string baseName, string location) => this;
    }
}
