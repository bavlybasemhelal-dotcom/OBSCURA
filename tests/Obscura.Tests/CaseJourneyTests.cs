using System.Security.Claims;
using Obscura.Web.Services;
using Xunit;

namespace Obscura.Tests;

public sealed class CaseJourneyTests
{
    [Fact]
    public void OpaqueAccountKeyIsDeterministicScopedAndNonPii()
    {
        var userA = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, "user-id-alpha-123"),
            new Claim(ClaimTypes.Email, "alpha@example.invalid")
        ], "Identity.Application"));

        var userB = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, "user-id-beta-456"),
            new Claim(ClaimTypes.Email, "beta@example.invalid")
        ], "Identity.Application"));

        var keyA1 = OpaqueAccountKey.FromPrincipal(userA);
        var keyA2 = OpaqueAccountKey.FromPrincipal(userA);
        var keyB = OpaqueAccountKey.FromPrincipal(userB);

        Assert.Equal(24, keyA1.Length);
        Assert.Equal(keyA1, keyA2);
        Assert.NotEqual(keyA1, keyB);
        Assert.DoesNotContain("alpha", keyA1, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("123", keyA1, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(string.Empty, OpaqueAccountKey.FromPrincipal(null));
    }
}
