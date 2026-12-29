using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.RaspberryTrades.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for RaspberryTrades.
/// </summary>
public interface IRaspberryTradesOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached RaspberryTrades client.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}
