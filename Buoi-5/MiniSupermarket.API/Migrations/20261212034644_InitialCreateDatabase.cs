using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Rau ăn lá", "Cải xanh, xà lách, rau muống, cải ngọt trồng hữu cơ" },
                    { 2, "Củ & Rễ", "Cà rốt, khoai tây, củ dền, khoai lang" },
                    { 3, "Quả & Cà", "Cà chua, dưa leo, bí đỏ, ớt chuông" },
                    { 4, "Trái cây sạch", "Cam, ổi, chuối, bơ theo mùa" },
                    { 5, "Nấm & Đậu", "Nấm rơm, nấm hương, đậu hũ, giá đỗ" },
                    { 6, "Rau thơm & Gia vị", "Hành lá, ngò rí, gừng, sả, ớt" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "8936001000011", 1, 18000m, "Cải xanh hữu cơ (bó 500g)", 40 },
                    { 2, "8936001000028", 1, 25000m, "Xà lách lô lô xanh (500g)", 30 },
                    { 3, "8936001000035", 1, 12000m, "Rau muống sạch (bó 400g)", 50 },
                    { 4, "8936001000042", 2, 28000m, "Cà rốt Đà Lạt (kg)", 60 },
                    { 5, "8936001000059", 2, 32000m, "Khoai tây Đà Lạt (kg)", 70 },
                    { 6, "8936001000066", 2, 35000m, "Củ dền đỏ (kg)", 25 },
                    { 7, "8936001000073", 3, 45000m, "Cà chua bi (hộp 500g)", 35 },
                    { 8, "8936001000080", 3, 30000m, "Dưa leo baby (kg)", 45 },
                    { 9, "8936001000097", 3, 22000m, "Bí đỏ hồ lô (kg)", 20 },
                    { 10, "8936001000103", 4, 38000m, "Cam sành (kg)", 55 },
                    { 11, "8936001000110", 4, 42000m, "Ổi lê Đài Loan (kg)", 30 },
                    { 12, "8936001000127", 4, 65000m, "Bơ sáp (kg)", 18 },
                    { 13, "8936001000134", 5, 38000m, "Nấm rơm tươi (hộp 300g)", 22 },
                    { 14, "8936001000141", 5, 8000m, "Đậu hũ non (hộp)", 80 },
                    { 15, "8936001000158", 5, 10000m, "Giá đỗ sạch (500g)", 40 },
                    { 16, "8936001000165", 6, 6000m, "Hành lá (bó 100g)", 90 },
                    { 17, "8936001000172", 6, 7000m, "Sả cây (bó 200g)", 60 },
                    { 18, "8936001000189", 6, 20000m, "Gừng tươi (500g)", 35 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
