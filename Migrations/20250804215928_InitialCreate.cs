using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CoffeeWebBackend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Carts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CustomerName = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    Address = table.Column<string>(type: "TEXT", nullable: false),
                    Phone = table.Column<string>(type: "TEXT", nullable: false),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    Total = table.Column<decimal>(type: "TEXT", nullable: false),
                    UserId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Image = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    Stock = table.Column<int>(type: "INTEGER", nullable: false),
                    Category = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Address = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Role = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false, defaultValue: "user"),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CartId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CartItems_Carts_CartId",
                        column: x => x.CartId,
                        principalTable: "Carts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "Description", "Image", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, "Coffee", "Floral and citrusy single-origin coffee beans.", "https://images.unsplash.com/photo-1447933601403-0c6688de566e", "Ethiopian Yirgacheffe Beans", 65.0m, 40 },
                    { 2, "Coffee", "Smooth, nutty medium roast beans.", "https://images.unsplash.com/photo-1497935586351-b67a49e012bf", "Colombian Supremo Beans", 60.0m, 35 },
                    { 3, "Coffee", "Fruity acidity and bold body.", "https://images.unsplash.com/photo-1507133750040-4a8f57021571", "Kenyan AA Coffee", 68.0m, 28 },
                    { 4, "Coffee", "Classic Brazilian low-acid beans.", "https://images.unsplash.com/photo-1461023058943-07fcbe16d735", "Brazilian Santos Coffee", 55.0m, 30 },
                    { 5, "Coffee", "Earthy, rich, full-bodied dark roast.", "https://images.unsplash.com/photo-1507133750040-4a8f57021571", "Sumatra Mandheling Coffee", 72.0m, 22 },
                    { 6, "Coffee", "Chocolatey, spicy and balanced.", "https://images.unsplash.com/photo-1495474472287-4d71bcdd2085", "Guatemala Antigua Coffee", 66.0m, 18 },
                    { 7, "Coffee", "Dark roast with smoky notes.", "https://images.unsplash.com/photo-1517705008128-361805f42e86", "French Roast Ground Coffee", 58.0m, 25 },
                    { 8, "Coffee", "Perfect blend for espresso machines.", "https://images.unsplash.com/photo-1447933601403-0c6688de566e", "Espresso Blend Beans", 62.0m, 20 },
                    { 9, "Coffee", "Robust dark roast for strong coffee lovers.", "https://images.unsplash.com/photo-1497935586351-b67a49e012bf", "Italian Roast Coffee", 59.0m, 26 },
                    { 10, "Coffee", "Smooth flavor without the caffeine.", "https://images.unsplash.com/photo-1461023058943-07fcbe16d735", "Decaf Colombian Ground Coffee", 54.0m, 32 },
                    { 11, "Tea", "Delicate green tea scented with jasmine.", "https://images.unsplash.com/photo-1564890369478-c89ca6d9cde9", "Jasmine Green Tea", 45.0m, 50 },
                    { 12, "Tea", "Classic black tea with bergamot oil.", "https://images.unsplash.com/photo-1558160074-4d7d8bdf4256", "Earl Grey Black Tea", 48.0m, 45 },
                    { 13, "Tea", "Soothing floral herbal tea.", "https://images.unsplash.com/photo-1558160074-4d7d8bdf4256", "Chamomile Herbal Tea", 42.0m, 40 },
                    { 14, "Tea", "Strong Indian black tea for mornings.", "https://images.unsplash.com/photo-1558160074-4d7d8bdf4256", "Assam Breakfast Tea", 46.0m, 30 },
                    { 15, "Tea", "Grassy and umami-rich green tea.", "https://images.unsplash.com/photo-1564890369478-c89ca6d9cde9", "Sencha Japanese Green Tea", 50.0m, 34 },
                    { 16, "Tea", "Refreshing mint infusion.", "https://images.unsplash.com/photo-1558160074-4d7d8bdf4256", "Mint Herbal Tea", 40.0m, 36 },
                    { 17, "Tea", "Light-bodied floral black tea.", "https://images.unsplash.com/photo-1558160074-4d7d8bdf4256", "Darjeeling First Flush", 52.0m, 27 },
                    { 18, "Tea", "Full-bodied and robust black tea.", "https://images.unsplash.com/photo-1564890369478-c89ca6d9cde9", "English Breakfast Tea", 44.0m, 38 },
                    { 19, "Tea", "South African red herbal tea.", "https://images.unsplash.com/photo-1558160074-4d7d8bdf4256", "Rooibos Caffeine-Free Tea", 43.0m, 22 },
                    { 20, "Tea", "Spiced tea blend with cardamom, ginger, and cloves.", "https://images.unsplash.com/photo-1564890369478-c89ca6d9cde9", "Masala Chai Spice Blend", 49.0m, 29 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_CartId",
                table: "CartItems",
                column: "CartId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_ProductId",
                table: "CartItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Carts");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Orders");
        }
    }
}
