using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;

namespace IMSystem.Web.Data;

public static class AdminProvisioningCommand
{
    private const string AdministratorRole = "Admin";

    public static async Task<int> RunAsync(IServiceProvider services, string connectionString)
    {
        if (Console.IsInputRedirected)
        {
            Console.Error.WriteLine("Run this command from an interactive terminal.");
            return 1;
        }

        var connection = new SqlConnectionStringBuilder(connectionString);
        var server = connection.DataSource.Split('\\', ',')[0].Trim();
        if (string.IsNullOrWhiteSpace(connection.InitialCatalog) ||
            !(server.Equals(".", StringComparison.OrdinalIgnoreCase) ||
              server.Equals("(local)", StringComparison.OrdinalIgnoreCase) ||
              server.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
              server.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase) ||
              server.Equals("::1", StringComparison.OrdinalIgnoreCase) ||
              server.Equals(Environment.MachineName, StringComparison.OrdinalIgnoreCase)))
        {
            Console.Error.WriteLine("This provisioning command is restricted to a local SQL Server database.");
            return 1;
        }

        Console.WriteLine($"Target database: {connection.DataSource}/{connection.InitialCatalog}");
        Console.Write("Type CREATE to add an administrator: ");
        if (!string.Equals(Console.ReadLine(), "CREATE", StringComparison.Ordinal))
        {
            Console.WriteLine("Administrator creation cancelled.");
            return 1;
        }

        Console.Write("New administrator username: ");
        var userName = Console.ReadLine()?.Trim();
        Console.Write("New administrator email: ");
        var email = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(userName) ||
            string.IsNullOrWhiteSpace(email) ||
            !new EmailAddressAttribute().IsValid(email))
        {
            Console.Error.WriteLine("Enter a username and a valid email address.");
            return 1;
        }

        var password = ReadHidden("New password: ");
        var confirmation = ReadHidden("Confirm password: ");
        if (!string.Equals(password, confirmation, StringComparison.Ordinal))
        {
            Console.Error.WriteLine("The passwords did not match.");
            return 1;
        }

        await using var scope = services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

        if (await userManager.FindByNameAsync(userName) is not null ||
            await userManager.FindByEmailAsync(email) is not null)
        {
            Console.Error.WriteLine("That username or email is already in use.");
            return 1;
        }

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
                Console.Error.WriteLine(
                    $"Could not create the administrator role: {FormatErrors(roleResult)}");
                return 1;
            }
        }

        if (!administratorRole.IsActive)
        {
            Console.Error.WriteLine("The existing administrator role is inactive.");
            return 1;
        }

        var user = new ApplicationUser
        {
            UserName = userName,
            Email = email,
            FullName = userName,
            Role = administratorRole.Id,
            IsActive = true,
            IsDeleted = false,
            LockoutEnabled = true
        };
        var createResult = await userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            Console.Error.WriteLine($"Could not create the administrator: {FormatErrors(createResult)}");
            return 1;
        }

        var roleAssignment = await userManager.AddToRoleAsync(user, AdministratorRole);
        if (!roleAssignment.Succeeded)
        {
            var deleteResult = await userManager.DeleteAsync(user);
            var cleanupMessage = deleteResult.Succeeded
                ? string.Empty
                : $" Cleanup also failed: {FormatErrors(deleteResult)}";
            Console.Error.WriteLine(
                $"Could not assign the administrator role: {FormatErrors(roleAssignment)}.{cleanupMessage}");
            return 1;
        }

        Console.WriteLine($"Created administrator '{user.UserName}' ({user.Email}).");
        return 0;
    }

    private static string ReadHidden(string prompt)
    {
        Console.Write(prompt);
        var value = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return value.ToString();
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (value.Length > 0)
                {
                    value.Length--;
                }

                continue;
            }

            if (!char.IsControl(key.KeyChar))
            {
                value.Append(key.KeyChar);
            }
        }
    }

    private static string FormatErrors(IdentityResult result) =>
        string.Join("; ", result.Errors.Select(error => $"{error.Code}: {error.Description}"));
}
