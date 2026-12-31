using Diten.Platform.Application.Features.WorkAggregation;
using Diten.Platform.Application.Features.WorkAggregation.Queries;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Enums.Tasks;
using Diten.Platform.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Diten.Platform.Application.Tests.WorkAggregation;

/// <summary>
/// MOD-0024-FU01 AC-16a — a task's <c>updatedAt</c>, measured where it is decided: the production repository stamps the
/// record when it writes it, and the board reports that stamp.
/// </summary>
public sealed class WorkItemUpdatedAtMongoTests
{
    private static readonly DateTimeOffset Created = new(2026, 11, 1, 9, 0, 0, TimeSpan.Zero);

    /// <summary>Both task projections: the holder's own row, and the question another person's task asks the reader.</summary>
    [Theory]
    [InlineData("task")]
    [InlineData(WorkItemContract.IntentInquiry)]
    public async Task A_tasks_updatedAt_is_its_creation_until_the_record_is_written_and_then_the_write(string intent)
    {
        await using var harness = await WorkItemReadWorld.StoreAsync();
        var me = Guid.NewGuid();
        await using var services = WorkItemReadWorld.Container(harness, me);
        var asked = intent == WorkItemContract.IntentInquiry;
        var id = Guid.NewGuid();
        await InScope(services, async sp => await sp.GetRequiredService<ITaskItemRepository>().CreateAsync(new TaskItem
        {
            Id = id,
            TenantId = harness.TenantId,
            Title = "Deneme görevi",
            AssignmentTarget = TaskAssignmentTarget.Person,
            OrganizationUnitId = Guid.NewGuid(),
            AssigneeUserId = asked ? Guid.NewGuid() : me,
            Lifecycle = asked ? TaskLifecycle.Waiting : TaskLifecycle.Open,
            WaitingOnUserId = asked ? me : null,
            WaitingReason = asked ? "Deneme sorusu" : null,
            CreatedAt = Created
        }));

        var untouched = await UpdatedAt(services, intent);
        var stamped = await InScope(services, async sp =>
        {
            var tasks = sp.GetRequiredService<ITaskItemRepository>();
            var task = (await tasks.GetByIdAsync(id))!;
            task.Title = "Deneme görevi, değişti";
            Assert.True(await tasks.UpdateAsync(task, task.Version));
            return (await tasks.GetByIdAsync(id))!.UpdatedAt;
        });
        var written = await UpdatedAt(services, intent);

        Assert.Equal(Created, untouched);
        Assert.NotNull(stamped);
        Assert.Equal(stamped, written);
        Assert.True(written > untouched);
    }

    private static Task<DateTimeOffset?> UpdatedAt(ServiceProvider services, string intent)
        => InScope(services, async sp =>
        {
            var board = await sp.GetRequiredService<IMediator>()
                .Send(new GetMyWorkItemsQuery(false, new HashSet<string>(), "corr"));
            Assert.Empty(board.Data!.UnavailableSources);
            var item = Assert.Single(board.Data.Items);
            Assert.Equal(intent, item.WorkIntent);
            return item.UpdatedAt;
        });

    private static async Task<T> InScope<T>(ServiceProvider services, Func<IServiceProvider, Task<T>> work)
    {
        await using var scope = services.CreateAsyncScope();
        return await work(scope.ServiceProvider);
    }
}
