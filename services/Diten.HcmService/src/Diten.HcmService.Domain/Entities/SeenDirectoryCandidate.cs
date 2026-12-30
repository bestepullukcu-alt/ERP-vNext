namespace Diten.HcmService.Domain.Entities;

/// <summary>
/// A candidate that only the directory knew, as it was when the decision was taken; it cannot be read again later. Neither why
/// it was a candidate nor any contact value or date is kept.
/// </summary>
public sealed class SeenDirectoryCandidate
{
    public Guid PersonId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? EmployeeNumber { get; set; }
    public string Status { get; set; } = string.Empty;
}
