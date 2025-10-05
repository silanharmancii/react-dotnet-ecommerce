using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class TestData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Description", "ImageURL", "IsActive", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, "Mobile Phone Desciription", "1.jpg", true, "Iphone 16", 12000m, 100 },
                    { 2, "Mobile Phone Desciription", "2.jpg", true, "Iphone 16", 12000m, 100 },
                    { 3, "Mobile Phone Desciription", "3.jpg", true, "Iphone 16", 12000m, 100 },
                    { 4, "Mobile Phone Desciription", "4.jpg", true, "Iphone 16", 12000m, 100 },
                    { 5, "Mobile Phone Desciription", "5.jpg", true, "Iphone 16", 12000m, 100 },
                    { 6, "Mobile Phone Desciription", "6.jpg", true, "Iphone 16", 12000m, 100 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);
        }
    }
}
