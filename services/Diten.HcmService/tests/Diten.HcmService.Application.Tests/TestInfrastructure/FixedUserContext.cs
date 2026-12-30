using Diten.HcmService.Application.Common;

namespace Diten.HcmService.Application.Tests.TestInfrastructure;

internal sealed class FixedUserContext(Guid? userId) : IUserContext
{
    public Guid? UserId { get; } = userId;

    public string? Email { get; }
}
