using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace test.Migrations
{
    /// <inheritdoc />
    public partial class _00 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Departments_departmentDepId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_departmentDepId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "departmentDepId",
                table: "Students");

            migrationBuilder.CreateIndex(
                name: "IX_Students_DepId",
                table: "Students",
                column: "DepId");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Departments_DepId",
                table: "Students",
                column: "DepId",
                principalTable: "Departments",
                principalColumn: "DepId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Departments_DepId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_DepId",
                table: "Students");

            migrationBuilder.AddColumn<int>(
                name: "departmentDepId",
                table: "Students",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_departmentDepId",
                table: "Students",
                column: "departmentDepId");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Departments_departmentDepId",
                table: "Students",
                column: "departmentDepId",
                principalTable: "Departments",
                principalColumn: "DepId");
        }
    }
}
