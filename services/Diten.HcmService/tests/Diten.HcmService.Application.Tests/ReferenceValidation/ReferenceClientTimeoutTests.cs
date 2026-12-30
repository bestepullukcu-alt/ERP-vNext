using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Diten.HcmService.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Diten.HcmService.Application.Tests.ReferenceValidation;

public sealed class ReferenceClientTimeoutTests
{
    [Fact]
    public void A_reference_check_waits_ten_seconds_like_the_other_reads()
    {
        using var services = new ServiceCollection().AddInfrastructure().BuildServiceProvider();

        var client = services.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(IReferenceValidationClient));

        Assert.Equal(TimeSpan.FromSeconds(10), client.Timeout);
    }
}
