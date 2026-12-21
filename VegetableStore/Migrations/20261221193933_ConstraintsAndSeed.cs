using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VegetableStore.Migrations
{
    /// <inheritdoc />
    public partial class ConstraintsAndSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Vegetables",
                columns: new[] { "Id", "Name", "Price", "Type" },
                values: new object[,]
                {
                    { 2, "Carrot", 2.50m, "Crop" },
                    { 3, "Potato", 1.50m, "Vegetable" },
                    { 4, "Pumpkin", 8m, "Vegetable" },
                    { 5, "Pea", 1m, "Beans" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Vegetables",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Vegetables",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Vegetables",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Vegetables",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
