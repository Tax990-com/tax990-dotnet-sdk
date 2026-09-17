using System.Text.Json;
using Tax990.SDK.Models;
using Tax990.SDK.Requests;
using Tax990.SDK.Responses;
using Tax990.SDK.Serialization;

namespace Tax990.SDK.Tests.Serialization;

public class JsonSerializationTests
{
    [Fact]
    public void CreateRequest_SerializesCorrectly()
    {
        var request = new CreateForm990NRequest
        {
            Form990NRecords = new List<Form990NRecord>
            {
                new()
                {
                    Business = new Business { EIN = "123456789", BusinessNm = "Test Org" },
                    Form990N = new Form990NData { TaxYr = "2024", SequenceId = "1" }
                }
            }
        };

        var json = JsonSerializer.Serialize(request, JsonOptions.Default);
        Assert.Contains("123456789", json);
        Assert.Contains("Test Org", json);
    }

    [Fact]
    public void ApiResponse_DeserializesCorrectly()
    {
        var json = """
        {
            "StatusCode": 200,
            "StatusMessage": "Success",
            "SubmissionId": "sub-001",
            "Form990NRecords": {
                "SuccessRecords": [
                    { "SequenceId": "1", "RecordId": "rec-001", "RecordStatus": "Created" }
                ],
                "ErrorRecords": []
            }
        }
        """;

        var response = JsonSerializer.Deserialize<ApiResponse<SuccessRecord, ErrorRecord>>(json, JsonOptions.Default);
        Assert.NotNull(response);
        Assert.Equal(200, response.StatusCode);
        Assert.Equal("sub-001", response.SubmissionId);
        Assert.NotNull(response.Form990NRecords);
        Assert.Single(response.Form990NRecords.SuccessRecords!);
        Assert.Equal("rec-001", response.Form990NRecords.SuccessRecords![0].RecordId);
    }

    [Fact]
    public void UpdateRequest_IncludesPartialUpdatesFlag()
    {
        var request = new UpdateForm990NRequest
        {
            SubmissionId = "sub-001",
            IsAllowPartialUpdates = true,
            Form990NRecords = new List<Form990NRecord>()
        };

        var json = JsonSerializer.Serialize(request, JsonOptions.Default);
        Assert.Contains("IsAllowPartialUpdates", json);
    }

    [Fact]
    public void NullProperties_AreOmitted()
    {
        var record = new SuccessRecord { SequenceId = "1", RecordId = null };
        var json = JsonSerializer.Serialize(record, JsonOptions.Default);
        Assert.DoesNotContain("recordId", json);
    }
}
