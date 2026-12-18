using Microsoft.AspNetCore.Identity;

namespace Obscura.Web.Services;

public static class AppRoles
{
    public const string Admin = "Admin";
    public const string User = "User";
}

public sealed class IdentityRoleSeeder(RoleManager<IdentityRole> roles)
{
    public async Task EnsureRolesAsync()
    {
        foreach (var name in new[] { AppRoles.Admin, AppRoles.User })
        {
            if (await roles.RoleExistsAsync(name))
            {
                continue;
            }

            var result = await roles.CreateAsync(new IdentityRole(name));
            if (!result.Succeeded && !await roles.RoleExistsAsync(name))
            {
                throw new InvalidOperationException($"Could not create Identity role '{name}'.");
            }
        }
    }
}
