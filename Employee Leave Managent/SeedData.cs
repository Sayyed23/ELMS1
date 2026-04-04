using Employee_Leave_Managent.Data.Migrations;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Employee_Leave_Managent
{
    public static class SeedData
    {
        public static async Task Seed(UserManager<Employee> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            await SeedRoles(roleManager);
            await SeedUsers(userManager);
        }

        private static async Task SeedUsers(UserManager<Employee> userManager)
        {
            var adminUser = await userManager.FindByNameAsync("admin@localhost.com");
            if (adminUser == null)
            {
                var user = new Employee
                {
                    UserName = "admin@localhost.com",
                    Email = "admin@localhost.com",
                    Firstname = "System",
                    Lastname = "Admin",
                    DateOfBirth = new DateTime(1990, 1, 1),
                    DateJoined = DateTime.Now
                };
                var result = await userManager.CreateAsync(user, "P@ssword1234!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Administrator");
                }
            }
        }

        private static async Task SeedRoles(RoleManager<IdentityRole> roleManager)
        {
            if (!await roleManager.RoleExistsAsync("Administrator"))
            {
                var role = new IdentityRole
                {
                    Name = "Administrator"
                };
                await roleManager.CreateAsync(role);
            }

            if (!await roleManager.RoleExistsAsync("Employee"))
            {
                var role = new IdentityRole
                {
                    Name = "Employee"
                };
                await roleManager.CreateAsync(role);
            }
        }
    }
}
