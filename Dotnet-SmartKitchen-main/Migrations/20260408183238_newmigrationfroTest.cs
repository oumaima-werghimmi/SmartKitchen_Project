using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CuisineApp.Migrations
{
    /// <inheritdoc />
    public partial class newmigrationfroTest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockIngredient_Ingrediants_IngrediantID",
                table: "StockIngredient");

            migrationBuilder.DropForeignKey(
                name: "FK_StockIngredient_Stocks_StockID",
                table: "StockIngredient");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StockIngredient",
                table: "StockIngredient");

            migrationBuilder.RenameTable(
                name: "StockIngredient",
                newName: "StockIngredients");

            migrationBuilder.RenameIndex(
                name: "IX_StockIngredient_StockID",
                table: "StockIngredients",
                newName: "IX_StockIngredients_StockID");

            migrationBuilder.RenameIndex(
                name: "IX_StockIngredient_IngrediantID",
                table: "StockIngredients",
                newName: "IX_StockIngredients_IngrediantID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StockIngredients",
                table: "StockIngredients",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StockIngredients_Ingrediants_IngrediantID",
                table: "StockIngredients",
                column: "IngrediantID",
                principalTable: "Ingrediants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StockIngredients_Stocks_StockID",
                table: "StockIngredients",
                column: "StockID",
                principalTable: "Stocks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockIngredients_Ingrediants_IngrediantID",
                table: "StockIngredients");

            migrationBuilder.DropForeignKey(
                name: "FK_StockIngredients_Stocks_StockID",
                table: "StockIngredients");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StockIngredients",
                table: "StockIngredients");

            migrationBuilder.RenameTable(
                name: "StockIngredients",
                newName: "StockIngredient");

            migrationBuilder.RenameIndex(
                name: "IX_StockIngredients_StockID",
                table: "StockIngredient",
                newName: "IX_StockIngredient_StockID");

            migrationBuilder.RenameIndex(
                name: "IX_StockIngredients_IngrediantID",
                table: "StockIngredient",
                newName: "IX_StockIngredient_IngrediantID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StockIngredient",
                table: "StockIngredient",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StockIngredient_Ingrediants_IngrediantID",
                table: "StockIngredient",
                column: "IngrediantID",
                principalTable: "Ingrediants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StockIngredient_Stocks_StockID",
                table: "StockIngredient",
                column: "StockID",
                principalTable: "Stocks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
