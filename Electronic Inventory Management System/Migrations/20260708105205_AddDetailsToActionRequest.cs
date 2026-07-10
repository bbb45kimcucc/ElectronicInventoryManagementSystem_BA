using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Electronic_Inventory_Management_System.Migrations
{
    /// <inheritdoc />
    public partial class AddDetailsToActionRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedByEmail",
                table: "ActionRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "ActionRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DetailedMessage",
                table: "ActionRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SenderName",
                table: "ActionRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "ActionRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedByEmail",
                table: "ActionRequests");

            migrationBuilder.DropColumn(
                name: "Department",
                table: "ActionRequests");

            migrationBuilder.DropColumn(
                name: "DetailedMessage",
                table: "ActionRequests");

            migrationBuilder.DropColumn(
                name: "SenderName",
                table: "ActionRequests");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "ActionRequests");
        }
    }
}
