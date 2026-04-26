using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CuisineApp.Migrations
{
    /// <inheritdoc />
    public partial class FixRecipeUserRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_User_userID",
                table: "Recipes");

            migrationBuilder.RenameColumn(
                name: "userID",
                table: "Recipes",
                newName: "UserID");

            migrationBuilder.RenameColumn(
                name: "preparationTime",
                table: "Recipes",
                newName: "PreparationTime");

            migrationBuilder.RenameColumn(
                name: "createdAt",
                table: "Recipes",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "calories",
                table: "Recipes",
                newName: "Calories");

            migrationBuilder.RenameColumn(
                name: "estimedost",
                table: "Recipes",
                newName: "Estimedcost");

            migrationBuilder.RenameIndex(
                name: "IX_Recipes_userID",
                table: "Recipes",
                newName: "IX_Recipes_UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_User_UserID",
                table: "Recipes",
                column: "UserID",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_User_UserID",
                table: "Recipes");

            migrationBuilder.RenameColumn(
                name: "UserID",
                table: "Recipes",
                newName: "userID");

            migrationBuilder.RenameColumn(
                name: "PreparationTime",
                table: "Recipes",
                newName: "preparationTime");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Recipes",
                newName: "createdAt");

            migrationBuilder.RenameColumn(
                name: "Calories",
                table: "Recipes",
                newName: "calories");

            migrationBuilder.RenameColumn(
                name: "Estimedcost",
                table: "Recipes",
                newName: "estimedost");

            migrationBuilder.RenameIndex(
                name: "IX_Recipes_UserID",
                table: "Recipes",
                newName: "IX_Recipes_userID");

            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_User_userID",
                table: "Recipes",
                column: "userID",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
