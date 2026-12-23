using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Fdic.HttpClients.Abstract;
using Soenneker.Fdic.OpenApiClientUtil.Abstract;
using Soenneker.Fdic.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Fdic.OpenApiClientUtil;

public sealed class FdicOpenApiClientUtil : IFdicOpenApiClientUtil
{
    private readonly AsyncSingleton<FdicOpenApiClient> _client;

    public FdicOpenApiClientUtil(IFdicOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<FdicOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new FdicOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<FdicOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}

