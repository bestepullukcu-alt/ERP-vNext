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

/// <summary>
/// Every action of the service needs tenant-wide access next to its own permission, without saying so itself. It runs after
/// the permission check, so that a caller without it gets 403, and before the request is read, so that nothing about a record
/// is learnt from a malformed request. The answer is the one for a record that does not exist.
/// </summary>
public sealed class TenantWideAccessFilter : IAsyncResourceFilter
{
    public const string Permission = "mod0251.employee.read-tenant-wide";

    /// <summary>
    /// The draft actions that do not ask for it yet: a draft is still opened and edited by its owner alone. To be emptied
    /// when the hiring form is built.
    /// </summary>
    public static readonly IReadOnlySet<(Type Controller, string Action)> Exempt = new HashSet<(Type, string)>
    {
        (typeof(EmployeeDraftsController), nameof(EmployeeDraftsController.Create)),
        (typeof(EmployeeDraftsController), nameof(EmployeeDraftsController.Get)),
        (typeof(EmployeeDraftsController), nameof(EmployeeDraftsController.Patch)),
        (typeof(EmployeeDraftsController), nameof(EmployeeDraftsController.Submit))
    };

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

        context.Result = new NotFoundObjectResult(Response<object>.Fail(
            action.ControllerTypeInfo.AsType() == typeof(EmployeeDraftsController) ? "Draft session not found." : "Employee not found.",
            StatusCodes.Status404NotFound));
    }
}
