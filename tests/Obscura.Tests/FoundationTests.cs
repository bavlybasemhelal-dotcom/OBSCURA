using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Obscura.Web.Data;
using Obscura.Web.Models;
using Xunit;

namespace Obscura.Tests;

public sealed class FoundationTests
{
    [Theory]
    [InlineData("en", "ltr", "Every detail holds a clue.")]
    [InlineData("ar", "rtl", "كل تفصيل يحمل دليلًا.")]
    public async Task GuestHomeUsesRequestedLanguage(string culture, string direction, string heading)
    {
        using var factory = new FoundationFactory("Development");
        using var client = factory.CreateClient();

        using var response = await client.GetAsync($"/?culture={culture}&ui-culture={culture}");
        var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains($"lang=\"{culture}\" dir=\"{direction}\"", html);
        Assert.Contains($"<h1 id=\"foundation-title\">{heading}</h1>", html);
    }

    [Theory]
    [InlineData("/_dev/components?view=full", "/_dev/components?view=full")]
    [InlineData("https://external.invalid/", "/")]
    public async Task LanguagePostKeepsCultureAndRedirectsLocally(string returnUrl, string expectedLocation)
    {
        using var factory = new FoundationFactory("Development");
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var html = await client.GetStringAsync("/");
        var token = Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.True(token.Success);

        using var post = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = WebUtility.HtmlDecode(token.Groups[1].Value),
            ["culture"] = "ar",
            ["returnUrl"] = returnUrl
        });
        using var response = await client.PostAsync("/locale", post);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(expectedLocation, response.Headers.Location?.OriginalString);
        Assert.Contains("lang=\"ar\" dir=\"rtl\"", await client.GetStringAsync("/"));
    }

    [Theory]
    [InlineData("Development", HttpStatusCode.OK)]
    [InlineData("Production", HttpStatusCode.NotFound)]
    public async Task ShowcaseIsAvailableOnlyInDevelopment(string environment, HttpStatusCode expectedStatus)
    {
        using var factory = new FoundationFactory(environment);
        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/_dev/components");

        Assert.Equal(expectedStatus, response.StatusCode);
    }

    [Fact]
    public void StartupRegistersIdentityAndPostgreSql()
    {
        using var factory = new FoundationFactory("Development");
        using var scope = factory.Services.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        Assert.Equal("Npgsql.EntityFrameworkCore.PostgreSQL", db.Database.ProviderName);
        Assert.True(users.SupportsUserRole);
    }

    [Theory]
    [InlineData("Development", HttpStatusCode.ServiceUnavailable)]
    [InlineData("Production", HttpStatusCode.NotFound)]
    public async Task HealthRouteHonorsEnvironment(string environment, HttpStatusCode expectedStatus)
    {
        using var factory = new FoundationFactory(environment);
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/health");

        Assert.Equal(expectedStatus, response.StatusCode);
    }

    private sealed class FoundationFactory(string environment) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment(environment);
            builder.ConfigureAppConfiguration((_, config) =>
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:Obscura"] = ""
                }));
        }
    }
}
