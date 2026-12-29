using System.Linq;
using System.Threading.Tasks;
using Soenneker.RaspberryTrades.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.RaspberryTrades.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class RaspberryTradesOpenApiHttpClientTests : HostedUnitTest
{
    private readonly IRaspberryTradesOpenApiHttpClient _httpclient;

    public RaspberryTradesOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<IRaspberryTradesOpenApiHttpClient>(true);
    }

    [Test]
    public async Task ConfiguresAndCachesClient()
    {
        var client = await _httpclient.Get();
        await Assert.That(client.BaseAddress?.AbsoluteUri).IsEqualTo("https://raspberrytrades.com/");
        await Assert.That(client.DefaultRequestHeaders.GetValues("X-API-Key").Single()).IsEqualTo("unit-test-key");
        await Assert.That(ReferenceEquals(client, await _httpclient.Get())).IsTrue();
    }
}
