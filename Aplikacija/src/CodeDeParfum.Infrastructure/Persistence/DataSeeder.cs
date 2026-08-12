using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using CodeDeParfum.Infrastructure.Identity;

namespace CodeDeParfum.Infrastructure.Persistence;

public static class DataSeeder
{
    public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        string[] roles = { "Admin", "Moderator", "User" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var adminEmail = "admin@test.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                DisplayName = "Administrator"
            };
            await userManager.CreateAsync(adminUser, "Admin123!");
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }

        var modEmail = "moderator@test.com";
        var modUser = await userManager.FindByEmailAsync(modEmail);
        if (modUser == null)
        {
            modUser = new ApplicationUser
            {
                UserName = modEmail,
                Email = modEmail,
                DisplayName = "Moderator"
            };
            await userManager.CreateAsync(modUser, "Mod123!");
            await userManager.AddToRoleAsync(modUser, "Moderator");
        }
    }
}
