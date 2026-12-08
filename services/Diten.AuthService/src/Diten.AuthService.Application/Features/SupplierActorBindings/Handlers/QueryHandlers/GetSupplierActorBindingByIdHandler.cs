using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.SupplierActorBindings.Queries;
using MediatR;

namespace Diten.AuthService.Application.Features.SupplierActorBindings.Handlers.QueryHandlers;

/// <summary>
/// MOD-0360-FU01 — one binding. A missing binding and another tenant's binding answer the SAME 404 body (no
/// cross-tenant existence disclosure).
/// </summary>
public sealed class GetSupplierActorBindingByIdHandler
    : IRequestHandler<GetSupplierActorBindingByIdQuery, Response<SupplierActorBindingDto>>
{
    private readonly ISupplierActorBindingRepository _bindings;

    public GetSupplierActorBindingByIdHandler(ISupplierActorBindingRepository bindings)
    {
        _bindings = bindings;
    }

    public async Task<Response<SupplierActorBindingDto>> Handle(GetSupplierActorBindingByIdQuery request, CancellationToken ct)
    {
        var binding = await _bindings.GetByIdAsync(request.TenantId, request.Id, ct);
        if (binding is null)
        {
            return SupplierBindingErrorCodes.NotFoundRefusal<SupplierActorBindingDto>();
        }

        var accounts = await _bindings.GetAccountsAsync(request.TenantId, [binding.UserId], ct);
        return Response<SupplierActorBindingDto>.Success(SupplierActorBindingDto.From(binding, accounts.GetValueOrDefault(binding.UserId)));
    }
}
