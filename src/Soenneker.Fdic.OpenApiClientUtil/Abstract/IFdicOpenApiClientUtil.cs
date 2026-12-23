using Soenneker.Fdic.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Fdic.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface IFdicOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Returns the typed client.</summary>
    ValueTask<FdicOpenApiClient> Get(CancellationToken cancellationToken = default);
}

