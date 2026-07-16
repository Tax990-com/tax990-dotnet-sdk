namespace Tax990.SDK.Constants;

/// <summary>
/// IRS filing status identifiers.
/// </summary>
public enum FilingStatusId
{
    InProgress = 1,
    Transmitted = 2,
    Accepted = 3,
    Rejected = 4
}

/// <summary>
/// Supported IRS form types.
/// </summary>
public enum FormType
{
    Form990 = 1,
    Form990EZ = 2,
    Form990N = 3,
    Form990PF = 4
}
