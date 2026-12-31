namespace Diten.HcmService.Application.Common;

/// <summary>Knows the errors of the database; the application itself does not reference its driver.</summary>
public interface IHcmStoreErrors
{
    /// <summary>The database could not be reached or was busy, so the same work can succeed later.</summary>
    bool IsTransient(Exception exception);
}
