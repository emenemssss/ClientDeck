using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ClientDeck.Core.Services;

public static class IdentitySeeder
{
    public static async Task SeedDevelopmentAsync(
        ApplicationDbContext context,
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager)
    {
        await context.Database.EnsureCreatedAsync();
        await context.Database.MigrateAsync();

        string[] roles = ["Admin", "Client"];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Could not create role '{role}'. {FormatErrors(roleResult.Errors)}");
                }
            }
        }

        await EnsureUserAsync(
            userManager,
            "admin@clientdeck.local",
            "Admin",
            "Admin123!");

        await EnsureUserAsync(
            userManager,
            "client@clientdeck.local",
            "Client",
            "Client123!");
    }

    private static async Task EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string role,
        string password)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not create user '{email}'. {FormatErrors(createResult.Errors)}");
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            var roleResult = await userManager.AddToRoleAsync(user, role);
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not add '{email}' to role '{role}'. {FormatErrors(roleResult.Errors)}");
            }
        }
    }

    private static string FormatErrors(IEnumerable<IdentityError> errors)
    {
        return string.Join(" ", errors.Select(error => error.Description));
    }
}
