using Microsoft.Extensions.DependencyInjection;
using Tax990.SDK.Extensions;
using Tax990.SDK.Helpers;
using Tax990.SDK.Interfaces;
using Tax990.SDK.Requests;

var services = new ServiceCollection();

services.AddTax990Sdk(config =>
{
    config.ClientId = Environment.GetEnvironmentVariable("TAX990_CLIENT_ID") ?? throw new Exception("TAX990_CLIENT_ID not set");
    config.ClientSecret = Environment.GetEnvironmentVariable("TAX990_CLIENT_SECRET") ?? throw new Exception("TAX990_CLIENT_SECRET not set");
    config.UserToken = Environment.GetEnvironmentVariable("TAX990_USER_TOKEN") ?? throw new Exception("TAX990_USER_TOKEN not set");
    config.Environment = "sandbox";
});

var provider = services.BuildServiceProvider();

var client = provider.GetRequiredService<ITax990Client>();

// Utility: ping
var ping = await client.Utility.PingAsync();
Console.WriteLine($"Ping: {ping.Message}");

// Utility: get all submission IDs
var submissions = await client.Utility.GetAllSubmissionIdAsync();
Console.WriteLine($"Submission IDs: {submissions.Data?.Count ?? 0}");

// Nonprofits: lookup by EIN
var ein = args.Length > 0 ? args[0] : "123456789";
if (EinValidator.Validate(ein))
{
    var org = await client.Nonprofits.GetOrganizationDetailsByEINAsync(ein);
    Console.WriteLine($"Organization: {org.OrganizationDetail?.OrganizationNm}");
}

// Filing status
var submissionId = args.Length > 1 ? args[1] : "your-submission-id";
var status = await client.FilingStatus.GetAsync(new StatusParams { SubmissionId = submissionId });
Console.WriteLine($"Filing Status: {status.StatusMessage}");
