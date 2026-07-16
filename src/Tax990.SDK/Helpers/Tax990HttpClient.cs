using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Tax990.SDK.Serialization;

namespace Tax990.SDK.Helpers;

/// <summary>
/// Internal typed HTTP client that wraps HttpClient with serialization and error mapping.
/// </summary>
internal class Tax990HttpClient
{
    private readonly HttpClient _httpClient;

    internal Tax990HttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    internal async Task<T> GetAsync<T>(string path, Dictionary<string, string?>? queryParams = null, Dictionary<string, string>? extraHeaders = null, CancellationToken cancellationToken = default)
    {
        var url = BuildUrl(path, queryParams);
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        AddHeaders(request, extraHeaders);
        return await SendAsync<T>(request, cancellationToken).ConfigureAwait(false);
    }

    internal async Task<T> PostAsync<T>(string path, object? body = null, Dictionary<string, string>? extraHeaders = null, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, path);
        if (body != null)
        {
            var json = JsonSerializer.Serialize(body, JsonOptions.Default);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }
        AddHeaders(request, extraHeaders);
        return await SendAsync<T>(request, cancellationToken).ConfigureAwait(false);
    }

    internal async Task<T> DeleteAsync<T>(string path, Dictionary<string, string?>? queryParams = null, Dictionary<string, string>? extraHeaders = null, CancellationToken cancellationToken = default)
    {
        var url = BuildUrl(path, queryParams);
        using var request = new HttpRequestMessage(HttpMethod.Delete, url);
        AddHeaders(request, extraHeaders);
        return await SendAsync<T>(request, cancellationToken).ConfigureAwait(false);
    }

    private async Task<T> SendAsync<T>(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            throw await ErrorMapper.MapAsync(response, cancellationToken).ConfigureAwait(false);
        }

        var content = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        return JsonSerializer.Deserialize<T>(content, JsonOptions.Default)
               ?? throw new InvalidOperationException("Failed to deserialize API response.");
    }

    private static string BuildUrl(string path, Dictionary<string, string?>? queryParams)
    {
        if (queryParams == null || queryParams.Count == 0)
            return path;

        var filtered = queryParams
            .Where(kv => !string.IsNullOrEmpty(kv.Value))
            .Select(kv => $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value!)}");

        var query = string.Join("&", filtered);
        return string.IsNullOrEmpty(query) ? path : $"{path}?{query}";
    }

    private static void AddHeaders(HttpRequestMessage request, Dictionary<string, string>? headers)
    {
        if (headers == null) return;
        foreach (var (key, value) in headers)
        {
            request.Headers.TryAddWithoutValidation(key, value);
        }
    }
}
