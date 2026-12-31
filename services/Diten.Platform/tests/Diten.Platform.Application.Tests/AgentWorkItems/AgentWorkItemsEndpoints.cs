using System.Reflection;
using Diten.Platform.API.Controllers;
using Microsoft.AspNetCore.Mvc.Routing;

namespace Diten.Platform.Application.Tests.AgentWorkItems;

/// <summary>The endpoints of <see cref="AgentWorkItemsController"/>, read from the class: one added later is measured too.</summary>
internal static class AgentWorkItemsEndpoints
{
    public static readonly IReadOnlyList<MethodInfo> Actions = [.. typeof(AgentWorkItemsController)
        .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
        .Where(method => method.IsDefined(typeof(HttpMethodAttribute), true))];

    public static bool IsAccess(MethodInfo action) => action.Name == nameof(AgentWorkItemsController.Access);

    public static HttpMethod Method(MethodInfo action) => new(Verb(action).HttpMethods.Single());

    public static string Path(MethodInfo action, Guid? id = null)
    {
        var template = Verb(action).Template;
        return AgentWorkItemsHost.Root
            + (template is null ? "" : "/" + template.Replace("{id}", (id ?? Guid.NewGuid()).ToString(), StringComparison.Ordinal));
    }

    private static HttpMethodAttribute Verb(MethodInfo action) => action.GetCustomAttribute<HttpMethodAttribute>(true)!;
}
