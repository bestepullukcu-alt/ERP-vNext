namespace Diten.HcmService.Application.Tests.TestInfrastructure;

/// <summary>A clock that stands still at one instant.</summary>
internal sealed class FixedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}
