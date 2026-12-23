using Soenneker.Fdic.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Fdic.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class FdicOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IFdicOpenApiClientUtil _openapiclientutil;

    public FdicOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IFdicOpenApiClientUtil>(true);
    }

    [Test]
    public async System.Threading.Tasks.Task ReusesConfiguredClient()
    {
        var client = await _openapiclientutil.Get();
        await Assert.That(ReferenceEquals(client, await _openapiclientutil.Get())).IsTrue();
    }
}


