using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CuisineApp.Migrations
{
    /// <inheritdoc />
    public partial class fixRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockIngredient_Ingrediants_IngrediantId",
                table: "StockIngredient");

            migrationBuilder.DropForeignKey(
                name: "FK_StockIngredient_Stocks_StockId",
                table: "StockIngredient");

            migrationBuilder.DropColumn(
                name: "IdIngrediant",
                table: "StockIngredient");

            migrationBuilder.DropColumn(
                name: "IdStock",
                table: "StockIngredient");

            migrationBuilder.RenameColumn(
                name: "StockId",
                table: "StockIngredient",
                newName: "StockID");

            migrationBuilder.RenameColumn(
                name: "IngrediantId",
                table: "StockIngredient",
                newName: "IngrediantID");

            migrationBuilder.RenameIndex(
                name: "IX_StockIngredient_StockId",
                table: "StockIngredient",
                newName: "IX_StockIngredient_StockID");

            migrationBuilder.RenameIndex(
                name: "IX_StockIngredient_IngrediantId",
                table: "StockIngredient",
                newName: "IX_StockIngredient_IngrediantID");

            migrationBuilder.AlterColumn<int>(
                name: "StockID",
                table: "StockIngredient",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "IngrediantID",
                table: "StockIngredient",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockIngredient_Ingrediants_IngrediantID",
                table: "StockIngredient");

            migrationBuilder.DropForeignKey(
                name: "FK_StockIngredient_Stocks_StockID",
                table: "StockIngredient");

            migrationBuilder.RenameColumn(
                name: "StockID",
                table: "StockIngredient",
                newName: "StockId");

            migrationBuilder.RenameColumn(
                name: "IngrediantID",
                table: "StockIngredient",
                newName: "IngrediantId");

            migrationBuilder.RenameIndex(
                name: "IX_StockIngredient_StockID",
                table: "StockIngredient",
                newName: "IX_StockIngredient_StockId");

            migrationBuilder.RenameIndex(
                name: "IX_StockIngredient_IngrediantID",
                table: "StockIngredient",
                newName: "IX_StockIngredient_IngrediantId");

            migrationBuilder.AlterColumn<int>(
                name: "StockId",
                table: "StockIngredient",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "IngrediantId",
                table: "StockIngredient",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "IdIngrediant",
                table: "StockIngredient",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IdStock",
                table: "StockIngredient",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_StockIngredient_Ingrediants_IngrediantId",
                table: "StockIngredient",
                column: "IngrediantId",
                principalTable: "Ingrediants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StockIngredient_Stocks_StockId",
                table: "StockIngredient",
                column: "StockId",
                principalTable: "Stocks",
                principalColumn: "Id");
        }
    }
}
