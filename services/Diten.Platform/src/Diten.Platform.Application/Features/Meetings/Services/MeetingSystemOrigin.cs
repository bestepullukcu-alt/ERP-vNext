namespace Diten.Platform.Application.Features.Meetings.Services;

/// <summary>
/// MOD-0357 S28-4 — the explicit marker a background job (the series sweep) passes on its in-process commands,
/// because there is no signed-in user. It names the acting identity the visibility rule is applied with. It is a
/// command parameter only: never on an HTTP request model, never inferred from an empty user id. A class, not a
/// record, so no <c>with</c> expression can make a marker in a file the S28-4 scan does not read.
/// </summary>
public sealed class MeetingSystemOrigin
{
    public MeetingSystemOrigin(Guid actingUserId)
    {
        ActingUserId = actingUserId;
    }

    public Guid ActingUserId { get; }
}
