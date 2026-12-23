using Soenneker.Tests.HostedUnit;

namespace Soenneker.Massive.Runners.OpenApiClient.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class MassiveOpenApiClientRunnerTests : HostedUnitTest
{
    public MassiveOpenApiClientRunnerTests(Host host) : base(host)
    {
    }

    [Test]
    public void Default()
    {

    }
}
