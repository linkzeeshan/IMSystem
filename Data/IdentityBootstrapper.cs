using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IMSystem.Web.Data;

public static class IdentityBootstrapper
{
    private const string AdministratorRole = "Admin";

    public static async Task EnsureInitialAdminAsync(IServiceProvider services, IConfiguration configuration)
    {
        await using var scope = services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        if (!await roleManager.RoleExistsAsync(AdministratorRole))
        {
            var roleResult = await roleManager.CreateAsync(new IdentityRole(AdministratorRole));
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not create the initial administrator role: {FormatErrors(roleResult)}");
            }
        }

        if (await userManager.Users.AnyAsync())
        {
            return;
        }

        var userName = configuration["BootstrapAdmin:UserName"]?.Trim();
        var email = configuration["BootstrapAdmin:Email"]?.Trim();
        var password = configuration["BootstrapAdmin:Password"];
        if (string.IsNullOrWhiteSpace(userName) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "The Identity database has no users. Set BootstrapAdmin:UserName, BootstrapAdmin:Email, and BootstrapAdmin:Password in a secret store to provision the first administrator.");
        }

        var administrator = new IdentityUser
        {
            UserName = userName,
            Email = email,
            LockoutEnabled = true
        };
        var createResult = await userManager.CreateAsync(administrator, password);
        if (!createResult.Succeeded)
        {
            throw new InvalidOperationException(
                $"Could not provision the initial administrator: {FormatErrors(createResult)}");
        }

        var roleAssignment = await userManager.AddToRoleAsync(administrator, AdministratorRole);
        if (!roleAssignment.Succeeded)
        {
            var deleteResult = await userManager.DeleteAsync(administrator);
            if (!deleteResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not assign the initial administrator role: {FormatErrors(roleAssignment)}. Cleanup also failed: {FormatErrors(deleteResult)}");
            }

            throw new InvalidOperationException(
                $"Could not assign the initial administrator role: {FormatErrors(roleAssignment)}");
        }
    }

    private static string FormatErrors(IdentityResult result) =>
        string.Join("; ", result.Errors.Select(error => $"{error.Code}: {error.Description}"));
}
