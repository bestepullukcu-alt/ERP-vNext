using Diten.HcmService.Application;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Diten.HcmService.Application.Tests;

/// <summary>What every query handler and the two draft queries without other input ask of a request.</summary>
public sealed class QueryRequestRuleTests
{
    public static IEnumerable<object[]> QueryHandlers()
        => typeof(GetEmployeeQuery).Assembly.GetTypes()
            .Where(type => !type.IsAbstract && type.GetInterfaces().Any(contract =>
                contract.IsGenericType
                && contract.GetGenericTypeDefinition() == typeof(IRequestHandler<,>)
                && contract.GetGenericArguments()[0].Namespace == typeof(GetEmployeeQuery).Namespace))
            .Select(type => new object[] { type });

    [Theory]
    [MemberData(nameof(QueryHandlers))]
    public async Task A_query_handler_refuses_a_missing_request(Type handler)
    {
        var constructor = Assert.Single(handler.GetConstructors());
        // The request is checked first, so nothing the handler was built with is touched.
        var instance = constructor.Invoke(new object?[constructor.GetParameters().Length]);
        var handle = handler.GetMethod("Handle")!;

        var refused = await Assert.ThrowsAsync<ArgumentNullException>(
            () => (Task)handle.Invoke(instance, [null, CancellationToken.None])!);

        Assert.Equal("request", refused.ParamName);
    }

    [Fact]
    public void The_check_and_the_choices_of_a_draft_refuse_an_empty_id()
    {
        using var services = new ServiceCollection().AddApplication().BuildServiceProvider();
        var check = Assert.Single(services.GetServices<IValidator<CheckEmployeeDraftQuery>>());
        var options = Assert.Single(services.GetServices<IValidator<GetEmployeeDraftOptionsQuery>>());

        Assert.False(check.Validate(new CheckEmployeeDraftQuery(Guid.Empty)).IsValid);
        Assert.True(check.Validate(new CheckEmployeeDraftQuery(Guid.NewGuid())).IsValid);
        Assert.False(options.Validate(new GetEmployeeDraftOptionsQuery(Guid.Empty)).IsValid);
        Assert.True(options.Validate(new GetEmployeeDraftOptionsQuery(Guid.NewGuid())).IsValid);
    }
}
