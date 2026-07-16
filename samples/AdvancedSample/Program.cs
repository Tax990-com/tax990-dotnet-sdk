using Microsoft.Extensions.DependencyInjection;
using Tax990.SDK.Constants;
using Tax990.SDK.Exceptions;
using Tax990.SDK.Extensions;
using Tax990.SDK.Helpers;
using Tax990.SDK.Interfaces;
using Tax990.SDK.Requests;

// --- Dependency Injection Setup ---

var services = new ServiceCollection();

services.AddTax990Sdk(options =>
{
    options.ClientId = "YOUR_CLIENT_ID";
    options.ClientSecret = "YOUR_CLIENT_SECRET";
    options.UserToken = "YOUR_USER_TOKEN";
    options.Environment = Environments.Sandbox;
    options.TimeoutMs = 60000;
});

var provider = services.BuildServiceProvider();

// --- Resolve and use the client ---

var client = provider.GetRequiredService<ITax990Client>();

// Example 1: List returns and check filing status
try
{
    Console.WriteLine("=== Listing returns ===");
    var listResponse = await client.Form990N.ListAsync(
        new ListForm990NParams { SubmissionId = "YOUR_SUBMISSION_ID" });

    if (listResponse.Form990NRecords?.SuccessRecords != null)
    {
        foreach (var record in listResponse.Form990NRecords.SuccessRecords)
        {
            Console.WriteLine($"Record {record.RecordId}:");
            Console.WriteLine($"  Business: {record.Business?.BusinessNm}");
            Console.WriteLine($"  EIN: {record.Business?.EIN}");
            Console.WriteLine($"  Status: {record.RecordStatus}");
            Console.WriteLine($"  Tax Year: {record.Form990N?.TaxYear}");
        }
    }
}
catch (Tax990Exception ex)
{
    Console.WriteLine($"Error: [{ex.Code}] {ex.Message} (Correlation: {ex.CorrelationId})");
}

// Example 2: Check filing status
try
{
    Console.WriteLine("\n=== Checking Filing Status ===");
    var statusResponse = await client.FilingStatus.GetAsync(
        new StatusParams { SubmissionId = "YOUR_SUBMISSION_ID" });

    if (statusResponse.Form990NRecords?.SuccessRecords != null)
    {
        foreach (var record in statusResponse.Form990NRecords.SuccessRecords)
        {
            Console.WriteLine($"Record {record.RecordId}: {record.RecordStatus} (Updated: {record.UpdatedTs})");
        }
    }
}
catch (Tax990Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

// Example 3: Use cancellation tokens
try
{
    Console.WriteLine("\n=== Request with cancellation ===");
    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
    var orgsResponse = await client.Organizations.ListAsync(
        new ListForm990NParams { SubmissionId = "YOUR_SUBMISSION_ID" },
        cts.Token);

    Console.WriteLine($"Found {orgsResponse.Form990NRecords?.SuccessRecords?.Count ?? 0} organizations.");
}
catch (OperationCanceledException)
{
    Console.WriteLine("Request was cancelled.");
}
catch (Tax990Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

// Example 4: EIN validation utility
Console.WriteLine("\n=== EIN Validation ===");
Console.WriteLine($"'12-3456789' is valid: {EinValidator.Validate("12-3456789")}");
Console.WriteLine($"'123456789' formatted: {EinValidator.Format("123456789")}");

// Example 5: Webhook verification
Console.WriteLine("\n=== Webhook Verification ===");
var isValid = WebhookVerifier.Verify(
    secret: "your-webhook-secret",
    payload: "{\"event\":\"filing.accepted\",\"recordId\":\"rec-001\"}",
    signature: "computed-hex-signature-here");
Console.WriteLine($"Webhook signature valid: {isValid}");

Console.WriteLine("\nDone.");
