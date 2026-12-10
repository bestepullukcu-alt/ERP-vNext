using System.Collections.Concurrent;
using System.Reflection;
using MediatR;

namespace Diten.BuildingBlocks.CentralAudit;

/// <summary>
/// BL-501 — the shared pipeline behavior. A request that carries <see cref="ICentralAuditDeclaration"/> and SUCCEEDS
/// leaves exactly one event in the service's outbox; a request that throws or answers a failed envelope leaves none.
///
/// <para>"Succeeded" = no exception AND, when the response has a public <c>bool IsSuccessful</c> (the repo's
/// <c>Response&lt;T&gt;</c> envelope — Inventory, MDM, Procurement, Manufacturing), that flag is true. A response without
/// the flag is judged by the exception alone.</para>
///
/// <para>MOD-0021-FU03 DL-1: the behavior is a thin MediatR adapter — it only calls
/// <see cref="ICentralAuditCommandRunner.RunAsync{T}"/>, the same core a service without MediatR calls.</para>
///
/// <para>Registered by <see cref="CentralAuditServiceCollectionExtensions.AddCentralAudit{TScope}"/>, after the service's own
/// behaviors (innermost: it wraps the handler only, and sees the handler's own exception).</para>
/// </summary>
public sealed class CentralAuditBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private static readonly ConcurrentDictionary<Type, PropertyInfo?> SuccessFlags = new();
    private readonly ICentralAuditCommandRunner _runner;

    public CentralAuditBehavior(ICentralAuditCommandRunner runner)
    {
        _runner = runner;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (request is not ICentralAuditDeclaration declaration)
        {
            return await next();
        }

        return await _runner.RunAsync(
            declaration,
            typeof(TRequest).Name,
            _ => next(),
            response => Succeeded(response)
                ? CentralAuditEnding.Succeeded(declaration.CentralAuditEntityId(response))
                : CentralAuditEnding.NotSucceeded,
            cancellationToken);
    }

    internal static bool Succeeded(object? response)
    {
        if (response is null)
        {
            return true;
        }

        var flag = SuccessFlags.GetOrAdd(
            response.GetType(),
            type => type.GetProperty("IsSuccessful", BindingFlags.Public | BindingFlags.Instance) is { PropertyType: var t } property
                    && t == typeof(bool)
                ? property
                : null);

        return flag is null || (bool)flag.GetValue(response)!;
    }
}
