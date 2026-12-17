using System.Net.Http.Json;
using System.Text.Json;

namespace GMForce.Bricks.Initialization.Http;
public static class ClientExtensions
{
    private static JsonSerializerOptions JsonSettings => new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public static async Task<TOutput> PostBodylessResponse<TOutput>(this HttpClient httpClient, string action)
    {
        var result = await httpClient.PostAsync(new Uri(action), null);
        _ = result.EnsureSuccessStatusCode();
        return await Response<TOutput>(result);
    }

    public static async Task<TOutput> PostWithResponse<TInput, TOutput>(this HttpClient httpClient, string action, TInput data, Uri? referrer = null)
    {
        if (referrer is not null)
        {
            httpClient.DefaultRequestHeaders.Referrer = referrer;
        }

        var result = await httpClient.PostAsJsonAsync(new Uri(action), data);
        _ = result.EnsureSuccessStatusCode();
        return await Response<TOutput>(result);
    }

    private static async Task<T> Response<T>(HttpResponseMessage result)
    {
        var content = await result.Content.ReadAsStringAsync();
        var rawResult = JsonSerializer.Deserialize<T>(content, JsonSettings);

        return rawResult ?? throw new InvalidOperationException("Unexpected parsing result!");
    }
}
