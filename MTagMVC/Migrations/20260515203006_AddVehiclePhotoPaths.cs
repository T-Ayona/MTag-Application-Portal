using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MTagMVC.Migrations
{
    /// <inheritdoc />
    public partial class AddVehiclePhotoPaths : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ChassisPhotoPath",
                table: "Vehicles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EnginePhotoPath",
                table: "Vehicles",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChassisPhotoPath",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "EnginePhotoPath",
                table: "Vehicles");
        }
    }
}
