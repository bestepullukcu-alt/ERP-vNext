using Diten.HcmService.Api.Controllers.Hcm;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Diten.HcmService.Infrastructure.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Diten.HcmService.Api.Security;

/// <summary>Marks a list: without tenant-wide access it answers that there is nothing, not that nothing was found.</summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class EmptyListWithoutTenantWideAttribute : Attribute;

/// <summary>Marks an action that names no record, so there is nothing to hide behind "not found": it answers 403.</summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class ForbiddenWithoutTenantWideAttribute : Attribute;

/// <summary>
/// Every action of the service needs tenant-wide access next to its own permission, without saying so itself. It runs after
/// the permission check, so that a caller without it gets 403, and before the request is read, so that nothing about a record
/// is learnt from a malformed request. The answer is the one for a record that does not exist.
/// </summary>
public sealed class TenantWideAccessFilter : IAsyncResourceFilter
{
    public const string Permission = "mod0251.employee.read-tenant-wide";

    /// <summary>
    /// Actions that do not ask for it. There are none: only the employee's own record (a later slice) may ever be listed here.
    /// </summary>
    public static readonly IReadOnlySet<(Type Controller, string Action)> Exempt = new HashSet<(Type, string)>();

    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        if (context.ActionDescriptor is not ControllerActionDescriptor action
            || Exempt.Contains((action.ControllerTypeInfo.AsType(), action.MethodInfo.Name))
            || PermissionClaims.Has(context.HttpContext.User, Permission))
        {
            await next();
            return;
        }

        if (action.MethodInfo.IsDefined(typeof(EmptyListWithoutTenantWideAttribute), inherit: true))
        {
            context.Result = new OkObjectResult(Response<EmployeeRegistrySearchResponse>.Success(
                new EmployeeRegistrySearchResponse([], 0, 0, new DirectoryStates(NamedValue.Ok, NamedValue.Ok))));
            return;
        }

        if (action.MethodInfo.IsDefined(typeof(ForbiddenWithoutTenantWideAttribute), inherit: true))
        {
            context.Result = new ForbidResult();
            return;
        }

        context.Result = new NotFoundObjectResult(Response<object>.Fail(
            action.ControllerTypeInfo.AsType() == typeof(EmployeeDraftsController) ? "Draft session not found." : "Employee not found.",
            StatusCodes.Status404NotFound));
    }
}
