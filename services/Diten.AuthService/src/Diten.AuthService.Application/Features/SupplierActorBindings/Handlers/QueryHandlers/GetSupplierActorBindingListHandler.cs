using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.SupplierActorBindings.Queries;
using Diten.AuthService.Domain.Enums;
using MediatR;

namespace Diten.AuthService.Application.Features.SupplierActorBindings.Handlers.QueryHandlers;

/// <summary>MOD-0360-FU01 — the caller's tenant's bindings only; a removed binding is listed only when asked for.</summary>
public sealed class GetSupplierActorBindingListHandler
    : IRequestHandler<GetSupplierActorBindingListQuery, Response<SupplierActorBindingListResult>>
{
    public const int MaxPageSize = 100;
    public const string AllStatuses = "All";

    private readonly ISupplierActorBindingRepository _bindings;

    public GetSupplierActorBindingListHandler(ISupplierActorBindingRepository bindings)
    {
        _bindings = bindings;
    }

    public async Task<Response<SupplierActorBindingListResult>> Handle(GetSupplierActorBindingListQuery request, CancellationToken ct)
    {
        var page = Math.Max(request.Page, 1);
        var pageSize = Math.Clamp(request.PageSize, 1, MaxPageSize);

        SupplierActorBindingStatus? status = null;
        var includeRevoked = false;
        var statusText = (request.Status ?? string.Empty).Trim();
        if (statusText.Length > 0)
        {
            if (string.Equals(statusText, AllStatuses, StringComparison.OrdinalIgnoreCase))
            {
                includeRevoked = true;
            }
            else if (Enum.GetNames<SupplierActorBindingStatus>().FirstOrDefault(name =>
                         string.Equals(name, statusText, StringComparison.OrdinalIgnoreCase)) is { } name)
            {
                status = Enum.Parse<SupplierActorBindingStatus>(name);
            }
            else
            {
                return Response<SupplierActorBindingListResult>.Fail("Status must be one of: Active, Revoked, All.", 400);
            }
        }

        var filter = new SupplierBindingListFilter(
            request.LegalEntityId,
            string.IsNullOrWhiteSpace(request.SupplierCode) ? null : request.SupplierCode.Trim(),
            string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim().ToLowerInvariant(),
            status,
            includeRevoked,
            page,
            pageSize);

        var found = await _bindings.ListAsync(request.TenantId, filter, ct);
        var accounts = await _bindings.GetAccountsAsync(request.TenantId, found.Items.Select(x => x.UserId).Distinct().ToArray(), ct);
        var items = found.Items
            .Select(binding => SupplierActorBindingDto.From(binding, accounts.GetValueOrDefault(binding.UserId)))
            .ToArray();

        return Response<SupplierActorBindingListResult>.Success(new SupplierActorBindingListResult(items, found.Total, page, pageSize));
    }
}
