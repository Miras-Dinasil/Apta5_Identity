using Apta5_Identity.Models;
using Microsoft.AspNetCore.Identity;

namespace Apta5_Identity.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            // Рөлдерді басқару қызметі
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            // Пайдаланушыларды басқару қызметі
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // 1. Рөлдерді құру
            string[] roleNames = { "Admin", "Student" };
            IdentityResult roleResult;

            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    // Рөлді дерекқорға қосу
                    roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 2. Әдепкі Admin пайдаланушысын құру (міндетті емес, бірақ тестілеу үшін керек)
            var adminEmail = "admin@example.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var newAdmin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "Admin",
                    LastName = "User",
                    EmailConfirmed = true
                };

                var createPowerUser = await userManager.CreateAsync(newAdmin, "Admin123!");
                if (createPowerUser.Succeeded)
                {
                    // Жаңа пайдаланушыға Admin рөлін беру
                    await userManager.AddToRoleAsync(newAdmin, "Admin");
                }
            }
        }
    }
}