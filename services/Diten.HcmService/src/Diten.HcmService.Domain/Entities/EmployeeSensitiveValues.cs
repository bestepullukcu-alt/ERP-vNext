namespace Diten.HcmService.Domain.Entities;

/// <summary>The three sensitive values in the clear. They live only in memory; the store holds <see cref="EmployeeProtectedFields"/>.</summary>
public sealed record EmployeeSensitiveValues(DateOnly? DateOfBirth, string? PersonalEmail, string? MobilePhone)
{
    public static readonly EmployeeSensitiveValues Empty = new(null, null, null);

    /// <summary>A record is printed field by field by default; these values must never reach a log or a message.</summary>
    public override string ToString() => nameof(EmployeeSensitiveValues);
}
