using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CuisineApp.Migrations
{
    /// <inheritdoc />
    public partial class chanageRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ingrediants_Recipes_RecipeId",
                table: "Ingrediants");

            migrationBuilder.RenameColumn(
                name: "RecipeId",
                table: "Ingrediants",
                newName: "IngrID");

            migrationBuilder.RenameIndex(
                name: "IX_Ingrediants_RecipeId",
                table: "Ingrediants",
                newName: "IX_Ingrediants_IngrID");

            migrationBuilder.AddColumn<int>(
                name: "IngrIDId",
                table: "Recipes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StockId",
                table: "Ingrediants",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_IngrIDId",
                table: "Recipes",
                column: "IngrIDId");

            migrationBuilder.CreateIndex(
                name: "IX_Ingrediants_StockId",
                table: "Ingrediants",
                column: "StockId");

            migrationBuilder.AddForeignKey(
                name: "FK_Ingrediants_Recipes_IngrID",
                table: "Ingrediants",
                column: "IngrID",
                principalTable: "Recipes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Ingrediants_Stocks_StockId",
                table: "Ingrediants",
                column: "StockId",
                principalTable: "Stocks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_Ingrediants_IngrIDId",
                table: "Recipes",
                column: "IngrIDId",
                principalTable: "Ingrediants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ingrediants_Recipes_IngrID",
                table: "Ingrediants");

            migrationBuilder.DropForeignKey(
                name: "FK_Ingrediants_Stocks_StockId",
                table: "Ingrediants");

            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_Ingrediants_IngrIDId",
                table: "Recipes");

            migrationBuilder.DropIndex(
                name: "IX_Recipes_IngrIDId",
                table: "Recipes");

            migrationBuilder.DropIndex(
                name: "IX_Ingrediants_StockId",
                table: "Ingrediants");

            migrationBuilder.DropColumn(
                name: "IngrIDId",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "StockId",
                table: "Ingrediants");

            migrationBuilder.RenameColumn(
                name: "IngrID",
                table: "Ingrediants",
                newName: "RecipeId");

            migrationBuilder.RenameIndex(
                name: "IX_Ingrediants_IngrID",
                table: "Ingrediants",
                newName: "IX_Ingrediants_RecipeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Ingrediants_Recipes_RecipeId",
                table: "Ingrediants",
                column: "RecipeId",
                principalTable: "Recipes",
                principalColumn: "Id");
        }
    }
}
