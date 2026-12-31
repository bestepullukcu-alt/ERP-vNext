namespace Diten.HcmService.Domain.Entities;

/// <summary>The three sensitive values in the clear. They live only in memory; the store holds <see cref="EmployeeProtectedFields"/>.</summary>
public sealed record EmployeeSensitiveValues(DateOnly? DateOfBirth, string? PersonalEmail, string? MobilePhone)
{
    public static readonly EmployeeSensitiveValues Empty = new(null, null, null);

    /// <summary>Only on a draft: the date of birth its owner had entered before a record's date was put over it.</summary>
    public DateOnly? EnteredDateOfBirth { get; init; }

    /// <summary>A record is printed field by field by default; these values must never reach a log or a message.</summary>
    public override string ToString() => nameof(EmployeeSensitiveValues);
}
