using System.Text.Json;
using Tax990.SDK.Models;
using Tax990.SDK.Requests;
using Tax990.SDK.Responses;
using Tax990.SDK.Serialization;

namespace Tax990.SDK.Tests.Serialization;

public class JsonSerializationTests
{
    [Fact]
    public void CreateRequest_SerializesWithCorrectPropertyNames()
    {
        var request = new CreateForm990NRequest
        {
            Form990NRecords = new List<Form990NRecord>
            {
                new()
                {
                    Business = new Business
                    {
                        BusinessNm = "Test Org",
                        EIN = "12-3456789",
                        IsForeign = false,
                        USAddress = new USAddress
                        {
                            Address1 = "123 Main St",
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
                            OfficerNm = "John Doe",
                            IsForeign = false,
                            USAddress = new USAddress
                            {
                                Address1 = "456 Oak Ave",
                                City = "Austin",
                                State = "TX",
                                ZipCd = "78702"
                            }
                        }
                    }
                }
            }
        };

        var json = JsonSerializer.Serialize(request, JsonOptions.Default);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        Assert.True(root.TryGetProperty("Form990NRecords", out var records));
        Assert.Equal(1, records.GetArrayLength());

        var record = records[0];
        Assert.True(record.TryGetProperty("Business", out var biz));
        Assert.Equal("Test Org", biz.GetProperty("BusinessNm").GetString());
        Assert.Equal("12-3456789", biz.GetProperty("EIN").GetString());
    }

    [Fact]
    public void ApiResponse_DeserializesSuccessRecords()
    {
        var json = """
        {
            "StatusCode": 200,
            "StatusNm": "Ok",
            "StatusMessage": "Success",
            "CorrelationId": "abc-123",
            "SubmissionId": "sub-001",
            "Form990NRecords": {
                "SuccessRecords": [
                    {
                        "SequenceId": "1",
                        "RecordId": "rec-001",
                        "BusinessId": "biz-001",
                        "RecordStatus": "Created",
                        "CreatedTs": "2024-01-01T00:00:00Z",
                        "UpdatedTs": "2024-01-01T00:00:00Z"
                    }
                ],
                "ErrorRecords": null
            },
            "Errors": null
        }
        """;

        var response = JsonSerializer.Deserialize<ApiResponse<SuccessRecord, ErrorRecord>>(json, JsonOptions.Default);

        Assert.NotNull(response);
        Assert.Equal(200, response.StatusCode);
        Assert.Equal("Ok", response.StatusNm);
        Assert.Equal("sub-001", response.SubmissionId);
        Assert.NotNull(response.Form990NRecords?.SuccessRecords);
        Assert.Single(response.Form990NRecords.SuccessRecords);
        Assert.Equal("rec-001", response.Form990NRecords.SuccessRecords[0].RecordId);
        Assert.Equal("Created", response.Form990NRecords.SuccessRecords[0].RecordStatus);
    }

    [Fact]
    public void ApiResponse_DeserializesErrorRecords()
    {
        var json = """
        {
            "StatusCode": 300,
            "StatusNm": "PartialSuccess",
            "StatusMessage": "Some records failed",
            "CorrelationId": "abc-456",
            "SubmissionId": "sub-002",
            "Form990NRecords": {
                "SuccessRecords": null,
                "ErrorRecords": [
                    {
                        "SequenceId": "1",
                        "RecordId": null,
                        "BusinessId": null,
                        "RecordStatus": "Failed",
                        "Errors": [
                            {
                                "Classification": "Error",
                                "Code": "F990N001",
                                "Message": "EIN is required",
                                "Field": "EIN"
                            }
                        ]
                    }
                ]
            },
            "Errors": null
        }
        """;

        var response = JsonSerializer.Deserialize<ApiResponse<SuccessRecord, ErrorRecord>>(json, JsonOptions.Default);

        Assert.NotNull(response);
        Assert.Equal(300, response.StatusCode);
        Assert.NotNull(response.Form990NRecords?.ErrorRecords);
        Assert.Single(response.Form990NRecords.ErrorRecords);
        Assert.NotNull(response.Form990NRecords.ErrorRecords[0].Errors);
        Assert.Equal("F990N001", response.Form990NRecords.ErrorRecords[0].Errors![0].Code);
    }

    [Fact]
    public void PDFResponse_DeserializesCorrectly()
    {
        var json = """
        {
            "StatusCode": 200,
            "StatusName": "Ok",
            "StatusMessage": "Success",
            "CorrelationId": "abc-789",
            "SubmissionId": "sub-003",
            "Form990NRecords": [
                {
                    "RecordId": "rec-001",
                    "PDFUrl": "https://example.com/pdf/rec-001.pdf"
                }
            ],
            "Errors": null
        }
        """;

        var response = JsonSerializer.Deserialize<PDFResponse>(json, JsonOptions.Default);

        Assert.NotNull(response);
        Assert.Equal(200, response.StatusCode);
        Assert.Equal("Ok", response.StatusName);
        Assert.NotNull(response.Form990NRecords);
        Assert.Single(response.Form990NRecords);
        Assert.Equal("rec-001", response.Form990NRecords[0].RecordId);
    }

    [Fact]
    public void NullValues_AreOmittedInSerialization()
    {
        var business = new Business { BusinessNm = "Test", EIN = "123456789" };
        var json = JsonSerializer.Serialize(business, JsonOptions.Default);

        Assert.DoesNotContain("DBANm", json);
        Assert.DoesNotContain("Phone", json);
        Assert.Contains("BusinessNm", json);
        Assert.Contains("EIN", json);
    }

    [Fact]
    public void Deserialization_IsCaseInsensitive()
    {
        var json = """{"statuscode": 200, "statusnm": "Ok", "STATUSMESSAGE": "Success"}""";
        var response = JsonSerializer.Deserialize<ApiResponse<SuccessRecord, ErrorRecord>>(json, JsonOptions.Default);

        Assert.NotNull(response);
        Assert.Equal(200, response.StatusCode);
    }
}
