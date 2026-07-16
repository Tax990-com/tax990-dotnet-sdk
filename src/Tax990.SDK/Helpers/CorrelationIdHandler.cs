namespace Tax990.SDK.Helpers;

/// <summary>
/// Delegating handler that attaches a correlation ID to every outgoing request.
/// </summary>
internal class CorrelationIdHandler : DelegatingHandler
{
    private const string HeaderName = "x-correlation-id";

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (!request.Headers.Contains(HeaderName))
        {
            request.Headers.TryAddWithoutValidation(HeaderName, Guid.NewGuid().ToString());
        }

        return base.SendAsync(request, cancellationToken);
    }
}
