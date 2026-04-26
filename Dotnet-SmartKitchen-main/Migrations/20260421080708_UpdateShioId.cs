using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CuisineApp.Migrations
{
    /// <inheritdoc />
    public partial class UpdateShioId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StockID",
                table: "Shops",
                newName: "ShopID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ShopID",
                table: "Shops",
                newName: "StockID");
        }
    }
}
