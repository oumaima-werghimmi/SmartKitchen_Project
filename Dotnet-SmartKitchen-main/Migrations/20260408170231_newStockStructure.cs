using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CuisineApp.Migrations
{
    /// <inheritdoc />
    public partial class newStockStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StockID",
                table: "Stocks");

            migrationBuilder.AddColumn<DateOnly>(
                name: "CreatedAt",
                table: "Stocks",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Stocks");

            migrationBuilder.AddColumn<int>(
                name: "StockID",
                table: "Stocks",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
