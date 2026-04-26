using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CuisineApp.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecipeIngrediant_Ingrediants_IngrediantId",
                table: "RecipeIngrediant");

            migrationBuilder.DropForeignKey(
                name: "FK_RecipeIngrediant_Recipes_RecipeId",
                table: "RecipeIngrediant");

            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_User_UsersId",
                table: "Recipes");

            migrationBuilder.DropForeignKey(
                name: "FK_Stocks_Ingrediants_IngrediantId",
                table: "Stocks");

            migrationBuilder.DropIndex(
                name: "IX_Stocks_IngrediantId",
                table: "Stocks");

            migrationBuilder.DropIndex(
                name: "IX_Stocks_UserID",
                table: "Stocks");

            migrationBuilder.DropIndex(
                name: "IX_Recipes_UsersId",
                table: "Recipes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RecipeIngrediant",
                table: "RecipeIngrediant");

            migrationBuilder.DropColumn(
                name: "IngrID",
                table: "Stocks");

            migrationBuilder.DropColumn(
                name: "IngrediantId",
                table: "Stocks");

            migrationBuilder.DropColumn(
                name: "UsersId",
                table: "Recipes");

            migrationBuilder.RenameTable(
                name: "RecipeIngrediant",
                newName: "RecipeIngrediants");

            migrationBuilder.RenameColumn(
                name: "isActive",
                table: "User",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "createdAt",
                table: "User",
                newName: "CreatedAt");

            migrationBuilder.RenameIndex(
                name: "IX_RecipeIngrediant_RecipeId",
                table: "RecipeIngrediants",
                newName: "IX_RecipeIngrediants_RecipeId");

            migrationBuilder.RenameIndex(
                name: "IX_RecipeIngrediant_IngrediantId",
                table: "RecipeIngrediants",
                newName: "IX_RecipeIngrediants_IngrediantId");

            migrationBuilder.AddColumn<int>(
                name: "StockId",
                table: "Ingrediants",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_RecipeIngrediants",
                table: "RecipeIngrediants",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Stocks_UserID",
                table: "Stocks",
                column: "UserID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ingrediants_StockId",
                table: "Ingrediants",
                column: "StockId");

            migrationBuilder.AddForeignKey(
                name: "FK_Ingrediants_Stocks_StockId",
                table: "Ingrediants",
                column: "StockId",
                principalTable: "Stocks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeIngrediants_Ingrediants_IngrediantId",
                table: "RecipeIngrediants",
                column: "IngrediantId",
                principalTable: "Ingrediants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeIngrediants_Recipes_RecipeId",
                table: "RecipeIngrediants",
                column: "RecipeId",
                principalTable: "Recipes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ingrediants_Stocks_StockId",
                table: "Ingrediants");

            migrationBuilder.DropForeignKey(
                name: "FK_RecipeIngrediants_Ingrediants_IngrediantId",
                table: "RecipeIngrediants");

            migrationBuilder.DropForeignKey(
                name: "FK_RecipeIngrediants_Recipes_RecipeId",
                table: "RecipeIngrediants");

            migrationBuilder.DropIndex(
                name: "IX_Stocks_UserID",
                table: "Stocks");

            migrationBuilder.DropIndex(
                name: "IX_Ingrediants_StockId",
                table: "Ingrediants");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RecipeIngrediants",
                table: "RecipeIngrediants");

            migrationBuilder.DropColumn(
                name: "StockId",
                table: "Ingrediants");

            migrationBuilder.RenameTable(
                name: "RecipeIngrediants",
                newName: "RecipeIngrediant");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "User",
                newName: "isActive");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "User",
                newName: "createdAt");

            migrationBuilder.RenameIndex(
                name: "IX_RecipeIngrediants_RecipeId",
                table: "RecipeIngrediant",
                newName: "IX_RecipeIngrediant_RecipeId");

            migrationBuilder.RenameIndex(
                name: "IX_RecipeIngrediants_IngrediantId",
                table: "RecipeIngrediant",
                newName: "IX_RecipeIngrediant_IngrediantId");

            migrationBuilder.AddColumn<int>(
                name: "IngrID",
                table: "Stocks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IngrediantId",
                table: "Stocks",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UsersId",
                table: "Recipes",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_RecipeIngrediant",
                table: "RecipeIngrediant",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Stocks_IngrediantId",
                table: "Stocks",
                column: "IngrediantId");

            migrationBuilder.CreateIndex(
                name: "IX_Stocks_UserID",
                table: "Stocks",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_UsersId",
                table: "Recipes",
                column: "UsersId");

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeIngrediant_Ingrediants_IngrediantId",
                table: "RecipeIngrediant",
                column: "IngrediantId",
                principalTable: "Ingrediants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeIngrediant_Recipes_RecipeId",
                table: "RecipeIngrediant",
                column: "RecipeId",
                principalTable: "Recipes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_User_UsersId",
                table: "Recipes",
                column: "UsersId",
                principalTable: "User",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Stocks_Ingrediants_IngrediantId",
                table: "Stocks",
                column: "IngrediantId",
                principalTable: "Ingrediants",
                principalColumn: "Id");
        }
    }
}
