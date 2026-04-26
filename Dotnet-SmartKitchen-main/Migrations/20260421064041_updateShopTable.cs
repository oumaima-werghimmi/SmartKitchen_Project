using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CuisineApp.Migrations
{
    /// <inheritdoc />
    public partial class updateShopTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shops_Ingrediants_IngrediantId",
                table: "Shops");

            migrationBuilder.RenameColumn(
                name: "IngrediantId",
                table: "Shops",
                newName: "IngrediantID");

            migrationBuilder.RenameColumn(
                name: "IngredientID",
                table: "Shops",
                newName: "UserID");

            migrationBuilder.RenameIndex(
                name: "IX_Shops_IngrediantId",
                table: "Shops",
                newName: "IX_Shops_IngrediantID");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Shops",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_Shops_UserID",
                table: "Shops",
                column: "UserID",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Shops_Ingrediants_IngrediantID",
                table: "Shops",
                column: "IngrediantID",
                principalTable: "Ingrediants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Shops_User_UserID",
                table: "Shops",
                column: "UserID",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shops_Ingrediants_IngrediantID",
                table: "Shops");

            migrationBuilder.DropForeignKey(
                name: "FK_Shops_User_UserID",
                table: "Shops");

            migrationBuilder.DropIndex(
                name: "IX_Shops_UserID",
                table: "Shops");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Shops");

            migrationBuilder.RenameColumn(
                name: "IngrediantID",
                table: "Shops",
                newName: "IngrediantId");

            migrationBuilder.RenameColumn(
                name: "UserID",
                table: "Shops",
                newName: "IngredientID");

            migrationBuilder.RenameIndex(
                name: "IX_Shops_IngrediantID",
                table: "Shops",
                newName: "IX_Shops_IngrediantId");

            migrationBuilder.AddForeignKey(
                name: "FK_Shops_Ingrediants_IngrediantId",
                table: "Shops",
                column: "IngrediantId",
                principalTable: "Ingrediants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
