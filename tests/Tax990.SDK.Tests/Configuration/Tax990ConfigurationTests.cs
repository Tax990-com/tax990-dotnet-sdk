using Tax990.SDK.Configuration;
using Tax990.SDK.Constants;

namespace Tax990.SDK.Tests.Configuration;

public class Tax990ConfigurationTests
{
    [Fact]
    public void Validate_ThrowsOnMissingClientId()
    {
        var config = new Tax990Configuration { ClientSecret = "s", UserToken = "t" };
        Assert.Throws<ArgumentException>(() => config.Validate());
    }

    [Fact]
    public void Validate_ThrowsOnMissingClientSecret()
    {
        var config = new Tax990Configuration { ClientId = "c", UserToken = "t" };
        Assert.Throws<ArgumentException>(() => config.Validate());
    }

    [Fact]
    public void Validate_ThrowsOnMissingUserToken()
    {
        var config = new Tax990Configuration { ClientId = "c", ClientSecret = "s" };
        Assert.Throws<ArgumentException>(() => config.Validate());
    }

    [Fact]
    public void Validate_PassesWithAllCredentials()
    {
        var config = new Tax990Configuration { ClientId = "c", ClientSecret = "s", UserToken = "t" };
        var ex = Record.Exception(() => config.Validate());
        Assert.Null(ex);
    }

    [Fact]
    public void ResolveUrls_DefaultsSandbox()
    {
        var config = new Tax990Configuration { ClientId = "c", ClientSecret = "s", UserToken = "t" };
        var (apiUrl, oauthUrl) = config.ResolveUrls();
        Assert.Equal("http://localhost:9005", apiUrl);
        Assert.Equal("http://localhost:4000", oauthUrl);
    }

    [Fact]
    public void ResolveUrls_Production()
    {
        var config = new Tax990Configuration
        {
            ClientId = "c", ClientSecret = "s", UserToken = "t",
            Environment = Environments.Production
        };
        var (apiUrl, oauthUrl) = config.ResolveUrls();
        Assert.Equal("https://api.tax990.com", apiUrl);
        Assert.Equal("https://oauth.tax990.com", oauthUrl);
    }

    [Fact]
    public void ResolveUrls_CustomOverride()
    {
        var config = new Tax990Configuration
        {
            ClientId = "c", ClientSecret = "s", UserToken = "t",
            ApiUrl = "https://custom-api.example.com",
            OAuthUrl = "https://custom-oauth.example.com"
        };
        var (apiUrl, oauthUrl) = config.ResolveUrls();
        Assert.Equal("https://custom-api.example.com", apiUrl);
        Assert.Equal("https://custom-oauth.example.com", oauthUrl);
    }

    [Fact]
    public void ResolveUrls_UnknownEnvironmentThrows()
    {
        var config = new Tax990Configuration
        {
            ClientId = "c", ClientSecret = "s", UserToken = "t",
            Environment = "unknown"
        };
        Assert.Throws<ArgumentException>(() => config.ResolveUrls());
    }
}
