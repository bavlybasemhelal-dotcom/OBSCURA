using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Obscura.Web.Data;
using Obscura.Web.Models;

namespace Obscura.Web.Services;

internal sealed class IdentitySetupException(string message) : Exception(message);

public sealed class IdentitySetup(ApplicationDbContext db, UserManager<ApplicationUser> users, IdentityRoleSeeder roles)
{
    public async Task ApplyAsync(string? email, string? password, bool resetPassword)
    {
        email = email?.Trim();
        if (string.IsNullOrWhiteSpace(email) || email.Length > 256 ||
            !new EmailAddressAttribute().IsValid(email) || string.IsNullOrEmpty(password) || password.Length > 128)
        {
            throw new IdentitySetupException("Supply a valid local Admin email and password through IdentitySetup configuration.");
        }

        await using var transaction = await db.Database.BeginTransactionAsync();
        // Serialize two local bootstrap commands against the same database.
        await db.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(405004)");
        await roles.EnsureRolesAsync();

        var existingAdmins = await users.GetUsersInRoleAsync(AppRoles.Admin);
        var account = await users.FindByEmailAsync(email);
        if (existingAdmins.Count > 0)
        {
            if (existingAdmins.Count != 1 || account?.Id != existingAdmins[0].Id)
            {
                throw new IdentitySetupException("The configured email must identify the database's sole existing Admin.");
            }

            var assignedRoles = await users.GetRolesAsync(account);
            if (assignedRoles.Count != 1 || !assignedRoles.Contains(AppRoles.Admin))
            {
                throw new IdentitySetupException("The existing Admin has conflicting role assignments.");
            }

            if (resetPassword)
            {
                var token = await users.GeneratePasswordResetTokenAsync(account);
                Ensure(await users.ResetPasswordAsync(account, token, password));
                Ensure(await users.ResetAccessFailedCountAsync(account));
                Ensure(await users.SetLockoutEndDateAsync(account, null));
            }
        }
        else
        {
            if (resetPassword || account is not null)
            {
                throw new IdentitySetupException("Setup will not promote an existing account. Use the original Admin email for recovery.");
            }

            account = new ApplicationUser { UserName = email, Email = email };
            Ensure(await users.CreateAsync(account, password));
            Ensure(await users.AddToRoleAsync(account, AppRoles.Admin));
        }

        await transaction.CommitAsync();
    }

    private static void Ensure(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            var codes = string.Join(", ", result.Errors.Select(error => error.Code));
            throw new IdentitySetupException($"Identity setup did not complete. Check the password policy and account configuration. Codes: {codes}.");
        }
    }
}
