using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace test.Migrations.AuthITIDb
{
    /// <inheritdoc />
    public partial class seedAuthDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "209cbb68-cd4d-458f-bf0a-2eefbb939c2d", null, "Admin", "ADMIN" },
                    { "32ff8479-fa13-4ff6-9399-4f873a56842d", null, "Student", "STUDENT" },
                    { "b86a8bff-8fcd-4046-ae45-6951c52450e5", null, "Instructor", "INSTRUCTOR" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "b5521dd2-e2db-4281-90af-c65d41454daf", 0, "9e3c6b76-4199-4ed5-a696-19435dc6ecdd", "admin@iti.gov", false, false, null, "ADMIN@ITI.GOV", "ADMIN@ITI.GOV", "AQAAAAIAAYagAAAAEGbJIdHoxWXOhyxc3mP3vURj1LkGChfeAAxY5vyodqXwewnNN125x15i0T3v5UAWAg==", null, false, "f9db2193-f18a-45b5-ab79-c3b2b7b24999", false, "admin@iti.gov" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "209cbb68-cd4d-458f-bf0a-2eefbb939c2d", "b5521dd2-e2db-4281-90af-c65d41454daf" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "32ff8479-fa13-4ff6-9399-4f873a56842d");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "b86a8bff-8fcd-4046-ae45-6951c52450e5");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "209cbb68-cd4d-458f-bf0a-2eefbb939c2d", "b5521dd2-e2db-4281-90af-c65d41454daf" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "209cbb68-cd4d-458f-bf0a-2eefbb939c2d");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "b5521dd2-e2db-4281-90af-c65d41454daf");
        }
    }
}
