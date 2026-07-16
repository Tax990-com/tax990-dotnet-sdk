using Tax990.SDK.Configuration;

namespace Tax990.SDK.Tests.Configuration;

public class Tax990ConfigurationTests
{
    [Fact]
    public void Validate_ThrowsWhenClientIdMissing()
    {
        var config = new Tax990Configuration
        {
            ClientSecret = "secret",
            UserToken = "token"
        };

        Assert.Throws<ArgumentException>(() => config.Validate());
    }

    [Fact]
    public void Validate_ThrowsWhenClientSecretMissing()
    {
        var config = new Tax990Configuration
        {
            ClientId = "id",
            UserToken = "token"
        };

        Assert.Throws<ArgumentException>(() => config.Validate());
    }

    [Fact]
    public void Validate_ThrowsWhenUserTokenMissing()
    {
        var config = new Tax990Configuration
        {
            ClientId = "id",
            ClientSecret = "secret"
        };

        Assert.Throws<ArgumentException>(() => config.Validate());
    }

    [Fact]
    public void Validate_PassesWithAllCredentials()
    {
        var config = new Tax990Configuration
        {
            ClientId = "id",
            ClientSecret = "secret",
            UserToken = "token"
        };

        var ex = Record.Exception(() => config.Validate());
        Assert.Null(ex);
    }

    [Fact]
    public void ResolveUrls_ReturnsSandboxByDefault()
    {
        var config = new Tax990Configuration
        {
            ClientId = "id",
            ClientSecret = "secret",
            UserToken = "token"
        };

        var (apiUrl, oauthUrl) = config.ResolveUrls();

        Assert.Equal("http://localhost:9005", apiUrl);
        Assert.Equal("http://localhost:4000", oauthUrl);
    }

    [Fact]
    public void ResolveUrls_ReturnsProductionUrls()
    {
        var config = new Tax990Configuration
        {
            ClientId = "id",
            ClientSecret = "secret",
            UserToken = "token",
            Environment = "production"
        };

        var (apiUrl, oauthUrl) = config.ResolveUrls();

        Assert.Equal("https://api.tax990.com", apiUrl);
        Assert.Equal("https://oauth.tax990.com", oauthUrl);
    }

    [Fact]
    public void ResolveUrls_CustomUrlsOverrideDefaults()
    {
        var config = new Tax990Configuration
        {
            ClientId = "id",
            ClientSecret = "secret",
            UserToken = "token",
            ApiUrl = "https://custom-api.example.com",
            OAuthUrl = "https://custom-oauth.example.com"
        };

        var (apiUrl, oauthUrl) = config.ResolveUrls();

        Assert.Equal("https://custom-api.example.com", apiUrl);
        Assert.Equal("https://custom-oauth.example.com", oauthUrl);
    }

    [Fact]
    public void ResolveUrls_ThrowsOnUnknownEnvironment()
    {
        var config = new Tax990Configuration
        {
            ClientId = "id",
            ClientSecret = "secret",
            UserToken = "token",
            Environment = "staging"
        };

        Assert.Throws<ArgumentException>(() => config.ResolveUrls());
    }

    [Fact]
    public void DefaultTimeout_Is30000()
    {
        var config = new Tax990Configuration();
        Assert.Equal(30000, config.TimeoutMs);
    }
}
