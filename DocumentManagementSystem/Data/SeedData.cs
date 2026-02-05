using DocumentManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace DocumentManagementSystem.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Create database if it doesn't exist
            context.Database.EnsureCreated();

            // Create roles
            string[] roles = { "Admin", "Finance", "Manager", "Reviewer", "Viewer" };
            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Create default admin user
            var adminEmail = "admin@docuflowpro.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FirstName = "System",
                    
                    PhoneNumber = "+1234567890"
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@1234");

                if (result.Succeeded)
                {
                    // Assign all roles to admin
                    await userManager.AddToRolesAsync(adminUser, roles);
                }
            }

            // Create a finance user for testing
            var financeEmail = "finance@docuflowpro.com";
            var financeUser = await userManager.FindByEmailAsync(financeEmail);

            if (financeUser == null)
            {
                financeUser = new ApplicationUser
                {
                    UserName = financeEmail,
                    Email = financeEmail,
                    EmailConfirmed = true,
                    FirstName = "Finance",
                   
                    PhoneNumber = "+1234567891"
                };

                var result = await userManager.CreateAsync(financeUser, "Finance@1234");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(financeUser, "Finance");
                }
            }

            // Create a regular user for testing
            var userEmail = "user@docuflowpro.com";
            var regularUser = await userManager.FindByEmailAsync(userEmail);

            if (regularUser == null)
            {
                regularUser = new ApplicationUser
                {
                    UserName = userEmail,
                    Email = userEmail,
                    EmailConfirmed = true,
                    FirstName = "Regular",
                   
                    PhoneNumber = "+1234567892"
                };

                var result = await userManager.CreateAsync(regularUser, "User@1234");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(regularUser, "Viewer");
                }
            }
        }
    }
}