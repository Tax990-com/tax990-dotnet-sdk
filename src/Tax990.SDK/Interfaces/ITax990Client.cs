namespace Tax990.SDK.Interfaces;

public interface ITax990Client
{
    IForm990NClient Form990N { get; }
    IOrganizationClient Organizations { get; }
    IFilingStatusClient FilingStatus { get; }
    IUtilityClient Utility { get; }
    INonprofitsClient Nonprofits { get; }
}
