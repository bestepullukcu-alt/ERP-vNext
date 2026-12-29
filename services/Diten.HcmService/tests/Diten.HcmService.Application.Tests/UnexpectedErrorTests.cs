using System.Net;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Diten.HcmService.Application.Tests;

/// <summary>Ek-2 — an unexpected error answers 500 in our own form, and its text is neither in the answer nor in the log.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class UnexpectedErrorTests(HcmReplicaSetFixture mongo)
{
    private const string PersonalText = "Yapay Kişisel Ad";

    [Theory]
    [InlineData("Development")]
    [InlineData("Production")]
    public async Task The_error_text_goes_nowhere(string environment)
    {
        await using var service = new HcmApiFactory(mongo.ConnectionString, "hcm_unexpected") { HostEnvironment = environment }
            .WithServices(services => services.AddScoped<IEmployeeDraftSessionRepository, ThrowingRepository>());
        var caller = service.Caller(Guid.NewGuid(), null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);

        var read = await caller.GetAsync(HcmDrafts.PathOf(Guid.NewGuid()));
        var create = await caller.SendAsync(HttpMethod.Post, HcmDrafts.Path, new { idempotencyKey = "k" });

        foreach (var answer in new[] { read, create })
        {
            Assert.Equal(HttpStatusCode.InternalServerError, answer.Status);
            Assert.Equal("application/json", answer.MediaType);
            Assert.False(answer.Json.GetProperty("isSuccessful").GetBoolean());
            Assert.Equal(500, answer.Json.GetProperty("statusCode").GetInt32());
            Assert.Equal(["HCM_UNEXPECTED"], answer.Errors);
            Assert.DoesNotContain(PersonalText, answer.Body, StringComparison.Ordinal);
            Assert.DoesNotContain(nameof(ThrowingRepository), answer.Body, StringComparison.Ordinal);
        }

        Assert.Contains(service.Logs.Entries, entry =>
            entry.Message.Contains("System.InvalidOperationException", StringComparison.Ordinal)
            && entry.Message.Contains("TraceId=", StringComparison.Ordinal));
        Assert.DoesNotContain(PersonalText, service.Logs.OwnText, StringComparison.Ordinal);
    }

    private sealed class ThrowingRepository : IEmployeeDraftSessionRepository
    {
        public IAsyncEnumerable<EmployeeDraftSession> FindOpenSimilarAsync(Guid tenantId, Guid exceptDraftId, SimilarPersonCriteria criteria, CancellationToken cancellationToken)
            => throw new NotSupportedException();

        public Task<IReadOnlyList<EmployeeDraftSession>> ListByIdsAsync(Guid tenantId, IReadOnlyCollection<Guid> draftSessionIds, CancellationToken cancellationToken)
            => throw new NotSupportedException();

        public Task<IReadOnlyList<EmployeeDraftSession>> ListOpenLinkedAsync(Guid tenantId, Guid exceptDraftId, IReadOnlyCollection<Guid> employeeIds, IReadOnlyCollection<Guid> personIds, CancellationToken cancellationToken)
            => throw new NotSupportedException();

        public Task<EmployeeDraftSession?> GetByIdAsync(Guid tenantId, Guid draftSessionId, CancellationToken cancellationToken)
            => throw new InvalidOperationException(PersonalText);

        public Task<EmployeeDraftSession?> GetByCreateIdempotencyKeyAsync(Guid tenantId, Guid ownerUserId, string idempotencyKeyHash, CancellationToken cancellationToken)
            => throw new InvalidOperationException(PersonalText);

        public Task AddAsync(EmployeeDraftSession draftSession, CancellationToken cancellationToken)
            => throw new InvalidOperationException(PersonalText);

        public Task<bool> ReplaceAsync(EmployeeDraftSession draftSession, int expectedVersion, CancellationToken cancellationToken)
            => throw new InvalidOperationException(PersonalText);
    }
}
