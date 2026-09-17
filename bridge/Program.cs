using Tax990.SDK.Clients;
using Tax990.SDK.Configuration;
using Tax990.SDK.Requests;

DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
app.UseCors();

var apiUrl = Environment.GetEnvironmentVariable("TAX990_API_URL");
var oauthUrl = Environment.GetEnvironmentVariable("TAX990_OAUTH_URL");

var client = new Tax990Client(new Tax990Configuration
{
    ClientId = Environment.GetEnvironmentVariable("TAX990_CLIENT_ID") ?? "",
    ClientSecret = Environment.GetEnvironmentVariable("TAX990_CLIENT_SECRET") ?? "",
    UserToken = Environment.GetEnvironmentVariable("TAX990_USER_TOKEN") ?? "",
    ApiUrl = string.IsNullOrEmpty(apiUrl) ? null : apiUrl,
    OAuthUrl = string.IsNullOrEmpty(oauthUrl) ? null : oauthUrl,
});

static IResult Fail(Exception e) => Results.Json(new { StatusCode = 500, StatusMessage = e.Message }, statusCode: 500);
static List<string>? Csv(string? s) => string.IsNullOrEmpty(s) ? null : s.Split(',').ToList();

// ─── Auth ────────────────────────────────────────────────────────
app.MapPost("/api/auth/token", async () => {
    try { return Results.Ok(await client.Utility.PingAsync()); } catch (Exception e) { return Fail(e); }
});
app.MapGet("/api/auth/server-time", async () => {
    try { return Results.Ok(await client.Utility.PingAsync()); } catch (Exception e) { return Fail(e); }
});

// ─── Form 990-N ──────────────────────────────────────────────────
app.MapPost("/api/form990n/create", async (HttpRequest req, CreateForm990NRequest body) => {
    try {
        var key = req.Headers["idempotency-key"].FirstOrDefault();
        return Results.Ok(await client.Form990N.CreateAsync(body, key));
    } catch (Exception e) { return Fail(e); }
});
app.MapPost("/api/form990n/update", async (UpdateForm990NRequest body) => {
    try { return Results.Ok(await client.Form990N.UpdateAsync(body)); } catch (Exception e) { return Fail(e); }
});
app.MapGet("/api/form990n/get", async (string SubmissionId, string? RecordId) => {
    try { return Results.Ok(await client.Form990N.GetAsync(new GetForm990NParams { SubmissionId = SubmissionId, RecordId = RecordId })); }
    catch (Exception e) { return Fail(e); }
});
app.MapGet("/api/form990n/list", async (string? SubmissionId, string? BusinessId) => {
    try { return Results.Ok(await client.Form990N.ListAsync(new ListForm990NParams { SubmissionId = SubmissionId, BusinessId = BusinessId })); }
    catch (Exception e) { return Fail(e); }
});
app.MapDelete("/api/form990n/delete", async (string SubmissionId, string? RecordId) => {
    try { return Results.Ok(await client.Form990N.DeleteAsync(new DeleteForm990NParams { SubmissionId = SubmissionId, RecordId = RecordId })); }
    catch (Exception e) { return Fail(e); }
});
app.MapGet("/api/form990n/validate", async (string SubmissionId, string RecordIds) => {
    try { return Results.Ok(await client.Form990N.ValidateAsync(new ValidateForm990NParams { SubmissionId = SubmissionId, RecordIds = Csv(RecordIds) ?? new() })); }
    catch (Exception e) { return Fail(e); }
});
app.MapPost("/api/form990n/transmit", async (TransmitForm990NRequest body) => {
    try { return Results.Ok(await client.Form990N.TransmitAsync(body)); } catch (Exception e) { return Fail(e); }
});
app.MapGet("/api/form990n/getPDF", async (string SubmissionId, string? RecordIds) => {
    try { return Results.Ok(await client.Form990N.GetPDFAsync(new GetPDFParams { SubmissionId = SubmissionId, RecordIds = Csv(RecordIds) })); }
    catch (Exception e) { return Fail(e); }
});
app.MapGet("/api/form990n/status", async (string SubmissionId, string? RecordIds) => {
    try { return Results.Ok(await client.Form990N.StatusAsync(new StatusParams { SubmissionId = SubmissionId, RecordIds = Csv(RecordIds) })); }
    catch (Exception e) { return Fail(e); }
});

// ─── Utility ─────────────────────────────────────────────────────
app.MapGet("/api/utility/ping", async () => { try { return Results.Ok(await client.Utility.PingAsync()); } catch (Exception e) { return Fail(e); } });
app.MapGet("/api/utility/getAllSubmissionId", async () => { try { return Results.Ok(await client.Utility.GetAllSubmissionIdAsync()); } catch (Exception e) { return Fail(e); } });
app.MapGet("/api/utility/getSubmissionIdByBusinessId", async (string businessId) => { try { return Results.Ok(await client.Utility.GetSubmissionIdByBusinessIdAsync(businessId)); } catch (Exception e) { return Fail(e); } });
app.MapGet("/api/utility/getSubmissionIdByRecordId", async (string recordId) => { try { return Results.Ok(await client.Utility.GetSubmissionIdByRecordIdAsync(recordId)); } catch (Exception e) { return Fail(e); } });
app.MapGet("/api/utility/getRecordIds", async () => { try { return Results.Ok(await client.Utility.GetRecordIdsAsync()); } catch (Exception e) { return Fail(e); } });
app.MapGet("/api/utility/getRecordIdBySubmissionId", async (string submissionId) => { try { return Results.Ok(await client.Utility.GetRecordIdBySubmissionIdAsync(submissionId)); } catch (Exception e) { return Fail(e); } });
app.MapGet("/api/utility/getRecordDetailBySubmissionId", async (string submissionId) => { try { return Results.Ok(await client.Utility.GetRecordDetailBySubmissionIdAsync(submissionId)); } catch (Exception e) { return Fail(e); } });
app.MapGet("/api/utility/getAllBusinessId", async () => { try { return Results.Ok(await client.Utility.GetAllBusinessIdAsync()); } catch (Exception e) { return Fail(e); } });
app.MapGet("/api/utility/getBusinessIdBySubmissionId", async (string submissionId) => { try { return Results.Ok(await client.Utility.GetBusinessIdBySubmissionIdAsync(submissionId)); } catch (Exception e) { return Fail(e); } });

// ─── Nonprofits ──────────────────────────────────────────────────
app.MapGet("/api/nonprofits/getOrganizationDetailsByEIN", async (string ein) => {
    try { return Results.Ok(await client.Nonprofits.GetOrganizationDetailsByEINAsync(ein)); } catch (Exception e) { return Fail(e); }
});

app.Urls.Add($"http://localhost:{Environment.GetEnvironmentVariable("PORT") ?? "4100"}");
app.Run();
