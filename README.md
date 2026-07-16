# Tax990 .NET SDK

Official .NET SDK for the Tax990 Public API. File Form 990-N (e-Postcard) electronically with the IRS.

## Requirements

- .NET 8.0 or later

## Installation

```bash
dotnet add package Tax990.SDK
```

Or add to your `.csproj`:

```xml
<PackageReference Include="Tax990.SDK" Version="0.1.0" />
```

## Quick Start

```csharp
using Tax990.SDK.Clients;
using Tax990.SDK.Configuration;
using Tax990.SDK.Models;
using Tax990.SDK.Requests;

using var client = new Tax990Client(new Tax990Configuration
{
    ClientId = "YOUR_CLIENT_ID",
    ClientSecret = "YOUR_CLIENT_SECRET",
    UserToken = "YOUR_USER_TOKEN",
    Environment = "production"
});

var response = await client.Form990N.CreateAsync(new CreateForm990NRequest
{
    Form990NRecords = new List<Form990NRecord>
    {
        new()
        {
            Business = new Business
            {
                BusinessNm = "Example Nonprofit",
                EIN = "12-3456789",
                IsForeign = false,
                USAddress = new USAddress
                {
                    Address1 = "100 Main St",
                    City = "Austin",
                    State = "TX",
                    ZipCd = "78701"
                }
            },
            Form990N = new Form990NData
            {
                SequenceId = "1",
                TaxYr = "2024",
                TaxPeriodBeginDt = "01/01/2024",
                TaxPeriodEndDt = "12/31/2024",
                IsGrossReceiptsUnder50K = true,
                IsOrganizationTerminated = false,
                PrincipalOfficer = new PrincipalOfficer
                {
                    OfficerNm = "Jane Doe",
                    IsForeign = false,
                    USAddress = new USAddress
                    {
                        Address1 = "100 Main St",
                        City = "Austin",
                        State = "TX",
                        ZipCd = "78701"
                    }
                }
            }
        }
    }
});

Console.WriteLine($"Submission ID: {response.SubmissionId}");
```

## Configuration

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `ClientId` | `string` | required | Client ID issued by Tax990 |
| `ClientSecret` | `string` | required | Client secret issued by Tax990 |
| `UserToken` | `string` | required | User token issued by Tax990 |
| `Environment` | `string` | `"sandbox"` | `"production"` or `"sandbox"` |
| `ApiUrl` | `string?` | `null` | Override API base URL |
| `OAuthUrl` | `string?` | `null` | Override OAuth base URL |
| `TimeoutMs` | `int` | `30000` | HTTP timeout in milliseconds |

## Authentication

The SDK handles authentication automatically:

1. Signs a JWS (JSON Web Signature) locally using your `ClientSecret` with HS256
2. Exchanges the JWS for an access token via the OAuth endpoint
3. Caches the token and auto-refreshes before expiry (30-second buffer)
4. Attaches `Authorization: Bearer <token>` to all API requests

You do not need to manage tokens manually.

## Dependency Injection

```csharp
using Tax990.SDK.Extensions;

services.AddTax990Sdk(options =>
{
    options.ClientId = "YOUR_CLIENT_ID";
    options.ClientSecret = "YOUR_CLIENT_SECRET";
    options.UserToken = "YOUR_USER_TOKEN";
    options.Environment = "production";
});

// Then inject:
public class MyService
{
    private readonly ITax990Client _client;

    public MyService(ITax990Client client)
    {
        _client = client;
    }
}
```

## API Reference

### `client.Form990N`

| Method | Description |
|--------|-------------|
| `CreateAsync(request, idempotencyKey?)` | Create new 990-N returns |
| `UpdateAsync(request)` | Update existing returns |
| `GetAsync(params)` | Get a specific return |
| `ListAsync(params)` | List returns |
| `DeleteAsync(params)` | Delete returns |
| `ValidateAsync(params)` | Validate against IRS rules |
| `TransmitAsync(request)` | Submit to the IRS |
| `GetPDFAsync(params)` | Get PDF download URLs |
| `StatusAsync(params)` | Check IRS filing status |

### `client.Organizations`

| Method | Description |
|--------|-------------|
| `ListAsync(params)` | List organizations |
| `GetAsync(params)` | Get organization details |

### `client.FilingStatus`

| Method | Description |
|--------|-------------|
| `GetAsync(params)` | Check filing status |

All methods accept `CancellationToken cancellationToken = default` as the last parameter.

## Error Handling

The SDK throws typed exceptions for different error scenarios:

```csharp
try
{
    var response = await client.Form990N.CreateAsync(request);
}
catch (ValidationException ex)
{
    // 400 - Validation errors
    foreach (var error in ex.Errors)
    {
        Console.WriteLine($"[{error.Code}] {error.Field}: {error.Message}");
    }
}
catch (AuthenticationException ex)
{
    // 401 - Authentication failed
}
catch (ApiNotFoundException ex)
{
    // 404 - Resource not found
}
catch (RateLimitException ex)
{
    // 429 - Rate limit exceeded
}
catch (ServerException ex)
{
    // 5xx - Server error
}
catch (Tax990Exception ex)
{
    // Base class for all SDK exceptions
    Console.WriteLine($"Code: {ex.Code}, HTTP: {ex.HttpStatusCode}, Correlation: {ex.CorrelationId}");
}
```

## Exception Hierarchy

```
Tax990Exception
  AuthenticationException     (401)
  ValidationException         (400, includes structured errors)
  RateLimitException          (429)
  ApiNotFoundException        (404)
  ServerException             (5xx)
```

## Utilities

### EIN Validation

```csharp
using Tax990.SDK.Helpers;

bool isValid = EinValidator.Validate("12-3456789");    // true
string formatted = EinValidator.Format("123456789");   // "12-3456789"
```

### Webhook Signature Verification

```csharp
using Tax990.SDK.Helpers;

bool isValid = WebhookVerifier.Verify(
    secret: "your-webhook-secret",
    payload: rawRequestBody,
    signature: signatureFromHeader);
```

## Best Practices

- **Use dependency injection** in ASP.NET Core applications for proper `HttpClient` lifetime management
- **Always use `CancellationToken`** for timeout and cancellation support
- **Dispose the client** when using the constructor directly (use `using` statement)
- **Use idempotency keys** for create operations to prevent duplicate submissions
- **Handle specific exceptions** rather than catching the base `Tax990Exception`
- **Store credentials securely** using user secrets, Azure Key Vault, or similar services

## Running Tests

```bash
cd dotnet
dotnet test
```

## Samples

- **BasicSample**: Direct client usage with create, error handling
- **AdvancedSample**: Dependency injection, cancellation tokens, utility methods

```bash
cd dotnet/samples/BasicSample
dotnet run
```
