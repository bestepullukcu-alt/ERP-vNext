using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Domain.Entities;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Handlers;

internal static class EmployeeDraftHandlerHelpers
{
    public static bool TryGetTenantId(ITenantContext tenantContext, out Guid tenantId)
    {
        tenantId = tenantContext.TenantId ?? Guid.Empty;
        return tenantContext.HasTenant && tenantId != Guid.Empty;
    }

    /// <summary>A draft belongs to one user of one tenant, so its endpoints need both.</summary>
    public static bool TryGetCaller(ITenantContext tenantContext, IUserContext userContext, out Guid tenantId, out Guid userId)
    {
        userId = userContext.UserId ?? Guid.Empty;
        return TryGetTenantId(tenantContext, out tenantId) && userId != Guid.Empty;
    }

    public static Response<T> MissingCaller<T>()
        => Response<T>.Fail("Tenant and user context are required.", 400);

    /// <summary>The same answer for a draft that does not exist, is another tenant's, or is another user's.</summary>
    public static Response<T> DraftNotFound<T>()
        => Response<T>.Fail("Draft session not found.", 404);

    /// <summary>The draft changed since the caller read it, or is being changed right now.</summary>
    public static Response<T> Conflict<T>()
        => Response<T>.Fail(HcmResponseCodes.Conflict, 409);

    public static Response<T> MissingTenant<T>()
        => Response<T>.Fail("Tenant context is required.", 400);

    public static bool IsStale(string? ifMatch, EmployeeDraftSession draftSession)
        => string.IsNullOrWhiteSpace(ifMatch) || !string.Equals(ifMatch, draftSession.ETag, StringComparison.Ordinal);

    /// <summary>Opens the sensitive values of a draft that was read. A value that does not open stops the request.</summary>
    public static void Reveal(EmployeeDraftSession draftSession, IEmployeeFieldProtector protector)
    {
        try
        {
            draftSession.RevealSensitiveValues(
                protector.Open(EmployeeProtectedRecord.Draft(draftSession.TenantId, draftSession.Id), draftSession.Protected));
        }
        catch (EmployeeProtectedFieldUnreadableException exception)
        {
            throw exception.ForRequest(draftSession);
        }
    }
}
