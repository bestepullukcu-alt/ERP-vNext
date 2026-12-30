namespace Diten.HcmService.Application.Common.Protection;

/// <summary>Where the keys of the field protection come from. Loaded once, while the service starts.</summary>
public interface IEmployeeProtectionKeyRing
{
    /// <summary>The loaded keys.</summary>
    /// <exception cref="InvalidOperationException">The keys were not loaded yet.</exception>
    EmployeeProtectionKeys Keys { get; }

    /// <summary>Reads and checks the settings.</summary>
    /// <exception cref="HcmStartupException">A key or a current version is missing or not usable.</exception>
    Task<EmployeeProtectionKeys> LoadAsync(CancellationToken cancellationToken);
}
