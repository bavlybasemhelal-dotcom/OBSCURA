using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Obscura.Web.Data;
using Obscura.Web.Services;
using Xunit;

namespace Obscura.Tests;

public sealed class PostgreSqlAccountTests
{
    [LocalAccountFact]
    public async Task RegistrationAndRoleSpecificAccessUseRealIdentity()
    {
        using var factory = new AccountFactory(GetScratchConnection());
        using var player = NewClient(factory);
        using var guest = NewClient(factory);
        using var admin = NewClient(factory);
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Assert.False(await db.Users.AnyAsync(), "Use a migrated scratch database with no accounts.");
        var setup = scope.ServiceProvider.GetRequiredService<IdentitySetup>();

        var key = Guid.NewGuid().ToString("N");
        var adminEmail = $"admin-{key}@example.invalid";
        var playerEmail = $"player-{key}@example.invalid";
        var password = $"Local!9a{Guid.NewGuid():N}";

        try
        {
            await setup.ApplyAsync(adminEmail, password, resetPassword: false);
            await setup.ApplyAsync(adminEmail, password, resetPassword: false);
            Assert.Equal(1, await db.Users.CountAsync(account => account.Email == adminEmail));

            using var guestAdmin = await guest.GetAsync("/Admin");
            AssertRedirect(guestAdmin, "/Admin/Login");
            using var guestPlayer = await guest.GetAsync("/Investigator");
            AssertRedirect(guestPlayer, "/Login");

            var register = new Dictionary<string, string>
            {
                ["Email"] = playerEmail,
                ["Password"] = password,
                ["ConfirmPassword"] = "incorrect-confirmation",
                ["Role"] = AppRoles.Admin,
                ["Roles"] = AppRoles.Admin
            };
            using var mismatch = await PostAsync(player, "/Register", "/Register", register);
            Assert.Equal(HttpStatusCode.OK, mismatch.StatusCode);
            Assert.Contains("The passwords must match.", await mismatch.Content.ReadAsStringAsync());
            Assert.False(await db.Users.AnyAsync(account => account.Email == playerEmail));

            using var unverified = await player.PostAsync("/Register", new FormUrlEncodedContent(register));
            Assert.Equal(HttpStatusCode.BadRequest, unverified.StatusCode);

            register["ConfirmPassword"] = password;
            using var registered = await PostAsync(player, "/Register", "/Register", register);
            AssertRedirect(registered, "/Investigator");
            var assignedRoles = await (from account in db.Users
                                       join membership in db.UserRoles on account.Id equals membership.UserId
                                       join role in db.Roles on membership.RoleId equals role.Id
                                       where account.Email == playerEmail
                                       select role.Name).ToArrayAsync();
            Assert.Equal([AppRoles.User], assignedRoles);

            using var duplicate = await PostAsync(guest, "/Register", "/Register", register);
            Assert.Equal(HttpStatusCode.OK, duplicate.StatusCode);
            Assert.Contains("An account already exists", await duplicate.Content.ReadAsStringAsync());
            using var denied = await player.GetAsync("/Admin");
            AssertRedirect(denied, "/AccessDenied");
            using var forbiddenPage = await player.GetAsync(denied.Headers.Location);
            Assert.Equal(HttpStatusCode.Forbidden, forbiddenPage.StatusCode);
            using var deniedPost = await PostAsync(player, "/Investigator", "/Admin/CheckAccess", []);
            AssertRedirect(deniedPost, "/AccessDenied");

            using var missingLogoutToken = await player.PostAsync("/Logout", null);
            Assert.Equal(HttpStatusCode.BadRequest, missingLogoutToken.StatusCode);
            using var stillSignedIn = await player.GetAsync("/Investigator");
            Assert.Equal(HttpStatusCode.OK, stillSignedIn.StatusCode);
            using var loggedOut = await PostAsync(player, "/Investigator", "/Logout", []);
            AssertRedirect(loggedOut, "/");
            using var privateAfterLogout = await player.GetAsync("/Investigator");
            AssertRedirect(privateAfterLogout, "/Login");

            await AssertWrongPortal(player, "/Admin/Login", playerEmail, password);
            await AssertWrongPortal(admin, "/Login", adminEmail, password);

            var playerCredentials = Credentials(playerEmail, password);
            playerCredentials["ReturnUrl"] = "https://external.invalid/";
            using var playerLogin = await PostAsync(player, "/Login", "/Login", playerCredentials);
            AssertRedirect(playerLogin, "/Investigator/Opening");
            using var adminLogin = await PostAsync(admin, "/Admin/Login", "/Admin/Login", Credentials(adminEmail, password));
            AssertRedirect(adminLogin, "/Admin");
            using var adminPage = await admin.GetAsync("/Admin");
            Assert.Equal(HttpStatusCode.OK, adminPage.StatusCode);
            using var forbiddenPlayerPage = await admin.GetAsync("/Investigator");
            AssertRedirect(forbiddenPlayerPage, "/AccessDenied");

            using var adminPostWithoutToken = await admin.PostAsync("/Admin/CheckAccess", null);
            Assert.Equal(HttpStatusCode.BadRequest, adminPostWithoutToken.StatusCode);
            using var adminPost = await PostAsync(admin, "/Admin", "/Admin/CheckAccess", []);
            AssertRedirect(adminPost, "/Admin");
            using var adminLogout = await PostAsync(admin, "/Admin", "/Logout", []);
            AssertRedirect(adminLogout, "/");
        }
        finally
        {
            await db.Users.Where(account => account.Email == adminEmail || account.Email == playerEmail)
                .ExecuteDeleteAsync();
        }
    }

    private static Dictionary<string, string> Credentials(string email, string password) => new()
    {
        ["Email"] = email,
        ["Password"] = password
    };

    private static async Task AssertWrongPortal(HttpClient client, string path, string email, string password)
    {
        using var response = await PostAsync(client, path, path, Credentials(email, password));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Sign-in failed.", await response.Content.ReadAsStringAsync());
        if (response.Headers.TryGetValues("Set-Cookie", out var cookies))
        {
            Assert.DoesNotContain(cookies, cookie => cookie.StartsWith("Obscura.Identity=", StringComparison.Ordinal));
        }
    }

    private static HttpClient NewClient(AccountFactory factory) =>
        factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    private static async Task<HttpResponseMessage> PostAsync(HttpClient client, string formPath, string postPath,
        Dictionary<string, string> fields)
    {
        var html = await client.GetStringAsync(formPath);
        var token = Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.True(token.Success);
        fields["__RequestVerificationToken"] = WebUtility.HtmlDecode(token.Groups[1].Value);
        using var content = new FormUrlEncodedContent(fields);
        return await client.PostAsync(postPath, content);
    }

    private static void AssertRedirect(HttpResponseMessage response, string path)
    {
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var location = response.Headers.Location;
        Assert.NotNull(location);
        Assert.Equal(path, location.IsAbsoluteUri ? location.AbsolutePath : location.OriginalString.Split('?')[0]);
    }

    private static string GetScratchConnection()
    {
        var connection = new NpgsqlConnectionStringBuilder(Environment.GetEnvironmentVariable("OBSCURA_AUTH_TEST_CONNECTION"));
        if (connection.Host is not ("localhost" or "127.0.0.1" or "::1") ||
            connection.Database is not string name ||
            !Regex.IsMatch(name, @"\Aobscura_test_stage0[24]_[a-z0-9_]+\z"))
        {
            throw new InvalidOperationException("Use a local OBSCURA scratch database for account tests.");
        }

        return connection.ConnectionString;
    }

    private sealed class AccountFactory(string connection) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder) =>
            builder.ConfigureAppConfiguration((_, config) =>
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:Obscura"] = connection
                }));
    }

    public sealed class LocalAccountFactAttribute : FactAttribute
    {
        public LocalAccountFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("OBSCURA_AUTH_TEST_CONNECTION")))
            {
                Skip = "Set OBSCURA_AUTH_TEST_CONNECTION to opt in to the PostgreSQL account test.";
            }
        }
    }
}
