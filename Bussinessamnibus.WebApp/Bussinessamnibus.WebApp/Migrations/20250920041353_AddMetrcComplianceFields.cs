using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bussinessamnibus.WebApp.Migrations
{
    /// <inheritdoc />
    public partial class AddMetrcComplianceFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MetrcSaleId",
                table: "Transactions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MetrcPackageTag",
                table: "Items",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MetrcSaleId",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "MetrcPackageTag",
                table: "Items");
        }
    }
}
