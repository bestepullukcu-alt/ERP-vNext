using Xunit;

namespace Diten.HcmService.Application.Tests.TestInfrastructure;

/// <summary>
/// Every test that starts the real service. The collection never runs beside another test: the service reads its environment
/// name (and, in Production, its secrets) from process environment variables, which are shared by the whole test process.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class HcmHostCollection : ICollectionFixture<HcmReplicaSetFixture>
{
    public const string Name = "HcmHost";
}
