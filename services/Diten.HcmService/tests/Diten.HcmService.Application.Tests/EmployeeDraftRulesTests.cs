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

    [Fact]
    public void Without_a_day_the_two_rules_about_today_are_not_judged()
    {
        var draft = Draft(born: new DateOnly(2030, 1, 1));
        Assert.Empty(EmployeeDraftRules.Errors(draft, null));
    }
}
