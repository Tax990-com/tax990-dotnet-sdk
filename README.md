# Tax990 .NET SDK 2.0

## Overview

The Tax990 .NET SDK 2.0.x is a .NET 8 integration package for the Tax990 Public API. It enables
businesses and software providers to integrate IRS Form 990-N e-filing directly into their
applications, without hand-rolling OAuth, request signing, or response parsing.

This SDK provides:

- **`Tax990Client`** — a single entry point exposing typed clients for Form 990-N filing, utility
  ID lookups, and nonprofit organization lookups
- **Automatic OAuth 2.0 token management** — signs and refreshes access tokens transparently
  between calls
- **Dependency Injection support** — a ready-made `IServiceCollection` extension for ASP.NET Core
  apps
- **Strongly-typed requests and responses** — no raw JSON handling required

A separate React UI ([`../frontend`](../frontend)) is included in this repository as a shared
playground for exercising any of the four language SDKs side by side. See
[`../UI_INTEGRATION.md`](../UI_INTEGRATION.md) for how to wire this SDK up to it, and
[`../TESTING.md`](../TESTING.md) for the full test walkthrough.

🔗 Full API Reference: [developer.tax990.com](https://developer.tax990.com)

## Project Structure

```
dotnet/
├── src/
│   └── Tax990.SDK/
│       ├── Authentication/        # OAuthClient, TokenManager
│       ├── Clients/                # Tax990Client, Form990NClient, UtilityClient, NonprofitsClient, ...
│       ├── Configuration/          # Tax990Configuration
│       ├── Constants/              # Environments, Enums
│       ├── Exceptions/             # Tax990Exception
│       ├── Extensions/             # ServiceCollectionExtensions (DI)
│       ├── Helpers/                # AuthorizationHandler, CorrelationIdHandler, EinValidator, WebhookVerifier
│       ├── Interfaces/             # ITax990Client, IForm990NClient, IUtilityClient, INonprofitsClient, ...
│       ├── Models/                 # Address, Business, Form990NData, ...
│       ├── Requests/                # CreateForm990NRequest, UpdateForm990NRequest, ...
│       ├── Responses/               # ApiResponse<T,E>, Records
│       └── Serialization/          # JsonOptions
├── samples/
│   ├── BasicSample/                # Minimal console app using Tax990Client directly
│   └── AdvancedSample/             # Larger walkthrough
├── tests/
│   └── Tax990.SDK.Tests/           # xUnit test suite
└── Tax990.SDK.sln
```

## Installation

```bash
dotnet add package Tax990.SDK
```

Or, to build from source inside this repository:

```bash
cd dotnet
dotnet build Tax990.SDK.sln
```

## Quick Start

```csharp
using Tax990.SDK.Clients;
using Tax990.SDK.Configuration;

var client = new Tax990Client(new Tax990Configuration
{
    ClientId = Environment.GetEnvironmentVariable("TAX990_CLIENT_ID")!,
    ClientSecret = Environment.GetEnvironmentVariable("TAX990_CLIENT_SECRET")!,
    UserToken = Environment.GetEnvironmentVariable("TAX990_USER_TOKEN")!,
    // API and OAuth URLs are read from TAX990_API_URL / TAX990_OAUTH_URL env vars
});

var ping = await client.Utility.PingAsync();
Console.WriteLine(ping);
```

### Using with ASP.NET Core (Dependency Injection)

```csharp
builder.Services.AddTax990Sdk(config =>
{
    config.ClientId = builder.Configuration["Tax990:ClientId"]!;
    config.ClientSecret = builder.Configuration["Tax990:ClientSecret"]!;
    config.UserToken = builder.Configuration["Tax990:UserToken"]!;
    config.Environment = "sandbox";
});

// Anywhere in your app:
public class FilingService(IForm990NClient form990n)
{
    public Task<ApiResponse<SuccessRecord, ErrorRecord>> CreateAsync(CreateForm990NRequest request)
        => form990n.CreateAsync(request);
}
```

## Available API Modules

### Authentication

Handled automatically. `Tax990Client` signs a JWS locally with `ClientSecret`, exchanges it for an
access token against the OAuth endpoint, and caches/refreshes it before expiry — no manual token
handling required.

### Form 990-N (`client.Form990N`)

Create, validate, and transmit IRS Form 990-N e-Postcard filings.

| Method | Endpoint | Description |
|---|---|---|
| `CreateAsync(CreateForm990NRequest, idempotencyKey?)` | `POST /v1/form990n/create` | Create and save a new Form 990-N filing |
| `UpdateAsync(UpdateForm990NRequest)` | `POST /v1/form990n/update` | Update an existing filing |
| `GetAsync(GetForm990NParams)` | `GET /v1/form990n/get` | Retrieve a saved filing by SubmissionId |
| `ListAsync(ListForm990NParams)` | `GET /v1/form990n/list` | Paginated list of filings |
| `DeleteAsync(DeleteForm990NParams)` | `DELETE /v1/form990n/delete` | Delete an untransmitted filing |
| `ValidateAsync(ValidateForm990NParams)` | `GET /v1/form990n/validate` | Validate records before transmit |
| `TransmitAsync(TransmitForm990NRequest)` | `POST /v1/form990n/transmit` | E-file to the IRS |
| `GetPDFAsync(GetPDFParams)` | `GET /v1/form990n/getPDF` | Download filing PDF copies |
| `StatusAsync(StatusParams)` | `GET /v1/form990n/status` | Check IRS acknowledgement status |

**Key fields:** `TaxYr`, `TaxPeriodBeginDt`/`EndDt`, `IsGrossReceiptsUnder50K`,
`IsOrganizationTerminated`, `PrincipalOfficer`, `Business.USAddress`/`ForeignAddress`.

### Utility (`client.Utility`)

Health checks and cross-reference ID lookups.

| Method | Endpoint | Description |
|---|---|---|
| `PingAsync()` | `GET /v1/utility/ping` | Health check |
| `GetAllSubmissionIdAsync()` | `GET /v1/utility/getAllSubmissionId` | Get all submission IDs |
| `GetSubmissionIdByBusinessIdAsync(businessId)` | `GET /v1/utility/getSubmissionIdByBusinessId` | Look up submission by business ID |
| `GetSubmissionIdByRecordIdAsync(recordId)` | `GET /v1/utility/getSubmissionIdByRecordId` | Look up submission by record ID |
| `GetRecordIdsAsync()` | `GET /v1/utility/getRecordIds` | Get all record IDs |
| `GetRecordIdBySubmissionIdAsync(submissionId)` | `GET /v1/utility/getRecordIdBySubmissionId` | Get records for a submission |
| `GetRecordDetailBySubmissionIdAsync(submissionId)` | `GET /v1/utility/getRecordDetailBySubmissionId` | Get record details for a submission |
| `GetAllBusinessIdAsync()` | `GET /v1/utility/getAllBusinessId` | Get all business IDs |
| `GetBusinessIdBySubmissionIdAsync(submissionId)` | `GET /v1/utility/getBusinessIdBySubmissionId` | Get business ID for a submission |

### Nonprofits (`client.Nonprofits`)

| Method | Endpoint | Description |
|---|---|---|
| `GetOrganizationDetailsByEINAsync(ein)` | `GET /v1/nonprofits/getOrganizationDetailsByEIN` | Look up nonprofit organization details by EIN |

Also available: `client.Organizations` (business-entity queries over the same Form 990-N data) and
`client.FilingStatus` (a status-only convenience wrapper).

## Environment Variables

Set these in `dotnet/bridge/.env` (loaded automatically by the bridge via `DotNetEnv`) or export them in your shell.

| Variable | Required | Description |
|---|---|---|
| `TAX990_CLIENT_ID` | ✅ | OAuth client identifier |
| `TAX990_CLIENT_SECRET` | ✅ | OAuth client secret, used to sign the JWS |
| `TAX990_USER_TOKEN` | ✅ | OAuth audience token for this client |
| `TAX990_API_URL` | ✅ | Public API base URL — production: `https://api.tax990.com`, sandbox: `https://api-sandbox.tax990.com` |
| `TAX990_OAUTH_URL` | ✅ | OAuth base URL — production: `https://oauth.tax990.com`, sandbox: `https://oauth-sandbox.tax990.com` |

`Tax990Configuration.ApiUrl` / `OAuthUrl` can be set directly to override the env vars at the call site.

## Typical Workflow

1. **Instantiate** → `new Tax990Client(config)`
2. **Create a filing** → `Form990N.CreateAsync(request)` → store the returned `SubmissionId`
3. **Validate (optional)** → `Form990N.ValidateAsync(...)` to catch errors before transmit
4. **Review a draft** → `Form990N.GetPDFAsync(...)` for a pre-transmission preview
5. **Transmit** → `Form990N.TransmitAsync(...)` to e-file with the IRS
6. **Track status** → `Form990N.StatusAsync(...)` for acknowledgement status
7. **Look up organizations** → `Nonprofits.GetOrganizationDetailsByEINAsync(ein)` as needed

## Error Handling

All API errors surface as `Tax990Exception`, carrying the response `StatusCode`, `StatusNm`, and a
structured `Errors` list:

```csharp
try
{
    await client.Form990N.CreateAsync(request);
}
catch (Tax990Exception ex)
{
    Console.WriteLine($"{ex.StatusCode} {ex.StatusNm}: {ex.Message}");
}
```

## Testing

```bash
cd dotnet
dotnet test tests/Tax990.SDK.Tests/Tax990.SDK.Tests.csproj
```

## Documentation

🔗 [Tax990 Public API Docs](https://developer.tax990.com)

## Tech Stack

| Layer | Technology |
|---|---|
| Runtime | .NET 8 |
| HTTP | `HttpClient` + `IHttpClientFactory` |
| Auth | OAuth 2.0 Bearer tokens, JWS (HS256) via `Microsoft.IdentityModel.JsonWebTokens` |
| DI | `Microsoft.Extensions.DependencyInjection` |
| Tests | xUnit, Moq |

## License

MIT — internal SDK for Tax990 Public API integration.
