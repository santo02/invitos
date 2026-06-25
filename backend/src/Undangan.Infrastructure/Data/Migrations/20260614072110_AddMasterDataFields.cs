using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Undangan.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMasterDataFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Templates",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PricingType",
                table: "Templates",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ViewCount",
                table: "Templates",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "IconName",
                table: "EventTypes",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Templates");

            migrationBuilder.DropColumn(
                name: "PricingType",
                table: "Templates");

            migrationBuilder.DropColumn(
                name: "ViewCount",
                table: "Templates");

            migrationBuilder.DropColumn(
                name: "IconName",
                table: "EventTypes");
        }
    }
}
