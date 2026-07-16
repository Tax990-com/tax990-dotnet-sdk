using System.Text.Json;
using Tax990.SDK.Exceptions;
using Tax990.SDK.Responses;
using Tax990.SDK.Serialization;

namespace Tax990.SDK.Helpers;

internal static class ErrorMapper
{
    internal static async Task<Tax990Exception> MapAsync(HttpResponseMessage response, CancellationToken cancellationToken = default)
    {
        var statusCode = (int)response.StatusCode;
        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        string? correlationId = null;
        string message = $"API request failed with status {statusCode}.";

        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            if (root.TryGetProperty("CorrelationId", out var cid))
                correlationId = cid.GetString();

            if (root.TryGetProperty("StatusMessage", out var sm))
                message = sm.GetString() ?? message;

            if (statusCode == 400 && root.TryGetProperty("Errors", out var errorsEl) && errorsEl.ValueKind == JsonValueKind.Array)
            {
                var errors = JsonSerializer.Deserialize<List<StructuredError>>(errorsEl.GetRawText(), JsonOptions.Default) ?? new();
                return new ValidationException(message, errors, correlationId);
            }
        }
        catch (JsonException)
        {
            // Body is not JSON — use defaults
        }

        return statusCode switch
        {
            401 => new AuthenticationException(message, correlationId),
            404 => new ApiNotFoundException(message, correlationId),
            429 => new RateLimitException(message, correlationId),
            >= 500 => new ServerException(message, statusCode, correlationId),
            _ => new Tax990Exception(message, statusCode.ToString(), statusCode, correlationId)
        };
    }
}
