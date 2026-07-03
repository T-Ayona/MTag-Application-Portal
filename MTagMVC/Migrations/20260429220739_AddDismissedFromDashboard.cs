using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MTagMVC.Migrations
{
    /// <inheritdoc />
    public partial class AddDismissedFromDashboard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDismissedFromDashboard",
                table: "Notifications",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDismissedFromDashboard",
                table: "Notifications");
        }
    }
}
