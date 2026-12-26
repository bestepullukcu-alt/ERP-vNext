namespace Diten.HcmService.Application.Common;

/// <summary>Who is calling. Nothing when the verified token names no user, or names one that is not a GUID.</summary>
public interface IUserContext
{
    Guid? UserId { get; }

    /// <summary>The e-mail the token carries, if it carries one.</summary>
    string? Email { get; }
}
