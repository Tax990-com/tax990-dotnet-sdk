using Tax990.SDK.Clients;
using Tax990.SDK.Configuration;
using Tax990.SDK.Constants;
using Tax990.SDK.Exceptions;
using Tax990.SDK.Models;
using Tax990.SDK.Requests;

// Initialize the client
using var client = new Tax990Client(new Tax990Configuration
{
    ClientId = "YOUR_CLIENT_ID",
    ClientSecret = "YOUR_CLIENT_SECRET",
    UserToken = "YOUR_USER_TOKEN",
    Environment = Environments.Sandbox
});

// Create a 990-N return
try
{
    var createRequest = new CreateForm990NRequest
    {
        Form990NRecords = new List<Form990NRecord>
        {
            new()
            {
                Business = new Business
                {
                    BusinessNm = "Example Nonprofit Organization",
                    EIN = "12-3456789",
                    IsForeign = false,
                    EmailAddress = "contact@example.org",
                    Phone = "5551234567",
                    USAddress = new USAddress
                    {
                        Address1 = "100 Main Street",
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
                            Address1 = "100 Main Street",
                            City = "Austin",
                            State = "TX",
                            ZipCd = "78701"
                        }
                    }
                }
            }
        }
    };

    var response = await client.Form990N.CreateAsync(createRequest);

    Console.WriteLine($"Status: {response.StatusNm}");
    Console.WriteLine($"Submission ID: {response.SubmissionId}");

    if (response.Form990NRecords?.SuccessRecords != null)
    {
        foreach (var record in response.Form990NRecords.SuccessRecords)
        {
            Console.WriteLine($"  Record {record.RecordId}: {record.RecordStatus}");
        }
    }

    if (response.Form990NRecords?.ErrorRecords != null)
    {
        foreach (var record in response.Form990NRecords.ErrorRecords)
        {
            Console.WriteLine($"  Error in record {record.SequenceId}:");
            foreach (var error in record.Errors ?? new())
            {
                Console.WriteLine($"    [{error.Code}] {error.Message}");
            }
        }
    }
}
catch (ValidationException ex)
{
    Console.WriteLine($"Validation failed: {ex.Message}");
    foreach (var error in ex.Errors)
    {
        Console.WriteLine($"  [{error.Code}] {error.Field}: {error.Message}");
    }
}
catch (AuthenticationException ex)
{
    Console.WriteLine($"Authentication failed: {ex.Message}");
}
catch (Tax990Exception ex)
{
    Console.WriteLine($"API error [{ex.Code}]: {ex.Message}");
}
