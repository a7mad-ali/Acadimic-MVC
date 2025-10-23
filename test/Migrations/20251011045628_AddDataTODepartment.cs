using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace test.Migrations
{
    /// <inheritdoc />
    public partial class AddDataTODepartment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "DepId", "DepName", "capacity" },
                values: new object[,]
                {
                    { 100, ".net", 40 },
                    { 200, ".Open Source", 30 },
                    { 300, "Cyber Security", 20 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "DepId",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "DepId",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "DepId",
                keyValue: 300);
        }
    }
}
