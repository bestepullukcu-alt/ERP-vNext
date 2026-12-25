using Diten.Platform.Common.Persistence;
using Diten.Platform.Domain.Enums.Leave;

namespace Diten.Platform.Domain.Entities.Leave;

/// <summary>
/// MOD-0280-FU02 — one entry of the tenant's leave type catalogue. Deactivated, never deleted. The constructor is private:
/// <see cref="Create"/> is the only way to make a new one, so the locked category is refused for every caller.
/// </summary>
public sealed class LeaveType : TenantScopedEntity
{
    private LeaveType()
    {
    }

    /// <summary><c>^[A-Z][A-Z0-9_]{1,31}$</c>, unique in the tenant, never changes.</summary>
    public required string Code { get; init; }

    /// <summary>At most 200 characters; one text, shown in every language.</summary>
    public required string LabelText { get; set; }

    public LeaveCategory Category { get; init; }

    public LeaveUnit Unit { get; init; }

    /// <summary>False for <see cref="LeaveCategory.Unpaid"/>.</summary>
    public bool ReducesBalance { get; set; }

    public bool RequiresApproval { get; set; } = true;

    /// <summary>0.5–365 in steps of 0.5; empty means no limit.</summary>
    public decimal? MaxDaysPerRequest { get; set; }

    /// <summary>0–365 in steps of 0.5, only when <see cref="ReducesBalance"/>; empty means everything carries over.</summary>
    public decimal? CarryOverLimitDays { get; set; }

    public bool IsActive { get; set; } = true;

    /// <summary>Set once by the first entitlement of the type; nothing sets it yet.</summary>
    public bool HasEntitlements { get; set; }

    /// <summary>The one creation path, for the API and for any later seed. The unit is always <see cref="LeaveUnit.Day"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The category is locked or is not one of the enum's values.</exception>
    public static LeaveType Create(
        Guid id,
        Guid tenantId,
        string code,
        string labelText,
        LeaveCategory category,
        bool reducesBalance,
        bool requiresApproval,
        decimal? maxDaysPerRequest,
        decimal? carryOverLimitDays,
        string createdBy)
    {
        if (category is not (LeaveCategory.Annual or LeaveCategory.Excuse or LeaveCategory.Unpaid or LeaveCategory.Other))
        {
            throw new ArgumentOutOfRangeException(nameof(category), "This leave category cannot be used.");
        }

        return new LeaveType
        {
            Id = id,
            TenantId = tenantId,
            Code = code,
            LabelText = labelText,
            Category = category,
            Unit = LeaveUnit.Day,
            ReducesBalance = reducesBalance,
            RequiresApproval = requiresApproval,
            MaxDaysPerRequest = maxDaysPerRequest,
            CarryOverLimitDays = carryOverLimitDays,
            CreatedBy = createdBy
        };
    }
}
