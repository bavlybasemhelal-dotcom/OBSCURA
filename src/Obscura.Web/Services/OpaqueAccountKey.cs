using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Obscura.Web.Services;

public static class OpaqueAccountKey
{
    // Derives a stable, non-PII, account-scoped key for browser-only localStorage progress.
    public static string FromPrincipal(ClaimsPrincipal? principal)
    {
        var userId = principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return string.Empty;
        }

        var hash = SHA256.HashData(Encoding.UTF8.GetBytes("obscura.progress.account:" + userId));
        return Convert.ToHexString(hash[..12]).ToLowerInvariant();
    }
}
