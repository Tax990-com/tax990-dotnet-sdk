# tax990-dotnet-sdk

Official .NET SDK for the Tax990 Public API — IRS Form 990-N e-filing, utility lookups, and
nonprofit organization search.

🔗 API Reference: [developer.tax990.com](https://developer.tax990.com)

## Installation

```bash
dotnet add package Tax990.SDK
```

Or build from source:

```bash
dotnet build Tax990.SDK.sln
```

## Quick start

```csharp
using Tax990.SDK.Clients;
using Tax990.SDK.Configuration;

var client = new Tax990Client(new Tax990Configuration
{
    ClientId = Environment.GetEnvironmentVariable("TAX990_CLIENT_ID")!,
    ClientSecret = Environment.GetEnvironmentVariable("TAX990_CLIENT_SECRET")!,
    UserToken = Environment.GetEnvironmentVariable("TAX990_USER_TOKEN")!,
});

var ping = await client.Utility.PingAsync();
Console.WriteLine(ping);
```

### With ASP.NET Core (Dependency Injection)

```csharp
builder.Services.AddTax990Sdk(config =>
{
    config.ClientId = builder.Configuration["Tax990:ClientId"]!;
    config.ClientSecret = builder.Configuration["Tax990:ClientSecret"]!;
    config.UserToken = builder.Configuration["Tax990:UserToken"]!;
    config.Environment = "sandbox";
});

// Inject anywhere:
public class FilingService(IForm990NClient form990n)
{
    public Task<ApiResponse<SuccessRecord, ErrorRecord>> CreateAsync(CreateForm990NRequest request)
        => form990n.CreateAsync(request);
}
```

## Environment variables

Create a `.env` file in `bridge/` (loaded automatically via `DotNetEnv`):

```
TAX990_CLIENT_ID=...
TAX990_CLIENT_SECRET=...
TAX990_USER_TOKEN=...
TAX990_API_URL=https://api-sandbox.tax990.com
TAX990_OAUTH_URL=https://oauth-sandbox.tax990.com
```

| Variable | Required | Description |
|---|---|---|
| `TAX990_CLIENT_ID` | ✅ | OAuth client identifier |
| `TAX990_CLIENT_SECRET` | ✅ | OAuth client secret, used to sign the JWS |
| `TAX990_USER_TOKEN` | ✅ | OAuth audience token for this client |
| `TAX990_API_URL` | ✅ | API base URL — production: `https://api.tax990.com`, sandbox: `https://api-sandbox.tax990.com` |
| `TAX990_OAUTH_URL` | ✅ | OAuth base URL — production: `https://oauth.tax990.com`, sandbox: `https://oauth-sandbox.tax990.com` |

`Tax990Configuration.ApiUrl` / `OAuthUrl` can be set directly to override env vars at the call site.

## Available modules

### Form 990-N (`client.Form990N`)

| Method | Endpoint | Description |
|---|---|---|
| `CreateAsync(CreateForm990NRequest, idempotencyKey?)` | `POST /v1/form990n/create` | Create a new filing |
| `UpdateAsync(UpdateForm990NRequest)` | `POST /v1/form990n/update` | Update an existing filing |
| `GetAsync(GetForm990NParams)` | `GET /v1/form990n/get` | Retrieve a filing by SubmissionId |
| `ListAsync(ListForm990NParams)` | `GET /v1/form990n/list` | List filings |
| `DeleteAsync(DeleteForm990NParams)` | `DELETE /v1/form990n/delete` | Delete an untransmitted filing |
| `ValidateAsync(ValidateForm990NParams)` | `GET /v1/form990n/validate` | Validate before transmit |
| `TransmitAsync(TransmitForm990NRequest)` | `POST /v1/form990n/transmit` | E-file to the IRS |
| `GetPDFAsync(GetPDFParams)` | `GET /v1/form990n/getPDF` | Download PDF copies |
| `StatusAsync(StatusParams)` | `GET /v1/form990n/status` | Check IRS acknowledgement status |

### Utility (`client.Utility`)

| Method | Endpoint | Description |
|---|---|---|
| `PingAsync()` | `GET /v1/utility/ping` | Health check |
| `GetAllSubmissionIdAsync()` | `GET /v1/utility/getAllSubmissionId` | All submission IDs |
| `GetSubmissionIdByBusinessIdAsync(businessId)` | `GET /v1/utility/getSubmissionIdByBusinessId` | Submission by business ID |
| `GetSubmissionIdByRecordIdAsync(recordId)` | `GET /v1/utility/getSubmissionIdByRecordId` | Submission by record ID |
| `GetRecordIdsAsync()` | `GET /v1/utility/getRecordIds` | All record IDs |
| `GetRecordIdBySubmissionIdAsync(submissionId)` | `GET /v1/utility/getRecordIdBySubmissionId` | Records for a submission |
| `GetRecordDetailBySubmissionIdAsync(submissionId)` | `GET /v1/utility/getRecordDetailBySubmissionId` | Record details |
| `GetAllBusinessIdAsync()` | `GET /v1/utility/getAllBusinessId` | All business IDs |
| `GetBusinessIdBySubmissionIdAsync(submissionId)` | `GET /v1/utility/getBusinessIdBySubmissionId` | Business ID for a submission |

### Nonprofits (`client.Nonprofits`)

| Method | Endpoint | Description |
|---|---|---|
| `GetOrganizationDetailsByEINAsync(ein)` | `GET /v1/nonprofits/getOrganizationDetailsByEIN` | Nonprofit details by EIN |

Also available: `client.Organizations`, `client.FilingStatus`.

## Typical workflow

1. `new Tax990Client(config)` — instantiate
2. `await client.Form990N.CreateAsync(request)` → store the returned `SubmissionId`
3. `await client.Form990N.ValidateAsync(...)` — catch errors before transmit (optional)
4. `await client.Form990N.GetPDFAsync(...)` — review the draft PDF (optional)
5. `await client.Form990N.TransmitAsync(...)` — e-file to the IRS
6. `await client.Form990N.StatusAsync(...)` — poll for IRS acknowledgement

## Error handling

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

## Running tests

```bash
dotnet test tests/Tax990.SDK.Tests/Tax990.SDK.Tests.csproj
```

## Bridge server (for use with tax990-ui-sdk)

`bridge/` is a minimal ASP.NET Core app that exposes all SDK methods as REST endpoints, so the
`tax990-ui-sdk` React app can exercise this SDK through its UI.

```bash
# start bridge on http://localhost:4100
dotnet run --project bridge/
```

Add `PORT=xxxx` to `bridge/.env` to run on a different port.

Then in `tax990-ui-sdk`, set `VITE_BRIDGE_URL=http://localhost:4100` and run `npm run dev`.

## Project structure

```
tax990-dotnet-sdk/
├── src/
│   └── Tax990.SDK/
│       ├── Authentication/   OAuthClient, TokenManager
│       ├── Clients/          Tax990Client, Form990NClient, UtilityClient, ...
│       ├── Configuration/    Tax990Configuration
│       ├── Constants/        Environments, Enums (FilingStatusId, FormType)
│       ├── Exceptions/       Tax990Exception
│       ├── Extensions/       ServiceCollectionExtensions (DI)
│       ├── Helpers/          EinValidator, WebhookVerifier
│       ├── Interfaces/       ITax990Client, IForm990NClient, ...
│       ├── Models/           Address, Business, Form990NData, ...
│       ├── Requests/         CreateForm990NRequest, UpdateForm990NRequest, ...
│       └── Responses/        ApiResponse<T,E>, Records
├── bridge/                   ASP.NET Core bridge server for tax990-ui-sdk
├── samples/
│   ├── BasicSample/
│   └── AdvancedSample/
├── tests/
│   └── Tax990.SDK.Tests/
└── Tax990.SDK.sln
```

## Tech stack

| Layer | Technology |
|---|---|
| Runtime | .NET 8 |
| HTTP | `HttpClient` + `IHttpClientFactory` |
| Auth | OAuth 2.0, JWS (HS256) via `Microsoft.IdentityModel.JsonWebTokens` |
| DI | `Microsoft.Extensions.DependencyInjection` |
| Bridge | ASP.NET Core minimal API |
| Tests | xUnit, Moq |

## License

MIT
