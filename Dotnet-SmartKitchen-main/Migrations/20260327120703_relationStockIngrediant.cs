using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CuisineApp.Migrations
{
    /// <inheritdoc />
    public partial class relationStockIngrediant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ingrediants_Stocks_StockId",
                table: "Ingrediants");

            migrationBuilder.DropIndex(
                name: "IX_Ingrediants_StockId",
                table: "Ingrediants");

            migrationBuilder.DropColumn(
                name: "StockId",
                table: "Ingrediants");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Stocks",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "Stocks",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "ExpirationDate",
                table: "Stocks",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AddColumn<int>(
                name: "IngrediantID",
                table: "Stocks",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "IngrediantStock",
                columns: table => new
                {
                    IngrediantId = table.Column<int>(type: "int", nullable: false),
                    StocksId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IngrediantStock", x => new { x.IngrediantId, x.StocksId });
                    table.ForeignKey(
                        name: "FK_IngrediantStock_Ingrediants_IngrediantId",
                        column: x => x.IngrediantId,
                        principalTable: "Ingrediants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IngrediantStock_Stocks_StocksId",
                        column: x => x.StocksId,
                        principalTable: "Stocks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IngrediantStock_StocksId",
                table: "IngrediantStock",
                column: "StocksId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IngrediantStock");

            migrationBuilder.DropColumn(
                name: "IngrediantID",
                table: "Stocks");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Stocks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "Stocks",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "ExpirationDate",
                table: "Stocks",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StockId",
                table: "Ingrediants",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ingrediants_StockId",
                table: "Ingrediants",
                column: "StockId");

            migrationBuilder.AddForeignKey(
                name: "FK_Ingrediants_Stocks_StockId",
                table: "Ingrediants",
                column: "StockId",
                principalTable: "Stocks",
                principalColumn: "Id");
        }
    }
}
