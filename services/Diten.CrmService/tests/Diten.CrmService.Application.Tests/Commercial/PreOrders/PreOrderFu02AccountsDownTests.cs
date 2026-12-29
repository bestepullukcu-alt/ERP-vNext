using System.Reflection;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Commercial.PreOrders;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Commands;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Queries;
using Diten.CrmService.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Diten.CrmService.Application.Tests.Commercial.PreOrders;

/// <summary>MOD-0168-FU02 DL-1 — an account store that does not answer is 503 in the context, the preview and the order: no exception
/// reaches the caller and nothing is written.</summary>
public sealed class PreOrderFu02AccountsDownTests : PreOrderTestBase
{
    public PreOrderFu02AccountsDownTests() : base(services =>
    {
        var accounts = DispatchProxy.Create<IAccountRepository, DownAccounts>();
        ((DownAccounts)(object)accounts).Inner = (IAccountRepository)services.Last(s => s.ServiceType == typeof(IAccountRepository)).ImplementationInstance!;
        services.AddSingleton(accounts);
    })
    {
    }

    /// <summary>The world's accounts; while down, every read fails as the store's driver does.</summary>
    public class DownAccounts : DispatchProxy
    {
        internal IAccountRepository Inner = null!;
        internal bool Down;

        protected override object? Invoke(MethodInfo? method, object?[]? args)
            => Down ? throw new TimeoutException("The account store does not answer.") : method!.Invoke(Inner, args);
    }

    [Fact]
    public async Task F7_accounts_that_cannot_be_read_are_503_everywhere_and_nothing_changes()
    {
        var draft = await Draft();
        await Sign(draft.Id);
        var version = W.Stored(draft.Id).Version;
        ((DownAccounts)(object)W.Get<IAccountRepository>()).Down = true;

        void Unavailable<T>(Response<T> r) => Assert.Equal((503, PreOrderErrors.ContextUnavailable), (r.StatusCode, Code(r)));
        Unavailable(await W.Send(new GetPreOrderContextQuery(PreOrderWorld.Depot), PreOrderWorld.Rep));
        Unavailable(await W.Send(new PreviewPreOrderQuery(new PreOrderPreviewInput(PreOrderWorld.Pharmacy, [Line("TUT")], PreOrderWorld.Depot))));
        Unavailable(await W.Send(new CreatePreOrderCommand(Input())));
        Unavailable(await W.Send(new UpdatePreOrderCommand(draft.Id, Input() with { Note = "Başka not" })));
        Unavailable(await Submit(draft.Id));

        Assert.Equal(version, Assert.Single(W.Orders.Store).Version);
        Assert.NotNull(W.Stored(draft.Id).Signature);
        Ok(await W.Send(new GetPreOrderContextQuery(), PreOrderWorld.Rep));            // no depot asked, no account read
    }
}
