using Xunit;
using Xunit.Abstractions;
using Xunit.Sdk;

namespace Diten.HcmService.Application.Tests.TestInfrastructure;

/// <summary>
/// A measurement that needs the machine for itself. It is a test only when <see cref="EnvironmentVariable"/> is 1; otherwise it
/// is not found at all, so an ordinary run neither runs nor skips it.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
[XunitTestCaseDiscoverer("Diten.HcmService.Application.Tests.TestInfrastructure." + nameof(ManualFactDiscoverer), "Diten.HcmService.Application.Tests")]
public sealed class ManualFactAttribute : FactAttribute
{
    public const string EnvironmentVariable = "HCM_LIST_TIMING";
}

public sealed class ManualFactDiscoverer(IMessageSink messages) : IXunitTestCaseDiscoverer
{
    public IEnumerable<IXunitTestCase> Discover(ITestFrameworkDiscoveryOptions options, ITestMethod method, IAttributeInfo fact)
        => Environment.GetEnvironmentVariable(ManualFactAttribute.EnvironmentVariable) == "1"
            ? new FactDiscoverer(messages).Discover(options, method, fact)
            : [];
}
