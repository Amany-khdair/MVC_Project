using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MVC_Project.Migrations
{
    /// <inheritdoc />
    public partial class seeding_data_into_ProductsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Description", "Name", "Price", "Quantity", "Rating" },
                values: new object[,]
                {
                    { 1, 1, "A high-end smartphone with a sleek design.", "Smartphone", 999.99m, 50, 4.5 },
                    { 2, 1, "A powerful laptop for work and gaming.", "Laptop", 1499.99m, 30, 4.7000000000000002 },
                    { 3, 1, "Noise-cancelling headphones for immersive sound.", "Headphones", 199.99m, 100, 4.2999999999999998 },
                    { 4, 2, "An engaging novel that captivates readers.", "Novel", 19.99m, 200, 4.7999999999999998 },
                    { 5, 2, "An inspiring biography of a famous personality.", "Biography", 24.99m, 150, 4.5999999999999996 },
                    { 6, 2, "A thrilling science fiction book set in the future.", "Science Fiction Book", 14.99m, 120, 4.4000000000000004 },
                    { 7, 3, "A comfortable and stylish t-shirt for everyday wear.", "T-Shirt", 29.99m, 80, 4.2000000000000002 },
                    { 8, 3, "Classic denim jeans with a modern fit.", "Jeans", 49.99m, 60, 4.5 },
                    { 9, 3, "A warm and fashionable jacket for cold weather.", "Jacket", 89.99m, 40, 4.7000000000000002 }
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

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9);
        }
    }
}
