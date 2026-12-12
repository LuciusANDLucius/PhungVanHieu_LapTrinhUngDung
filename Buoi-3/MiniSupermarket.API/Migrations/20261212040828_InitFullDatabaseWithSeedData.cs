using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitFullDatabaseWithSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CashierUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TotalItems = table.Column<int>(type: "int", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RewardPoints = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Rau ăn lá hữu cơ", "Cải xanh, xà lách, rau muống, cải ngọt, cải bó xôi" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Củ & Rễ sạch", "Cà rốt Đà Lạt, khoai tây, củ dền, khoai lang mật" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Quả & Cà tươi", "Cà chua bi, dưa leo baby, bí đỏ hồ lô, ớt chuông" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Trái cây Việt theo mùa", "Cam sành, ổi lê, bơ sáp Đắk Lắk, thanh long ruột đỏ" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Trái cây nhập khẩu", "Táo Envy, nho đen không hạt, kiwi vàng, lê Hàn Quốc" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Nấm tươi các loại", "Nấm rơm, nấm đùi gà, nấm kim châm, nấm hương tươi" });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 7, "Đậu hũ & Giá đỗ sạch", "Đậu hũ non hữu cơ, tàu hũ ky, giá đỗ xanh không hóa chất" },
                    { 8, "Rau thơm & Gia vị tươi", "Hành lá, ngò rí, gừng tươi, sả cây, ớt hiểm, tỏi Lý Sơn" },
                    { 9, "Rau mầm & Salad trộn", "Rau mầm cải ngọt, mầm hướng dương, hộp salad trộn sẵn" },
                    { 10, "Ngũ cốc & Hạt dinh dưỡng", "Yến mạch cán dẹt, hạt chia, óc chó, hạnh nhân rang mộc" },
                    { 11, "Gạo sạch & Nông sản khô", "Gạo ST25 hữu cơ, đậu xanh tách vỏ, mè đen, nấm mèo khô" },
                    { 12, "Trứng & Thực phẩm tự nhiên", "Trứng gà ta thả vườn, mật ong rừng nguyên chất, dầu ép lạnh" },
                    { 13, "Nước ép & Trà thảo mộc", "Nước ép cần tây tươi, nước ép ổi hồng, trà hoa cúc sấy lạnh" },
                    { 14, "Gia vị hữu cơ & Nước chấm", "Nước tương lên men tự nhiên, muối hồng Himalaya, đường mía thô" },
                    { 15, "Bao bì sinh học & Giỏ quà", "Túi phân hủy sinh học, hộp giấy kraft, giỏ quà trái cây Mộc Garden" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 7, "123 Lê Lợi, Phường Bến Thành, TP.HCM", "Trần Văn Hoàng", "Bạc", "0903123456", 120 },
                    { 8, "45 Điện Biên Phủ, Phường Gia Định, TP.HCM", "Nguyễn Thị Kim Loan", "Vàng", "0918234567", 350 },
                    { 9, "102 Quang Trung, Phường Hạnh Thông, TP.HCM", "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 520 },
                    { 10, "312 Ba Tháng Hai, Phường Diên Hồng, TP.HCM", "Hoàng Quốc Bảo", "Chuẩn", "0944789012", 15 },
                    { 11, "56 Nguyễn Thị Thập, Phường Tân Hưng, TP.HCM", "Bùi Lan Hương", "Vàng", "0966890123", 410 },
                    { 12, "18 Hoàng Diệu, Phường Xóm Chiếu, TP.HCM", "Ngô Thanh Vân", "Bạch Kim", "0971012345", 650 },
                    { 13, "234 Hoàng Văn Thụ, Phường Tân Sơn Hòa, TP.HCM", "Đỗ Thị Mỹ Duyên", "Bạc", "0933678901", 210 },
                    { 14, "142 Phạm Thế Hiển, Phường Phú Định, TP.HCM", "Phan Bích Thủy", "Vàng", "0936456789", 480 }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber" },
                values: new object[] { 15, "56 Võ Văn Tần, Phường Xuân Hòa, TP.HCM", "Dương Gia Huy", "Chuẩn", "0977567890" });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier01", new DateTime(2026, 12, 1, 8, 30, 0, 0, DateTimeKind.Unspecified), 1, 80000m, "HD20261201-001", 8, 5 },
                    { 2, "cashier01", new DateTime(2026, 12, 1, 9, 15, 0, 0, DateTimeKind.Unspecified), 2, 221000m, "HD20261201-002", 22, 3 },
                    { 3, "cashier02", new DateTime(2026, 12, 1, 10, 5, 0, 0, DateTimeKind.Unspecified), 3, 56000m, "HD20261201-003", 5, 5 },
                    { 4, "cashier02", new DateTime(2026, 12, 2, 8, 45, 0, 0, DateTimeKind.Unspecified), 4, 260000m, "HD20261202-001", 26, 2 },
                    { 5, "cashier03", new DateTime(2026, 12, 2, 11, 20, 0, 0, DateTimeKind.Unspecified), 5, 115000m, "HD20261202-002", 11, 3 },
                    { 6, "cashier03", new DateTime(2026, 12, 3, 14, 10, 0, 0, DateTimeKind.Unspecified), 6, 142000m, "HD20261203-001", 14, 4 }
                });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                columns: new[] { "ProductName", "StockQuantity" },
                values: new object[] { "Củ dền đỏ hữu cơ (kg)", 15 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                column: "StockQuantity",
                value: 18);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                column: "ProductName",
                value: "Cam sành Vĩnh Long (kg)");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                columns: new[] { "ProductName", "StockQuantity" },
                values: new object[] { "Bơ sáp Đắk Lắk (kg)", 12 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 145000m, "Táo Envy New Zealand (kg)", 16 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                columns: new[] { "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[] { 6, 38000m, "Nấm rơm tươi (hộp 300g)", 22 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                columns: new[] { "CategoryId", "ProductName", "StockQuantity" },
                values: new object[] { 7, "Đậu hũ non hữu cơ (hộp)", 80 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 8, 8000m, "Hành lá & Ngò rí sạch (bó 150g)" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17,
                columns: new[] { "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[] { 9, 36000m, "Hộp Salad trộn thập cẩm (300g)", 19 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18,
                columns: new[] { "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[] { 10, 85000m, "Hạt chia hữu cơ Úc (gói 250g)", 28 });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Quản Trị", true, "7676AAAFB027C825BD9ABAB78B234070E702752F625B752E55E55B48E607E358", "Admin", "admin" },
                    { 2, "Trần Cửa Hàng Trưởng", true, "324D52EA400E79AE65163F0B369E295C4993D26204C66317EE8E53F31AE003E3", "Admin", "manager01" },
                    { 3, "Lê Thu Ngân 1", true, "015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB", "Cashier", "cashier01" },
                    { 4, "Phạm Thu Ngân 2", true, "015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB", "Cashier", "cashier02" },
                    { 5, "Hoàng Thu Ngân 3", true, "015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB", "Cashier", "cashier03" },
                    { 6, "Vũ Thu Ngân 4", true, "015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB", "Cashier", "cashier04" },
                    { 7, "Đỗ Thu Ngân 5", true, "015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB", "Cashier", "cashier05" },
                    { 8, "Ngô Thu Ngân 6", true, "015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB", "Cashier", "cashier06" },
                    { 9, "Bùi Thu Ngân 7", true, "015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB", "Cashier", "cashier07" },
                    { 10, "Đặng Thủ Kho 1", true, "2A10C2FB1CC0B9CCD5DDE06BA24779418629C7A439D11A22C3C4102CDFA19385", "Warehouse", "warehouse01" },
                    { 11, "Trương Thủ Kho 2", true, "2A10C2FB1CC0B9CCD5DDE06BA24779418629C7A439D11A22C3C4102CDFA19385", "Warehouse", "warehouse02" },
                    { 12, "Lý Kiểm Kê", true, "2A10C2FB1CC0B9CCD5DDE06BA24779418629C7A439D11A22C3C4102CDFA19385", "Warehouse", "warehouse03" },
                    { 13, "Mai Thu Ngân 8", true, "015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB", "Cashier", "cashier08" },
                    { 14, "Dương Thu Ngân 9", true, "015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB", "Cashier", "cashier09" },
                    { 15, "Hồ Nhân Viên Nghỉ Việc", false, "CF2D3705A7D1FBAC1A379E63566E40849F10EDE9771EA1FFFDD1A8680F6AB334", "Cashier", "staff_lock" }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 36000m, 1, 1, 2, 18000m },
                    { 2, 28000m, 1, 4, 1, 28000m },
                    { 3, 16000m, 1, 16, 2, 8000m },
                    { 4, 145000m, 2, 13, 1, 145000m },
                    { 5, 76000m, 2, 10, 2, 38000m },
                    { 6, 36000m, 3, 3, 3, 12000m },
                    { 7, 20000m, 3, 15, 2, 10000m },
                    { 9, 65000m, 4, 12, 1, 65000m },
                    { 10, 90000m, 5, 7, 2, 45000m },
                    { 11, 25000m, 5, 2, 1, 25000m },
                    { 12, 72000m, 6, 17, 2, 36000m }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 7, "cashier04", new DateTime(2026, 12, 3, 16, 40, 0, 0, DateTimeKind.Unspecified), 7, 94000m, "HD20261203-002", 9, 3 },
                    { 8, "cashier04", new DateTime(2026, 12, 4, 9, 5, 0, 0, DateTimeKind.Unspecified), 8, 170000m, "HD20261204-001", 17, 2 },
                    { 9, "cashier05", new DateTime(2026, 12, 4, 13, 30, 0, 0, DateTimeKind.Unspecified), 9, 122000m, "HD20261204-002", 12, 3 },
                    { 10, "cashier05", new DateTime(2026, 12, 5, 10, 50, 0, 0, DateTimeKind.Unspecified), 10, 114000m, "HD20261205-001", 11, 4 },
                    { 11, "cashier06", new DateTime(2026, 12, 5, 17, 15, 0, 0, DateTimeKind.Unspecified), 11, 290000m, "HD20261205-002", 29, 2 },
                    { 12, "cashier06", new DateTime(2026, 12, 6, 8, 20, 0, 0, DateTimeKind.Unspecified), 12, 195000m, "HD20261206-001", 19, 1 },
                    { 13, "cashier07", new DateTime(2026, 12, 6, 15, 0, 0, 0, DateTimeKind.Unspecified), 13, 130000m, "HD20261206-002", 13, 2 },
                    { 14, "cashier07", new DateTime(2026, 12, 7, 12, 10, 0, 0, DateTimeKind.Unspecified), 14, 114000m, "HD20261207-001", 11, 3 },
                    { 15, "cashier01", new DateTime(2026, 12, 7, 18, 45, 0, 0, DateTimeKind.Unspecified), 15, 66000m, "HD20261207-002", 6, 5 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 19, "8936001000196", 11, 195000m, "Gạo ST25 hữu cơ (túi 5kg)", 25 },
                    { 20, "8936001000202", 13, 35000m, "Nước ép cần tây táo xanh (chai 330ml)", 14 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 8, 195000m, 4, 19, 1, 195000m },
                    { 13, 70000m, 6, 20, 2, 35000m },
                    { 14, 64000m, 7, 5, 2, 32000m },
                    { 15, 30000m, 7, 8, 1, 30000m },
                    { 16, 170000m, 8, 18, 2, 85000m },
                    { 17, 84000m, 9, 11, 2, 42000m },
                    { 18, 38000m, 9, 14, 1, 38000m },
                    { 19, 70000m, 10, 6, 2, 35000m },
                    { 20, 44000m, 10, 9, 2, 22000m },
                    { 21, 290000m, 11, 13, 2, 145000m },
                    { 22, 195000m, 12, 19, 1, 195000m },
                    { 23, 130000m, 13, 12, 2, 65000m },
                    { 24, 114000m, 14, 10, 3, 38000m },
                    { 25, 36000m, 15, 1, 2, 18000m },
                    { 26, 30000m, 15, 15, 3, 10000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CategoryName",
                table: "Categories",
                column: "CategoryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders",
                column: "OrderCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Products_Barcode",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers");

            migrationBuilder.DropIndex(
                name: "IX_Categories_CategoryName",
                table: "Categories");

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Rau ăn lá", "Cải xanh, xà lách, rau muống, cải ngọt trồng hữu cơ" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Củ & Rễ", "Cà rốt, khoai tây, củ dền, khoai lang" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Quả & Cà", "Cà chua, dưa leo, bí đỏ, ớt chuông" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Trái cây sạch", "Cam, ổi, chuối, bơ theo mùa" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Nấm & Đậu", "Nấm rơm, nấm hương, đậu hũ, giá đỗ" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Rau thơm & Gia vị", "Hành lá, ngò rí, gừng, sả, ớt" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                columns: new[] { "ProductName", "StockQuantity" },
                values: new object[] { "Củ dền đỏ (kg)", 25 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                column: "StockQuantity",
                value: 20);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                column: "ProductName",
                value: "Cam sành (kg)");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                columns: new[] { "ProductName", "StockQuantity" },
                values: new object[] { "Bơ sáp (kg)", 18 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 38000m, "Nấm rơm tươi (hộp 300g)", 22 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                columns: new[] { "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[] { 5, 8000m, "Đậu hũ non (hộp)", 80 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                columns: new[] { "CategoryId", "ProductName", "StockQuantity" },
                values: new object[] { 5, "Giá đỗ sạch (500g)", 40 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16,
                columns: new[] { "CategoryId", "Price", "ProductName" },
                values: new object[] { 6, 6000m, "Hành lá (bó 100g)" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17,
                columns: new[] { "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[] { 6, 7000m, "Sả cây (bó 200g)", 60 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18,
                columns: new[] { "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[] { 6, 20000m, "Gừng tươi (500g)", 35 });
        }
    }
}
