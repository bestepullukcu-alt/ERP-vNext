using Diten.Platform.Application.Features.Leave;
using Diten.Platform.Application.Features.Leave.Commands;
using Diten.Platform.Application.Features.Leave.Validators;
using Diten.Platform.Domain.Entities.Leave;
using Diten.Platform.Domain.Enums.Leave;
using FluentValidation;
using Xunit;

namespace Diten.Platform.Application.Tests.Leave;

/// <summary>MOD-0280-FU02 — the two validators and the entity's one creation path, without a server.</summary>
public sealed class LeaveTypeValidatorTests
{
    private static readonly CreateLeaveTypeRequest ValidCreate = new(
        "ANNUAL", "Annual leave", "annual", "day", ReducesBalance: true, RequiresApproval: null, MaxDaysPerRequest: null, CarryOverLimitDays: null);

    private static readonly UpdateLeaveTypeRequest ValidUpdate = new(
        1, "ANNUAL", "Annual leave", "annual", "day", ReducesBalance: true, RequiresApproval: null, MaxDaysPerRequest: null, CarryOverLimitDays: null);

    [Fact]
    public void A_complete_request_passes()
    {
        Assert.Null(FirstCode(ValidCreate));
        Assert.Null(FirstCode(ValidUpdate));
    }

    [Fact]
    public void An_empty_request_is_refused_with_a_named_code()
    {
        Assert.Equal(LeaveReasonCodes.TypeCodeInvalid, FirstCode(new CreateLeaveTypeRequest(null, null, null, null, null, null, null, null)));
        Assert.Equal(LeaveReasonCodes.TypeLabelRequired, FirstCode(new UpdateLeaveTypeRequest(null, null, null, null, null, null, null, null, null)));
    }

    [Theory]
    [InlineData("AB", true)]
    [InlineData("A1_B", true)]
    [InlineData("ABCDEFGHIJKLMNOPQRSTUVWXYZ012345", true)] // 32
    [InlineData("ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456", false)] // 33
    [InlineData("A", false)]
    [InlineData("annual", false)] // never raised to capitals for the caller
    [InlineData("1ANNUAL", false)]
    [InlineData("MG-IZN-01", false)] // no hyphen: a typed code can never equal an automatic one
    [InlineData("ANNUAL\n", false)]
    [InlineData("İZİN", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void The_code_follows_the_pattern(string? code, bool valid)
        => Assert.Equal(valid ? null : LeaveReasonCodes.TypeCodeInvalid, FirstCode(ValidCreate with { Code = code }));

    [Theory]
    [InlineData(200, true)]
    [InlineData(201, false)]
    public void A_label_is_at_most_200_characters(int length, bool valid)
    {
        var expected = valid ? null : LeaveReasonCodes.TypeLabelTooLong;
        Assert.Equal(expected, FirstCode(ValidCreate with { LabelText = new string('x', length) }));
        Assert.Equal(expected, FirstCode(ValidUpdate with { LabelText = new string('x', length) }));
    }

    [Theory]
    [InlineData("0", true, true)]
    [InlineData("0.5", true, true)]
    [InlineData("365", true, true)]
    [InlineData("-0.5", true, false)]
    [InlineData("0.3", true, false)]
    [InlineData("365.5", true, false)]
    [InlineData("5", false, false)] // a type that does not reduce the balance carries nothing over
    [InlineData(null, false, true)]
    public void The_carry_over_limit_is_checked_with_the_balance(string? days, bool reducesBalance, bool valid)
    {
        var limit = days is null ? (decimal?)null : decimal.Parse(days, System.Globalization.CultureInfo.InvariantCulture);
        var expected = valid ? null : LeaveReasonCodes.TypeCarryOverLimitInvalid;
        Assert.Equal(expected, FirstCode(ValidCreate with { ReducesBalance = reducesBalance, CarryOverLimitDays = limit }));
        Assert.Equal(expected, FirstCode(ValidUpdate with { ReducesBalance = reducesBalance, CarryOverLimitDays = limit }));
    }

    [Fact]
    public void No_code_path_builds_a_health_type()
    {
        Assert.Empty(typeof(LeaveType).GetConstructors()); // Create is the only door
        Assert.Throws<ArgumentOutOfRangeException>(() => Build(LeaveCategory.Health));
        Assert.Throws<ArgumentOutOfRangeException>(() => Build((LeaveCategory)99));

        foreach (var category in Enum.GetValues<LeaveCategory>().Where(c => c != LeaveCategory.Health))
        {
            Assert.Equal((category, LeaveUnit.Day), (Build(category).Category, Build(category).Unit));
        }
    }

    private static LeaveType Build(LeaveCategory category)
        => LeaveType.Create(Guid.NewGuid(), Guid.NewGuid(), "ANY", "Label", category, false, true, null, null, "test");

    private static string? FirstCode(CreateLeaveTypeRequest request)
        => FirstCode(new CreateLeaveTypeValidator(), new CreateLeaveTypeCommand(request, "c"));

    private static string? FirstCode(UpdateLeaveTypeRequest request)
        => FirstCode(new UpdateLeaveTypeValidator(), new UpdateLeaveTypeCommand(Guid.NewGuid(), request, "c"));

    private static string? FirstCode<T>(IValidator<T> validator, T command)
        => validator.Validate(command).Errors.FirstOrDefault()?.ErrorCode;
}
