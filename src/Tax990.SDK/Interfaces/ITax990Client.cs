namespace Tax990.SDK.Interfaces;

/// <summary>
/// Main client interface for the Tax990 SDK.
/// </summary>
public interface ITax990Client
{
    /// <summary>
    /// Form 990-N filing operations.
    /// </summary>
    IForm990NClient Form990N { get; }

    /// <summary>
    /// Organization-related queries.
    /// </summary>
    IOrganizationClient Organizations { get; }

    /// <summary>
    /// Filing status queries.
    /// </summary>
    IFilingStatusClient FilingStatus { get; }
}
