using Microsoft.AspNetCore.Identity;
using Zenith.Models;

namespace Zenith.Services
{
    public class DatabaseInitializer
    {
        //The below method will be used to seed default users and roles into the database
        //seed means to populate initial data
        //Async because we want to avoid blocking the main thread while we are doing database operations
        public static async Task SeedDataAsync(UserManager<ApplicationUser>? userManager,
            RoleManager<IdentityRole>? roleManager)
        {
            if (userManager == null || roleManager == null)
            {
                Console.WriteLine("userManager or roleManager is null => exit");
                return;
            }

            // check if we have the admin role or not
            //meaning if the role "admin" exists in the database
            var exists = await roleManager.RoleExistsAsync("admin");
            if (!exists)
            {
                Console.WriteLine("Admin role is not defined and will be created");
                await roleManager.CreateAsync(new IdentityRole("admin"));
            }

            // check if we have the client role or not (in the database)
            exists = await roleManager.RoleExistsAsync("punter");
            if (!exists)
            {
                Console.WriteLine("Punter role is not defined and will be created");
                await roleManager.CreateAsync(new IdentityRole("punter"));
            }


            // check if we have at least one admin user or not
            var adminUsers = await userManager.GetUsersInRoleAsync("admin");
            if (adminUsers.Any())
            {
                // Admin user already exists => exit
                Console.WriteLine("Admin user already exists => exit");
                return;
            }


            // create the admin user
            var user = new ApplicationUser()
            {
                FirstName = "Admin",
                Surname = "Admin",
                UserName = "admin@admin.com", // UserName will be used to authenticate the user
                Email = "admin@admin.com",
                DateCreated = DateTime.UtcNow,
            };

            string initialPassword = "admin123";


            var result = await userManager.CreateAsync(user, initialPassword);
            if (result.Succeeded)
            {
                // set the user role
                await userManager.AddToRoleAsync(user, "admin");
                Console.WriteLine("Admin user created successfully! Please update the initial password!");
                Console.WriteLine("Email: " + user.Email);
                Console.WriteLine("Initial password: " + initialPassword);
            }

            //Create 5 initial punters or regular customers


        }

    }
}
