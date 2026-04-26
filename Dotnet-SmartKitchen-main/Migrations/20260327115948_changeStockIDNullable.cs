using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CuisineApp.Migrations
{
    /// <inheritdoc />
    public partial class changeStockIDNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ingrediants_Stocks_StockId",
                table: "Ingrediants");

            migrationBuilder.AlterColumn<int>(
                name: "StockId",
                table: "Ingrediants",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Ingrediants_Stocks_StockId",
                table: "Ingrediants",
                column: "StockId",
                principalTable: "Stocks",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ingrediants_Stocks_StockId",
                table: "Ingrediants");

            migrationBuilder.AlterColumn<int>(
                name: "StockId",
                table: "Ingrediants",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Ingrediants_Stocks_StockId",
                table: "Ingrediants",
                column: "StockId",
                principalTable: "Stocks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
