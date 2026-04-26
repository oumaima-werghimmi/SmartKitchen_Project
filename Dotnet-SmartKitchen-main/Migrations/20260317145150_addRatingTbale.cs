using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CuisineApp.Migrations
{
    /// <inheritdoc />
    public partial class addRatingTbale : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ingrediant_Recipes_RecipeId",
                table: "Ingrediant");

            migrationBuilder.DropForeignKey(
                name: "FK_Ingrediant_Stock_IngrediantID",
                table: "Ingrediant");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Stock",
                table: "Stock");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Ingrediant",
                table: "Ingrediant");

            migrationBuilder.RenameTable(
                name: "Stock",
                newName: "Stocks");

            migrationBuilder.RenameTable(
                name: "Ingrediant",
                newName: "Ingrediants");

            migrationBuilder.RenameIndex(
                name: "IX_Ingrediant_RecipeId",
                table: "Ingrediants",
                newName: "IX_Ingrediants_RecipeId");

            migrationBuilder.RenameIndex(
                name: "IX_Ingrediant_IngrediantID",
                table: "Ingrediants",
                newName: "IX_Ingrediants_IngrediantID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Stocks",
                table: "Stocks",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Ingrediants",
                table: "Ingrediants",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Ratings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RecipeId = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ratings", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Ingrediants_Recipes_RecipeId",
                table: "Ingrediants",
                column: "RecipeId",
                principalTable: "Recipes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Ingrediants_Stocks_IngrediantID",
                table: "Ingrediants",
                column: "IngrediantID",
                principalTable: "Stocks",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ingrediants_Recipes_RecipeId",
                table: "Ingrediants");

            migrationBuilder.DropForeignKey(
                name: "FK_Ingrediants_Stocks_IngrediantID",
                table: "Ingrediants");

            migrationBuilder.DropTable(
                name: "Ratings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Stocks",
                table: "Stocks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Ingrediants",
                table: "Ingrediants");

            migrationBuilder.RenameTable(
                name: "Stocks",
                newName: "Stock");

            migrationBuilder.RenameTable(
                name: "Ingrediants",
                newName: "Ingrediant");

            migrationBuilder.RenameIndex(
                name: "IX_Ingrediants_RecipeId",
                table: "Ingrediant",
                newName: "IX_Ingrediant_RecipeId");

            migrationBuilder.RenameIndex(
                name: "IX_Ingrediants_IngrediantID",
                table: "Ingrediant",
                newName: "IX_Ingrediant_IngrediantID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Stock",
                table: "Stock",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Ingrediant",
                table: "Ingrediant",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Ingrediant_Recipes_RecipeId",
                table: "Ingrediant",
                column: "RecipeId",
                principalTable: "Recipes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Ingrediant_Stock_IngrediantID",
                table: "Ingrediant",
                column: "IngrediantID",
                principalTable: "Stock",
                principalColumn: "Id");
        }
    }
}
