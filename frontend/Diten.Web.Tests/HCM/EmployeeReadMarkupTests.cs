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
/// MOD-0251 DL-10 — the list, the profile and the request summary as the real application draws them. Every text is its
/// key. What is drawn is compared with the committed pages the script tests run against; set HCM_WRITE_FIXTURES=1 to
/// write them again.
/// </summary>
public sealed class EmployeeReadMarkupTests : IClassFixture<EmployeeMarkupApps>
{
    private const string Profile = "/HCM/Employees/Details/22222222-3333-4444-5555-666666666666";
    private const string Request = "/HCM/Employees/Requests/33333333-4444-5555-6666-777777777777";
    private const string List = "/HCM/Employees";

    private static readonly string[] Reader =
    {
        "mod0251.employee.search", "mod0251.employee.view", "mod0251.employee.read-tenant-wide",
        "mod0251.employee.view_sensitive", "mod0251.employee.view_status_history", "mod0251.employee.cancel-any-draft",
        "mdm.legal-entities.read"
    };

    /// <summary>The fifteen fields only the profile has, by name.</summary>
    private static readonly string[] ProfileOnly =
    {
        "noticeDate", "lastWorkingDay", "departureReason", "rehire",
        "interviewDate", "newWorkplace", "leavePaid", "feedback",
        "leaveBalance", "leaveApprover", "holidayCalendar",
        "item", "serialNumber", "issuedOn", "returnedOn"
    };

    /// <summary>The closed fields of the form the profile shows one by one; the lists of rows are cards with no row.</summary>
    private static readonly string[] FromTheForm =
    {
        "systemUser", "offerDate", "noticeDays", "grade", "workplace", "shift", "cardNumber",
        "country", "city", "district", "postalCode", "addressLine", "emergencyName", "emergencyRelation", "emergencyPhone",
        "salutation", "preferredName", "nationality", "gender", "maritalStatus", "identityNumber", "passportNumber",
        "passportExpiry", "workPermitNumber", "workPermitExpiry", "bloodGroup", "healthInsurance", "salary", "currency",
        "paymentMethod", "bankName", "iban", "costCentre", "biography"
    };

    private readonly EmployeeMarkupApps _apps;

    public EmployeeReadMarkupTests(EmployeeMarkupApps apps) => _apps = apps;

    [Theory]
    [InlineData(Profile, true, "employee-profile-open.html")]
    [InlineData(Profile, false, "employee-profile-closed.html")]
    [InlineData(Request, false, "employee-request.html")]
    [InlineData(List, true, "employee-list-open.html")]
    [InlineData(List, false, "employee-list-closed.html")]
    public async Task The_page_the_script_tests_use_is_the_page_the_application_draws(string address, bool shown, string file)
    {
        var page = await PageAsync(address, shown);
        var fixture = Path.Combine(EmployeeFormMarkupTests.Fixtures(), file);
        if (Environment.GetEnvironmentVariable("HCM_WRITE_FIXTURES") == "1")
        {
            await File.WriteAllTextAsync(fixture, page);
        }

        Assert.Equal((await File.ReadAllTextAsync(fixture)).ReplaceLineEndings("\n"), page);
    }

    [Fact]
    public async Task With_the_setting_on_the_profile_has_six_tabs_and_every_field_that_does_not_work_yet_drawn_faded()
    {
        var page = await PageAsync(Profile, true);

        Assert.Equal(new[] { "personal", "job", "background", "documents", "leave", "history" }, Tabs(page));
        Assert.Equal(ProfileOnly.Concat(FromTheForm).Order(StringComparer.Ordinal), Closed(page).Order(StringComparer.Ordinal));
        foreach (var name in Closed(page))
        {
            var field = Regex.Match(page, $"<div class=\"([^\"]*)\" data-preview-field=\"hcm-detail-x-{name}\">").Groups[1].Value;
            Assert.Contains("opacity-50", field.Split(' '));
            Assert.Matches($"<span id=\"hcm-detail-x-{name}\">(NotEntered|NoRecord)</span>", page);
        }

        // The lists of rows that another delivery fills, and the files.
        Assert.Equal(6, Regex.Matches(page, ">NoRecordsYet<").Count);
        Assert.Single(Regex.Matches(page, ">NoFilesYet<"));
        // A leaving, its interview, the leave and the things in hand: for an employee at work only.
        var atWork = page[page.IndexOf("data-active-only", StringComparison.Ordinal)..];
        Assert.Contains("hcm-detail-x-noticeDate", atWork, StringComparison.Ordinal);
        Assert.Contains("hcm-detail-x-feedback", atWork, StringComparison.Ordinal);
        Assert.DoesNotContain("<dl", page, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(null)]
    public async Task With_the_setting_off_or_unset_the_profile_has_three_tabs_and_nothing_of_them(bool? shown)
    {
        var page = await PageAsync(Profile, shown);

        Assert.Equal(new[] { "personal", "job", "history" }, Tabs(page));
        Assert.Empty(Closed(page));
        foreach (var absent in new[] { "data-active-only", "NoRecordsYet", "NoFilesYet", "TabBackground", "TabDocuments", "TabLeave", "GroupAddress" })
        {
            Assert.DoesNotContain(absent, page, StringComparison.Ordinal);
        }
    }

    /// <summary>The record's status has one place on a page: the card of the record.</summary>
    [Theory]
    [InlineData(Profile, "hcm-detail-summaryStatus")]
    [InlineData(Request, "hcm-request-summaryStatus")]
    public async Task The_status_badge_is_drawn_once(string address, string place)
    {
        var page = await PageAsync(address, false);

        Assert.Single(Regex.Matches(page, $"<span class=\"badge[^\"]*\" id=\"{place}\""));
        Assert.DoesNotMatch("data-field=\"(status|requestStatus)\"", page);
    }

    [Fact]
    public async Task The_contact_card_and_the_history_keep_their_permissions()
    {
        var page = await PageAsync(Profile, true, Without("mod0251.employee.view_sensitive", "mod0251.employee.view_status_history"));

        Assert.Equal(new[] { "personal", "job", "background", "documents", "leave" }, Tabs(page));
        Assert.DoesNotContain("hcm-detail-personalEmail", page, StringComparison.Ordinal);
        Assert.DoesNotContain("hcm-detail-mobilePhone", page, StringComparison.Ordinal);
        Assert.DoesNotContain("data-history", page, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(Profile)]
    [InlineData(Request)]
    [InlineData(List)]
    public async Task A_reader_without_the_page_gets_the_refusal_and_no_skeleton(string address)
    {
        var (status, html) = await AnswerAsync(address, true, new[] { "mdm.legal-entities.read" });

        Assert.Equal(HttpStatusCode.Forbidden, status);
        Assert.DoesNotContain("shimmer", html, StringComparison.Ordinal);
        Assert.DoesNotContain("data-preview-field", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_request_is_cancelled_from_its_summary_only_by_a_holder_of_the_key()
    {
        Assert.Contains("id=\"hcm-request-cancel\"", await PageAsync(Request, false), StringComparison.Ordinal);
        Assert.DoesNotContain("hcm-request-cancel\"", await PageAsync(Request, false, Without("mod0251.employee.cancel-any-draft")), StringComparison.Ordinal);
        Assert.DoesNotContain("data-history", await PageAsync(Request, false, Without("mod0251.employee.view_status_history")), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [InlineData(null)]
    public async Task The_account_column_is_in_the_list_only_with_the_setting_on(bool? shown)
    {
        var page = await PageAsync(List, shown);

        Assert.Equal(shown == true, page.Contains("<th>Account</th>", StringComparison.Ordinal));
        Assert.Contains($"data-show-account=\"{(shown == true ? "true" : "false")}\"", page, StringComparison.Ordinal);
        Assert.Equal(
            (shown == true
                ? new[] { "EmployeeNumber", "FullName", "LegalEntity", "OrganizationUnit", "Position", "Manager", "StartDate", "Account", "Status" }
                : new[] { "EmployeeNumber", "FullName", "LegalEntity", "OrganizationUnit", "Position", "Manager", "StartDate", "Status" }),
            Regex.Matches(page, "<th(?: class=\"all\")?>(\\w+)</th>").Select(match => match.Groups[1].Value));
    }

    [Fact]
    public async Task A_reader_who_may_not_see_companies_gets_no_company_filter()
    {
        Assert.Contains("id=\"filterCompany\"", await PageAsync(List, false), StringComparison.Ordinal);

        var page = await PageAsync(List, false, Without("mdm.legal-entities.read"));

        Assert.DoesNotContain("filterCompany", page, StringComparison.Ordinal);
        Assert.Contains("data-can-read-companies=\"false\"", page, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(Profile)]
    [InlineData(Request)]
    [InlineData(List)]
    public async Task No_page_writes_the_name_or_the_code_of_a_permission(string address)
    {
        var page = await PageAsync(address, true);

        Assert.DoesNotMatch("(mod0251|mdm|platform)\\.[a-z]", page);
    }

    private static string[] Without(params string[] permissions) => Reader.Except(permissions).ToArray();

    private static string[] Tabs(string page)
        => Regex.Matches(page, "data-tab-key=\"(\\w+)\"").Select(match => match.Groups[1].Value).ToArray();

    private static string[] Closed(string page)
        => Regex.Matches(page, "data-preview-field=\"hcm-detail-x-(\\w+)\"").Select(match => match.Groups[1].Value).ToArray();

    /// <summary>The screen's own part of the page, with line ends and the forgery token made the same every time.</summary>
    private async Task<string> PageAsync(string address, bool? shown, string[]? permissions = null)
    {
        var (status, html) = await AnswerAsync(address, shown, permissions ?? Reader);
        Assert.True(status == HttpStatusCode.OK, status.ToString());

        var page = address switch
        {
            Profile => EmployeeFormMarkupTests.Element(html, "<div id=\"hcm-employee-detail-page\""),
            Request => EmployeeFormMarkupTests.Element(html, "<div id=\"hcm-employee-request-page\""),
            _ => EmployeeFormMarkupTests.Element(html, "<div id=\"inlineFilterHost\"") + "\n"
                + EmployeeFormMarkupTests.Element(html, "<div id=\"hcm-employee-registry-page\"")
        };
        page = Regex.Replace(page, "(name=\"__RequestVerificationToken\" type=\"hidden\" value=\")[^\"]*\"", "$1token-1\"");
        var lines = page.ReplaceLineEndings("\n").Split('\n').Select(line => line.TrimEnd()).Where(line => line.Length > 0);
        return string.Join('\n', lines) + "\n";
    }

    private async Task<(HttpStatusCode Status, string Html)> AnswerAsync(string address, bool? shown, string[] permissions)
    {
        var app = _apps.For(shown);
        var client = app.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = false });
        var settings = app.Services.GetRequiredService<IConfiguration>();
        var token = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
            issuer: settings["JwtSettings:Issuer"],
            audience: settings["JwtSettings:Audience"],
            claims: permissions.Select(permission => new Claim("permission", permission))
                .Append(new Claim("tenant_id", "11111111-2222-3333-4444-555555555555"))
                .Append(new Claim("actor_type", "tenant_user"))
                .Append(new Claim("sub", Guid.NewGuid().ToString("D"))),
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings["JwtSettings:Secret"]!)), SecurityAlgorithms.HmacSha256)));
        using var request = new HttpRequestMessage(HttpMethod.Get, address);
        request.Headers.Add("Cookie", $"access_token={token}");

        var answer = await client.SendAsync(request);
        return (answer.StatusCode, await answer.Content.ReadAsStringAsync());
    }
}
