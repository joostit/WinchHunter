using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WinchHunter.Server.Data.Migrations
{
    public partial class initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "7a60eb12-7ee9-42ca-aa02-463e97ff0a13", "2", "SiteManager", "SITEMANAGER" },
                    { "97394048-c1b4-4a63-ae39-e7cca6e189be", "3", "LoggedInUser", "LOGGEDINUSER" },
                    { "e3053ecf-55a9-41cf-9f32-5a4000a136b1", "1", "Admin", "ADMIN" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "a51786de-f662-42d8-a68b-d41bcb1db879", 0, "f46a41ae-1a92-4a89-84c4-b3bc430d8889", "admin@winchhunt.net", true, false, null, "ADMIN@WINCHHUNT.NET", "ADMIN@WINCHHUNT.NET", "AQAAAAEAACcQAAAAEAjGDsgwGelF4DYS8StEZfnj5BJxShBxoLp300eLroeq5hp7aQzcWrlFJ7QPHMqqsQ==", "", false, "6f531d7d-d753-416e-b75b-f170891dfbfe", false, "admin@winchhunt.net" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "e3053ecf-55a9-41cf-9f32-5a4000a136b1", "a51786de-f662-42d8-a68b-d41bcb1db879" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7a60eb12-7ee9-42ca-aa02-463e97ff0a13");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "97394048-c1b4-4a63-ae39-e7cca6e189be");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "e3053ecf-55a9-41cf-9f32-5a4000a136b1", "a51786de-f662-42d8-a68b-d41bcb1db879" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "e3053ecf-55a9-41cf-9f32-5a4000a136b1");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a51786de-f662-42d8-a68b-d41bcb1db879");
        }
    }
}
