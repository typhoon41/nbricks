using System.Net.Http.Json;
using System.Text.Json;

namespace GMForce.Bricks.Initialization.Http;

public static class ClientExtensions
{
    extension(HttpClient httpClient)
    {
        public async Task<TOutput> PostBodylessResponse<TOutput>(string action, CancellationToken cancellationToken = default)
        {
            using var result = await httpClient.PostAsync(new Uri(action), null, cancellationToken);
            return await Response<TOutput>(result, cancellationToken);
        }

        /// <summary>The referrer travels on this request only, never on the client's default headers.</summary>
        public async Task<TOutput> PostWithResponse<TInput, TOutput>(string action, TInput data, Uri? referrer = null,
            CancellationToken cancellationToken = default)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(action))
            {
                Content = JsonContent.Create(data, options: JsonSerializerOptions.Web)
            };
            request.Headers.Referrer = referrer;
            using var result = await httpClient.SendAsync(request, cancellationToken);
            return await Response<TOutput>(result, cancellationToken);
        }
    }

    private static async Task<T> Response<T>(HttpResponseMessage result, CancellationToken cancellationToken)
    {
        _ = result.EnsureSuccessStatusCode();
        return await result.Content.ReadFromJsonAsync<T>(JsonSerializerOptions.Web, cancellationToken) ??
            throw new InvalidOperationException("Unexpected parsing result!");
    }
}
