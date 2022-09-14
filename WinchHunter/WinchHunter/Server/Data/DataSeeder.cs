using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WinchHunter.Server.Models;

namespace WinchHunter.Server.Data
{
    public class DataSeeder
    {

        private const string adminUserId = "a51786de-f662-42d8-a68b-d41bcb1db879";
        private const string adminRoleId = "e3053ecf-55a9-41cf-9f32-5a4000a136b1";
        private const string siteAdminRoleId = "7a60eb12-7ee9-42ca-aa02-463e97ff0a13";
        private const string loggedInUserRoleId = "97394048-c1b4-4a63-ae39-e7cca6e189be";

        public void Seed(ModelBuilder builder)
        {
            SeedRoles(builder);
            SeedUsers(builder);
            SeedUserRoles(builder);
        }


        private void SeedUsers(ModelBuilder builder)
        {

            ApplicationUser adminUser = new ApplicationUser()
            {
                Id = adminUserId,
                UserName = "admin@winchhunt.net",
                Email = "admin@winchhunt.net",
                NormalizedUserName = "ADMIN@WINCHHUNT.NET",
                NormalizedEmail = "ADMIN@WINCHHUNT.NET",
                LockoutEnabled = false,
                PhoneNumber = "",
                EmailConfirmed = true,
            };

            PasswordHasher<ApplicationUser> passwordHasher = new PasswordHasher<ApplicationUser>();
            adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "123Admin!");

            builder.Entity<ApplicationUser>().HasData(adminUser);
        }

        private void SeedRoles(ModelBuilder builder)
        {
            builder.Entity<IdentityRole>().HasData(
                new IdentityRole()
                {
                    Id = adminRoleId,
                    Name = "Admin",
                    ConcurrencyStamp = "1",
                    NormalizedName = "ADMIN",
                },
                new IdentityRole()
                {
                    Id = siteAdminRoleId,
                    Name = "SiteManager",
                    ConcurrencyStamp = "2",
                    NormalizedName = "SITEMANAGER"
                },
                new IdentityRole()
                {
                    Id = loggedInUserRoleId,
                    Name = "LoggedInUser",
                    ConcurrencyStamp = "3",
                    NormalizedName = "LOGGEDINUSER"
                }
            );
        }


        private void SeedUserRoles(ModelBuilder builder)
        {
            builder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string>()
                {
                    RoleId = adminRoleId,
                    UserId = adminUserId
                }
            );
        }


    }
}
