using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>The stored state of an employment as the screens name it; a value they do not know is shown empty.</summary>
internal static class EmployeeStates
{
    public static string OfEmployment(string? stored)
        => stored switch
        {
            EmploymentStatuses.Pending => EmployeeRegistryStatuses.PendingStart,
            EmploymentStatuses.Active or EmploymentStatuses.LegacyActive => EmployeeRegistryStatuses.Active,
            EmploymentStatuses.Cancelled => EmployeeRegistryStatuses.Cancelled,
            _ => string.Empty
        };
}
