using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IMSystem.Web.Data;

public static class IdentityBootstrapper
{
    private const string AdministratorRole = "Admin";

    public static async Task EnsureInitialAdminAsync(IServiceProvider services, IConfiguration configuration)
    {
        await using var scope = services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

        var administratorRole = await roleManager.FindByNameAsync(AdministratorRole);
        if (administratorRole is null)
        {
            administratorRole = new ApplicationRole(AdministratorRole)
            {
                Description = "Full system access",
                IsActive = true
            };
            var roleResult = await roleManager.CreateAsync(administratorRole);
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

        var administrator = new ApplicationUser
        {
            UserName = userName,
            Email = email,
            LockoutEnabled = true,
            FullName = userName,
            Role = administratorRole.Id,
            IsActive = true,
            IsDeleted = false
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
