using Tax990.SDK.Clients;
using Tax990.SDK.Configuration;
using Tax990.SDK.Models;
using Tax990.SDK.Requests;

var config = new Tax990Configuration
{
    ClientId = Environment.GetEnvironmentVariable("TAX990_CLIENT_ID") ?? throw new Exception("TAX990_CLIENT_ID not set"),
    ClientSecret = Environment.GetEnvironmentVariable("TAX990_CLIENT_SECRET") ?? throw new Exception("TAX990_CLIENT_SECRET not set"),
    UserToken = Environment.GetEnvironmentVariable("TAX990_USER_TOKEN") ?? throw new Exception("TAX990_USER_TOKEN not set"),
    Environment = "sandbox"
};

using var client = new Tax990Client(config);

var createRequest = new CreateForm990NRequest
{
    Form990NRecords = new List<Form990NRecord>
    {
        new()
        {
            Business = new Business
            {
                BusinessNm = "Example Nonprofit",
                EIN = "123456789",
                EmailAddress = "contact@example.org",
                Phone = "5551234567",
                IsForeign = false,
                USAddress = new USAddress
                {
                    Address1 = "123 Main St",
                    City = "Springfield",
                    State = "IL",
                    ZipCd = "62701"
                }
            },
            Form990N = new Form990NData
            {
                SequenceId = "1",
                TaxYr = "2024",
                TaxPeriodBeginDt = "2024-01-01",
                TaxPeriodEndDt = "2024-12-31",
                IsGrossReceiptsUnder50K = true,
                IsOrganizationTerminated = false,
                WebsiteAddress = "https://example.org",
                PrincipalOfficer = new PrincipalOfficer
                {
                    OfficerNm = "Jane Doe",
                    IsForeign = false,
                    USAddress = new USAddress
                    {
                        Address1 = "456 Oak Ave",
                        City = "Springfield",
                        State = "IL",
                        ZipCd = "62701"
                    }
                }
            }
        }
    }
};

var result = await client.Form990N.CreateAsync(createRequest);
Console.WriteLine($"SubmissionId: {result.SubmissionId}");

if (result.Form990NRecords?.SuccessRecords != null)
{
    foreach (var record in result.Form990NRecords.SuccessRecords)
    {
        Console.WriteLine($"  Record: {record.RecordId} - {record.RecordStatus}");
    }
}
