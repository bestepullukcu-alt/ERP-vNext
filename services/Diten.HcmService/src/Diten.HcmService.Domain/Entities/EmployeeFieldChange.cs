namespace Diten.HcmService.Domain.Entities;

public sealed class EmployeeFieldChange
{
    public string Field { get; set; } = string.Empty;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
}
