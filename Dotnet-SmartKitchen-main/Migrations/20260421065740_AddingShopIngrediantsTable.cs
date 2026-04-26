using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CuisineApp.Migrations
{
    /// <inheritdoc />
    public partial class AddingShopIngrediantsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shops_Ingrediants_IngrediantID",
                table: "Shops");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Shops");

            migrationBuilder.RenameColumn(
                name: "IngrediantID",
                table: "Shops",
                newName: "IngrediantId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Shops",
                newName: "StockID");

            migrationBuilder.RenameIndex(
                name: "IX_Shops_IngrediantID",
                table: "Shops",
                newName: "IX_Shops_IngrediantId");

            migrationBuilder.AlterColumn<int>(
                name: "IngrediantId",
                table: "Shops",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "ShopInregiants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShopID = table.Column<int>(type: "int", nullable: false),
                    IngrediantID = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShopInregiants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShopInregiants_Ingrediants_IngrediantID",
                        column: x => x.IngrediantID,
                        principalTable: "Ingrediants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ShopInregiants_Shops_ShopID",
                        column: x => x.ShopID,
                        principalTable: "Shops",
                        principalColumn: "StockID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShopInregiants_IngrediantID",
                table: "ShopInregiants",
                column: "IngrediantID");

            migrationBuilder.CreateIndex(
                name: "IX_ShopInregiants_ShopID",
                table: "ShopInregiants",
                column: "ShopID");

            migrationBuilder.AddForeignKey(
                name: "FK_Shops_Ingrediants_IngrediantId",
                table: "Shops",
                column: "IngrediantId",
                principalTable: "Ingrediants",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shops_Ingrediants_IngrediantId",
                table: "Shops");

            migrationBuilder.DropTable(
                name: "ShopInregiants");

            migrationBuilder.RenameColumn(
                name: "IngrediantId",
                table: "Shops",
                newName: "IngrediantID");

            migrationBuilder.RenameColumn(
                name: "StockID",
                table: "Shops",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_Shops_IngrediantId",
                table: "Shops",
                newName: "IX_Shops_IngrediantID");

            migrationBuilder.AlterColumn<int>(
                name: "IngrediantID",
                table: "Shops",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "Shops",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_Shops_Ingrediants_IngrediantID",
                table: "Shops",
                column: "IngrediantID",
                principalTable: "Ingrediants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
