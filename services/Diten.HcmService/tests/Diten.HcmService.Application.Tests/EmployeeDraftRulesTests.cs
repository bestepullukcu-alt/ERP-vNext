using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Diten.HcmService.Domain.Entities;
using Xunit;

namespace Diten.HcmService.Application.Tests;

/// <summary>The one set of rules of a hiring request: what is required and how the dates relate.</summary>
public sealed class EmployeeDraftRulesTests
{
    private static readonly DateOnly Today = new(2026, 6, 15);

    private static EmployeeDraftSession Draft(Action<EmployeeDraftSession>? change = null, DateOnly? born = null)
    {
        var draft = new EmployeeDraftSession
        {
            LegalEntityId = Guid.NewGuid(),
            PlannedStartDate = new DateOnly(2026, 7, 1),
            WorkerType = "permanent",
            LegalFirstName = "Yapay",
            LegalLastName = "Kişi",
            WorkEmail = "yapay@example.test",
            OrganizationUnitId = Guid.NewGuid(),
            PositionId = Guid.NewGuid(),
            ContractType = "indefinite"
        };
        draft.RevealSensitiveValues(new EmployeeSensitiveValues(born ?? new DateOnly(1990, 1, 1), null, null));
        change?.Invoke(draft);
        return draft;
    }

    [Fact]
    public void A_full_request_misses_nothing_and_breaks_no_rule()
    {
        Assert.Empty(EmployeeDraftRules.Missing(Draft()));
        Assert.Empty(EmployeeDraftRules.Errors(Draft(), Today));
    }

    [Fact]
    public void An_empty_request_misses_the_ten_required_fields()
    {
        var missing = EmployeeDraftRules.Missing(new EmployeeDraftSession());

        Assert.Equal(
            [
                "legalEntityId", "plannedStartDate", "workerType", "legalFirstName", "legalLastName", "dateOfBirth", "workEmail",
                "organizationUnitId", "positionId", "contractType"
            ],
            missing.Select(field => field.Field));
        Assert.Equal([1, 1, 1, 1, 1, 1, 1, 2, 2, 2], missing.Select(field => field.Step));
    }

    [Fact]
    public void A_fixed_term_contract_needs_its_end_date_as_an_eleventh_field()
    {
        var draft = Draft(d => d.ContractType = "fixed-term");
        Assert.Equal(["contractEndDate"], EmployeeDraftRules.Missing(draft).Select(field => field.Field));
    }

    [Fact]
    public void An_indefinite_contract_has_no_end_date()
    {
        var draft = Draft(d => d.ContractEndDate = new DateOnly(2027, 1, 1));
        Assert.Equal(("contractEndDate", DraftRuleReasons.MustBeEmpty),
            EmployeeDraftRules.Errors(draft, Today).Select(e => (e.Field, e.Reason)).Single());
    }

    [Theory]
    [InlineData(2026, 6, 15, true)]
    [InlineData(2026, 6, 14, false)]
    [InlineData(2026, 6, 16, true)]
    public void A_date_of_birth_is_before_today(int year, int month, int day, bool refused)
    {
        var errors = EmployeeDraftRules.Errors(Draft(born: new DateOnly(year, month, day)), Today);
        Assert.Equal(refused, errors.Any(e => e.Reason == DraftRuleReasons.NotBeforeToday));
    }

    [Fact]
    public void A_fixed_term_end_is_neither_before_the_start_nor_before_today()
    {
        var beforeStart = Draft(d => { d.ContractType = "fixed-term"; d.ContractEndDate = new DateOnly(2026, 6, 30); });
        Assert.Equal(DraftRuleReasons.BeforeStart, Assert.Single(EmployeeDraftRules.Errors(beforeStart, Today)).Reason);

        var past = Draft(d => { d.ContractType = "fixed-term"; d.PlannedStartDate = new DateOnly(2026, 1, 1); d.ContractEndDate = Today.AddDays(-1); });
        Assert.Equal(DraftRuleReasons.BeforeToday, Assert.Single(EmployeeDraftRules.Errors(past, Today)).Reason);

        var today = Draft(d => { d.ContractType = "fixed-term"; d.PlannedStartDate = new DateOnly(2026, 1, 1); d.ContractEndDate = Today; });
        Assert.Empty(EmployeeDraftRules.Errors(today, Today));
    }

    [Fact]
    public void A_probation_end_is_not_before_the_start_and_a_first_hire_not_after_it()
    {
        var draft = Draft(d => { d.ProbationEndDate = new DateOnly(2026, 6, 30); d.FirstHireDate = new DateOnly(2026, 7, 2); });
        Assert.Equal(
            [("probationEndDate", DraftRuleReasons.BeforeStart), ("firstHireDate", DraftRuleReasons.AfterStart)],
            EmployeeDraftRules.Errors(draft, Today).Select(e => (e.Field, e.Reason)));
    }

    [Theory]
    [InlineData("2011-07-01", "2026-07-01", false)]
    [InlineData("2011-07-02", "2026-07-01", true)]
    [InlineData("2011-08-01", "2026-07-15", true)]
    [InlineData("2012-02-29", "2027-02-28", true)]
    [InlineData("2012-02-29", "2027-03-01", false)]
    [InlineData("2013-02-28", "2028-02-28", false)]
    [InlineData("2013-03-01", "2028-02-29", true)]
    public void On_the_first_day_a_person_is_at_least_fifteen(string born, string start, bool refused)
    {
        var draft = Draft(d => d.PlannedStartDate = DateOnly.Parse(start, null), DateOnly.Parse(born, null));
        Assert.Equal(refused ? [("dateOfBirth", 1, DraftRuleReasons.BelowMinimumAge)] : [],
            EmployeeDraftRules.Errors(draft, Today).Select(e => (e.Field, e.Step, e.Reason)));
    }

    [Theory]
    [InlineData("2026-07-01", DraftRuleReasons.NotAfterStart)]
    [InlineData("2026-07-02", null)]
    public void A_fixed_term_contract_ends_after_the_first_day(string end, string? reason)
    {
        var draft = Draft(d => { d.ContractType = "fixed-term"; d.ContractEndDate = DateOnly.Parse(end, null); });
        Assert.Equal(reason is null ? [] : [("contractEndDate", reason)], EmployeeDraftRules.Errors(draft, Today).Select(e => (e.Field, e.Reason)));
    }

    [Theory]
    [InlineData("fixed-term", "2026-09-30", null)]
    [InlineData("fixed-term", "2026-10-01", DraftRuleReasons.AfterContractEnd)]
    [InlineData("indefinite", "2026-10-01", null)]
    public void A_probation_ends_within_a_fixed_term_contract(string contract, string probation, string? reason)
    {
        var draft = Draft(d =>
        {
            d.ContractType = contract;
            d.ContractEndDate = contract == "fixed-term" ? new DateOnly(2026, 9, 30) : null;
            d.ProbationEndDate = DateOnly.Parse(probation, null);
        });
        Assert.Equal(reason is null ? [] : [("probationEndDate", reason)], EmployeeDraftRules.Errors(draft, Today).Select(e => (e.Field, e.Reason)));
    }

    [Theory]
    [InlineData("1990-01-01", true)]
    [InlineData("1990-01-02", false)]
    public void A_first_hire_is_after_the_birth(string firstHire, bool refused)
    {
        var draft = Draft(d => d.FirstHireDate = DateOnly.Parse(firstHire, null));
        Assert.Equal(refused ? [("firstHireDate", 2, DraftRuleReasons.NotAfterBirth)] : [],
            EmployeeDraftRules.Errors(draft, Today).Select(e => (e.Field, e.Step, e.Reason)));
    }

    [Fact]
    public void Without_the_date_of_birth_only_its_own_rules_are_left_out()
    {
        var draft = Draft(d => { d.FirstHireDate = new DateOnly(2026, 7, 2); }, Today.AddYears(20));
        Assert.Equal([DraftRuleReasons.AfterStart], EmployeeDraftRules.Errors(draft, Today, withDateOfBirth: false).Select(e => e.Reason));
        Assert.Contains(EmployeeDraftRules.Errors(draft, Today), e => e.Reason == DraftRuleReasons.NotBeforeToday);
        Assert.Contains(EmployeeDraftRules.Errors(draft, Today), e => e.Reason == DraftRuleReasons.NotAfterBirth);
    }

    [Theory]
    [InlineData("2025-06-15", null, "")]
    [InlineData("2025-06-14", null, "plannedStartDate:1:overOneYearAgo")]
    [InlineData("2026-08-31", "2027-02-28", "")]
    [InlineData("2026-08-31", "2027-03-01", "probationEndDate:2:overSixMonths")]
    [InlineData("9999-12-31", "9999-12-31", "")]
    public void What_is_unusual_is_a_warning_and_no_error(string start, string? probation, string expected)
    {
        var draft = Draft(d =>
        {
            d.PlannedStartDate = DateOnly.Parse(start, null);
            d.ProbationEndDate = probation is null ? null : DateOnly.Parse(probation, null);
        });
        Assert.Equal(expected, string.Join(',', EmployeeDraftRules.Warnings(draft, Today).Select(w => $"{w.Field}:{w.Step}:{w.Reason}")));
        Assert.Empty(EmployeeDraftRules.Errors(draft, Today));
        Assert.DoesNotContain(EmployeeDraftRules.Warnings(draft, null), w => w.Reason == DraftRuleReasons.OverOneYearAgo);
    }

    [Fact]
    public void Without_a_day_the_two_rules_about_today_are_not_judged()
    {
        // The start is far ahead, so that the age on that day, which needs no today, says nothing here.
        var draft = Draft(d => d.PlannedStartDate = new DateOnly(2046, 1, 1), new DateOnly(2030, 1, 1));
        Assert.Empty(EmployeeDraftRules.Errors(draft, null));
    }
}
