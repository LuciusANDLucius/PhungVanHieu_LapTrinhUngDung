using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomersTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RewardPoints = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    MembershipRank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Chuẩn")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "12 Nguyễn Trãi, Phường Chợ Lớn, TP.HCM", "Nguyễn Văn A", "Vàng", "0901122334", 150 },
                    { 2, "45 Lê Văn Sỹ, Phường Nhiêu Lộc, TP.HCM", "Trần Thị B", "Bạc", "0918877665", 50 },
                    { 3, "78 Cách Mạng Tháng 8, Phường Bàn Cờ, TP.HCM", "Lê Văn C", "Chuẩn", "0983344556", 10 },
                    { 4, "9 Phan Xích Long, Phường Phú Nhuận, TP.HCM", "Phạm Thu Hà", "Vàng", "0932211443", 320 },
                    { 5, "23 Xô Viết Nghệ Tĩnh, Phường Bình Thạnh, TP.HCM", "Võ Minh Khôi", "Bạc", "0977665544", 85 },
                    { 6, "6 Hoàng Hoa Thám, Phường Tân Sơn Nhất, TP.HCM", "Đặng Ngọc Lan", "Chuẩn", "0966778899", 20 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}

