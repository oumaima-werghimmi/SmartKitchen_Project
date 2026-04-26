using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CuisineApp.Migrations
{
    /// <inheritdoc />
    public partial class update_stock_relation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Stocks_Ingrediants_IngrIDId",
                table: "Stocks");

            migrationBuilder.DropForeignKey(
                name: "FK_Stocks_User_UserIDId",
                table: "Stocks");

            migrationBuilder.DropIndex(
                name: "IX_Stocks_IngrIDId",
                table: "Stocks");

            migrationBuilder.RenameColumn(
                name: "UserIDId",
                table: "Stocks",
                newName: "UserID");

            migrationBuilder.RenameColumn(
                name: "IngrIDId",
                table: "Stocks",
                newName: "IngrID");

            migrationBuilder.RenameIndex(
                name: "IX_Stocks_UserIDId",
                table: "Stocks",
                newName: "IX_Stocks_UserID");

            migrationBuilder.AddColumn<int>(
                name: "IngrediantId",
                table: "Stocks",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Stocks_IngrediantId",
                table: "Stocks",
                column: "IngrediantId");

            migrationBuilder.AddForeignKey(
                name: "FK_Stocks_Ingrediants_IngrediantId",
                table: "Stocks",
                column: "IngrediantId",
                principalTable: "Ingrediants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Stocks_User_UserID",
                table: "Stocks",
                column: "UserID",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Stocks_Ingrediants_IngrediantId",
                table: "Stocks");

            migrationBuilder.DropForeignKey(
                name: "FK_Stocks_User_UserID",
                table: "Stocks");

            migrationBuilder.DropIndex(
                name: "IX_Stocks_IngrediantId",
                table: "Stocks");

            migrationBuilder.DropColumn(
                name: "IngrediantId",
                table: "Stocks");

            migrationBuilder.RenameColumn(
                name: "UserID",
                table: "Stocks",
                newName: "UserIDId");

            migrationBuilder.RenameColumn(
                name: "IngrID",
                table: "Stocks",
                newName: "IngrIDId");

            migrationBuilder.RenameIndex(
                name: "IX_Stocks_UserID",
                table: "Stocks",
                newName: "IX_Stocks_UserIDId");

            migrationBuilder.CreateIndex(
                name: "IX_Stocks_IngrIDId",
                table: "Stocks",
                column: "IngrIDId");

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
    }
}
