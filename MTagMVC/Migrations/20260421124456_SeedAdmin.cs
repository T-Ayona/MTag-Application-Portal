using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MTagMVC.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Admins",
                columns: new[] { "AdminName", "AdminEmail", "AdminPassword" },
                values: new object[] { "Admin", "admin@mtag.com", "admin123" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Admins",
                keyColumn: "AdminEmail",
                keyValue: "admin@mtag.com");
        }
    }
}
