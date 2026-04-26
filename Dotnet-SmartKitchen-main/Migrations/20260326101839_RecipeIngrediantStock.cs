using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CuisineApp.Migrations
{
    /// <inheritdoc />
    public partial class RecipeIngrediantStock : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ingrediants_Recipes_IngrID",
                table: "Ingrediants");

            migrationBuilder.DropForeignKey(
                name: "FK_Ingrediants_Stocks_IngrediantID",
                table: "Ingrediants");

            migrationBuilder.DropForeignKey(
                name: "FK_Ingrediants_Stocks_StockId",
                table: "Ingrediants");

            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_Ingrediants_IngrIDId",
                table: "Recipes");

            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_User_UserID",
                table: "Recipes");

            migrationBuilder.DropIndex(
                name: "IX_Recipes_IngrIDId",
                table: "Recipes");

            migrationBuilder.DropIndex(
                name: "IX_Recipes_UserID",
                table: "Recipes");

            migrationBuilder.DropIndex(
                name: "IX_Ingrediants_IngrediantID",
                table: "Ingrediants");

            migrationBuilder.DropIndex(
                name: "IX_Ingrediants_IngrID",
                table: "Ingrediants");

            migrationBuilder.DropIndex(
                name: "IX_Ingrediants_StockId",
                table: "Ingrediants");

            migrationBuilder.DropColumn(
                name: "IngrIDId",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "UserID",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "IngrID",
                table: "Ingrediants");

            migrationBuilder.DropColumn(
                name: "IngrediantID",
                table: "Ingrediants");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Ingrediants");

            migrationBuilder.DropColumn(
                name: "StockId",
                table: "Ingrediants");

            migrationBuilder.RenameColumn(
                name: "UserID",
                table: "Stocks",
                newName: "UserIDId");

            migrationBuilder.RenameColumn(
                name: "Unit",
                table: "Stocks",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "IngrediantID",
                table: "Stocks",
                newName: "IngrIDId");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "Recipes",
                newName: "Cuisine");

            migrationBuilder.AddColumn<int>(
                name: "UsersId",
                table: "Recipes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Icons",
                table: "Ingrediants",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Unit",
                table: "Ingrediants",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "RecipeIngrediant",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipeId = table.Column<int>(type: "int", nullable: false),
                    IngrediantId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipeIngrediant", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecipeIngrediant_Ingrediants_IngrediantId",
                        column: x => x.IngrediantId,
                        principalTable: "Ingrediants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RecipeIngrediant_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Stocks_IngrIDId",
                table: "Stocks",
                column: "IngrIDId");

            migrationBuilder.CreateIndex(
                name: "IX_Stocks_UserIDId",
                table: "Stocks",
                column: "UserIDId");

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_UsersId",
                table: "Recipes",
                column: "UsersId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeIngrediant_IngrediantId",
                table: "RecipeIngrediant",
                column: "IngrediantId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeIngrediant_RecipeId",
                table: "RecipeIngrediant",
                column: "RecipeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_User_UsersId",
                table: "Recipes",
                column: "UsersId",
                principalTable: "User",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Stocks_Ingrediants_IngrIDId",
                table: "Stocks",
                column: "IngrIDId",
                principalTable: "Ingrediants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Stocks_User_UserIDId",
                table: "Stocks",
                column: "UserIDId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_User_UsersId",
                table: "Recipes");

            migrationBuilder.DropForeignKey(
                name: "FK_Stocks_Ingrediants_IngrIDId",
                table: "Stocks");

            migrationBuilder.DropForeignKey(
                name: "FK_Stocks_User_UserIDId",
                table: "Stocks");

            migrationBuilder.DropTable(
                name: "RecipeIngrediant");

            migrationBuilder.DropIndex(
                name: "IX_Stocks_IngrIDId",
                table: "Stocks");

            migrationBuilder.DropIndex(
                name: "IX_Stocks_UserIDId",
                table: "Stocks");

            migrationBuilder.DropIndex(
                name: "IX_Recipes_UsersId",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "UsersId",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "Icons",
                table: "Ingrediants");

            migrationBuilder.DropColumn(
                name: "Unit",
                table: "Ingrediants");

            migrationBuilder.RenameColumn(
                name: "UserIDId",
                table: "Stocks",
                newName: "UserID");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Stocks",
                newName: "Unit");

            migrationBuilder.RenameColumn(
                name: "IngrIDId",
                table: "Stocks",
                newName: "IngrediantID");

            migrationBuilder.RenameColumn(
                name: "Cuisine",
                table: "Recipes",
                newName: "Type");

            migrationBuilder.AddColumn<int>(
                name: "IngrIDId",
                table: "Recipes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UserID",
                table: "Recipes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IngrID",
                table: "Ingrediants",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IngrediantID",
                table: "Ingrediants",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "Ingrediants",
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
                name: "IX_Recipes_UserID",
                table: "Recipes",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Ingrediants_IngrediantID",
                table: "Ingrediants",
                column: "IngrediantID");

            migrationBuilder.CreateIndex(
                name: "IX_Ingrediants_IngrID",
                table: "Ingrediants",
                column: "IngrID");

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
                name: "FK_Ingrediants_Stocks_IngrediantID",
                table: "Ingrediants",
                column: "IngrediantID",
                principalTable: "Stocks",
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

            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_User_UserID",
                table: "Recipes",
                column: "UserID",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
