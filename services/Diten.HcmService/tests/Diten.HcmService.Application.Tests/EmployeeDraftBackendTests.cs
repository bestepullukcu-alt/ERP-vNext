using Diten.HcmService.Application.Common.Models;
using System.Text.Json;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Common.Serialization;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Commands;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Handlers.CommandHandlers;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Handlers.QueryHandlers;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Validators;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using Xunit;

namespace Diten.HcmService.Application.Tests;

public sealed class EmployeeDraftBackendTests
{
    private readonly TenantContext _tenantContext = new();
    private readonly FixedUserContext _userContext = new(Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"));
    private readonly InMemoryEmployeeDraftSessionRepository _repository = new();
    private readonly PassThroughUnitOfWork _unitOfWork = new();
    private readonly InMemoryChangeHistoryRepository _history = new();
    private readonly IEmployeeFieldProtector _protector = HcmTestKeys.Protector();

    public EmployeeDraftBackendTests()
    {
        _tenantContext.SetTenant(Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"));
    }

    [Fact]
    public async Task CreateDraft_ReplaysSameIdempotencyKey_WithoutDuplicateDraft()
    {
        var handler = new CreateEmployeeDraftHandler(_tenantContext, _userContext, _unitOfWork, _repository, _history, _protector);
        var request = new CreateEmployeeDraftCommand(new EmployeeDraftCreateRequest("wizard", "client-1", "create-key"));

        var first = await handler.Handle(request, CancellationToken.None);
        var second = await handler.Handle(request, CancellationToken.None);

        Assert.True(first.IsSuccessful);
        Assert.True(second.IsSuccessful);
        Assert.Equal(first.Data!.DraftSessionId, second.Data!.DraftSessionId);
        Assert.Equal(1, _repository.Count);
    }

    [Fact]
    public async Task PatchDraft_WithStaleETag_ReturnsConflict()
    {
        var draftSession = await CreateDraftAsync();
        var handler = new PatchEmployeeDraftHandler(_tenantContext, _userContext, _unitOfWork, _repository, _history, _protector, new DraftResponseReader(null!));

        var response = await handler.Handle(
            new PatchEmployeeDraftCommand(
                draftSession.Id,
                "\"stale\"",
                new EmployeeDraftPatchRequest("patch-key", LegalFirstName: PatchField<string>.Of("Yapay"))),
            CancellationToken.None);

        Assert.False(response.IsSuccessful);
        Assert.Equal(409, response.StatusCode);
    }

    /// <summary>
    /// The request is typed: what it does not know (a government identifier, a field only the server sets) has nowhere to go.
    /// </summary>
    [Fact]
    public async Task PatchDraft_DropsUnknownFields_NeitherStoredNorReturned()
    {
        var draftSession = await CreateDraftAsync();
        var handler = new PatchEmployeeDraftHandler(_tenantContext, _userContext, _unitOfWork, _repository, _history, _protector, new DraftResponseReader(null!));
        var request = JsonSerializer.Deserialize<EmployeeDraftPatchRequest>(
            """{"idempotencyKey":"patch-key","legalFirstName":"Yapay","national_id":"123456789","requestStatus":"Approved"}""",
            new JsonSerializerOptions(JsonSerializerDefaults.Web))!;

        var response = await handler.Handle(
            new PatchEmployeeDraftCommand(draftSession.Id, draftSession.ETag, request),
            CancellationToken.None);

        Assert.True(response.IsSuccessful);
        Assert.Equal("Yapay", response.Data!.LegalFirstName);
        Assert.Equal("Draft", response.Data.RequestStatus);
        Assert.DoesNotContain("123456789", JsonSerializer.Serialize(response.Data), StringComparison.Ordinal);
        var stored = await _repository.GetByIdAsync(_tenantContext.TenantId!.Value, draftSession.Id, CancellationToken.None);
        Assert.DoesNotContain("123456789", JsonSerializer.Serialize(stored), StringComparison.Ordinal);
    }

    [Fact]
    public async Task SubmitDraft_IsBlockedByCurrentP2Scope_WithoutStartingWorkflow()
    {
        var draftSession = await CreateDraftAsync();
        await SaveCompleteDraftPayloadAsync(draftSession);
        var saved = await _repository.GetByIdAsync(_tenantContext.TenantId!.Value, draftSession.Id, CancellationToken.None);
        var versionBefore = saved!.Version;
        var etagBefore = saved.ETag;
        var submitHandler = new SubmitEmployeeDraftHandler(_tenantContext, _userContext);

        var submit = await submitHandler.Handle(
            new SubmitEmployeeDraftCommand(
                draftSession.Id,
                etagBefore,
                new DraftSubmitRequest("submit-key", etagBefore)),
            CancellationToken.None);

        Assert.False(submit.IsSuccessful);
        Assert.Equal(409, submit.StatusCode);
        Assert.Contains(HcmResponseCodes.SubmitNotEnabled, submit.Errors!);
        Assert.Null(submit.Data);

        var changed = await _repository.GetByIdAsync(_tenantContext.TenantId!.Value, draftSession.Id, CancellationToken.None);
        Assert.Equal(versionBefore, changed!.Version);
        Assert.Equal(etagBefore, changed.ETag);
    }

    [Fact]
    public void SubmitDraftValidator_RequiresIfMatchAndIdempotencyKey()
    {
        var validator = new SubmitEmployeeDraftValidator();
        var result = validator.Validate(new SubmitEmployeeDraftCommand(Guid.Empty, null, new DraftSubmitRequest(string.Empty, null)));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == "DraftSessionId");
        Assert.Contains(result.Errors, error => error.PropertyName == "IfMatch");
        Assert.Contains(result.Errors, error => error.PropertyName == "Request.IdempotencyKey");
    }

    [Fact]
    public async Task GetDraft_IsTenantScoped()
    {
        var draftSession = await CreateDraftAsync();
        _tenantContext.SetTenant(Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"));
        var handler = new GetEmployeeDraftHandler(_tenantContext, _userContext, _repository, _protector, new DraftResponseReader(null!));

        var response = await handler.Handle(new Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries.GetEmployeeDraftQuery(draftSession.Id), CancellationToken.None);

        Assert.False(response.IsSuccessful);
        Assert.Equal(404, response.StatusCode);
    }

    private async Task<EmployeeDraftSession> CreateDraftAsync()
    {
        var handler = new CreateEmployeeDraftHandler(_tenantContext, _userContext, _unitOfWork, _repository, _history, _protector);
        var response = await handler.Handle(
            new CreateEmployeeDraftCommand(new EmployeeDraftCreateRequest("wizard", "client", Guid.NewGuid().ToString())),
            CancellationToken.None);

        return (await _repository.GetByIdAsync(_tenantContext.TenantId!.Value, response.Data!.DraftSessionId, CancellationToken.None))!;
    }

    private async Task SaveCompleteDraftPayloadAsync(EmployeeDraftSession draftSession)
    {
        var handler = new PatchEmployeeDraftHandler(_tenantContext, _userContext, _unitOfWork, _repository, _history, _protector, new DraftResponseReader(null!));
        var response = await handler.Handle(
            new PatchEmployeeDraftCommand(
                draftSession.Id,
                draftSession.ETag,
                new EmployeeDraftPatchRequest(
                    "patch-complete-key",
                    LegalEntityId: PatchField<Guid?>.Of(Guid.Parse("02510000-0000-0000-0000-000000000004")),
                    PlannedStartDate: PatchField<DateOnly?>.Of(new DateOnly(2026, 6, 18)),
                    WorkerType: PatchField<string>.Of("permanent"),
                    LegalFirstName: PatchField<string>.Of("Yapay"),
                    LegalLastName: PatchField<string>.Of("Kişi"),
                    OrganizationUnitId: PatchField<Guid?>.Of(Guid.Parse("02510000-0000-0000-0000-000000000002")),
                    PositionId: PatchField<Guid?>.Of(Guid.Parse("02510000-0000-0000-0000-000000000003")))),
            CancellationToken.None);

        Assert.True(response.IsSuccessful);
    }

    private sealed class InMemoryEmployeeDraftSessionRepository : IEmployeeDraftSessionRepository
    {
        public IAsyncEnumerable<EmployeeDraftSession> FindOpenSimilarAsync(Guid tenantId, Guid exceptDraftId, SimilarPersonCriteria criteria, CancellationToken cancellationToken)
            => throw new NotSupportedException();

        public Task<IReadOnlyList<EmployeeDraftSession>> ListByIdsAsync(Guid tenantId, IReadOnlyCollection<Guid> draftSessionIds, CancellationToken cancellationToken)
            => throw new NotSupportedException();

        public Task<IReadOnlyList<EmployeeDraftSession>> ListOpenLinkedAsync(Guid tenantId, Guid exceptDraftId, IReadOnlyCollection<Guid> employeeIds, IReadOnlyCollection<Guid> personIds, CancellationToken cancellationToken)
            => throw new NotSupportedException();

        private readonly Dictionary<Guid, EmployeeDraftSession> _sessions = new();

        public int Count => _sessions.Count;

        public Task<EmployeeDraftSession?> GetByIdAsync(Guid tenantId, Guid draftSessionId, CancellationToken cancellationToken)
        {
            _sessions.TryGetValue(draftSessionId, out var session);
            return Task.FromResult(session is not null && session.TenantId == tenantId && !session.IsDeleted ? session : null);
        }

        public Task<EmployeeDraftSession?> GetByCreateIdempotencyKeyAsync(Guid tenantId, Guid ownerUserId, string idempotencyKeyHash, CancellationToken cancellationToken)
        {
            return Task.FromResult(_sessions.Values.FirstOrDefault(session =>
                session.TenantId == tenantId
                && session.OwnerUserId == ownerUserId
                && session.CreateIdempotencyKeyHash == idempotencyKeyHash
                && !session.IsDeleted));
        }

        public Task AddAsync(EmployeeDraftSession draftSession, CancellationToken cancellationToken)
        {
            _sessions[draftSession.Id] = draftSession;
            return Task.CompletedTask;
        }

        public Task<bool> ReplaceAsync(EmployeeDraftSession draftSession, int expectedVersion, CancellationToken cancellationToken)
        {
            if (!_sessions.TryGetValue(draftSession.Id, out var existing) || existing.Version != draftSession.Version)
            {
                _sessions[draftSession.Id] = draftSession;
                return Task.FromResult(true);
            }

            return expectedVersion == draftSession.Version - 1
                ? Task.FromResult(true)
                : Task.FromResult(false);
        }
    }

    private sealed class PassThroughUnitOfWork : IHcmUnitOfWork
    {
        public Task<T> ExecuteAsync<T>(Func<IHcmTransaction, CancellationToken, Task<T>> work, CancellationToken cancellationToken)
            => work(new UnrecordedTransaction(), cancellationToken);
    }

    private sealed class InMemoryChangeHistoryRepository : IEmployeeChangeHistoryRepository
    {
        public Task<EmployeeHistoryPage> ListPageAsync(
            Guid tenantId,
            Guid? employeeId,
            IReadOnlyCollection<Guid> draftSessionIds,
            int start,
            int length,
            CancellationToken cancellationToken)
            => throw new NotSupportedException();

        private readonly List<EmployeeChangeHistory> _rows = [];

        public Task AppendAsync(EmployeeChangeHistory history, CancellationToken cancellationToken)
        {
            _rows.Add(history);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<EmployeeChangeHistory>> ListByDraftSessionAsync(Guid tenantId, Guid draftSessionId, CancellationToken cancellationToken)
            => Task.FromResult<IReadOnlyList<EmployeeChangeHistory>>(
                _rows.Where(row => row.TenantId == tenantId && row.DraftSessionId == draftSessionId).ToArray());
    }

    private sealed class UnrecordedTransaction : IHcmTransaction
    {
        public Task RecordAuditAsync(Guid entityId, CancellationToken cancellationToken) => Task.CompletedTask;

        public void DeclareNoChange()
        {
        }
    }
}
