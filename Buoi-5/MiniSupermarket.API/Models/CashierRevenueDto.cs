/*
 * Ho ten sinh vien: Phung Van Hieu
 * Ma sinh vien: [Dien MSSV]
 * Ngay tao: 26/12/2026
 * Mo ta: Cac lop DTO hung du lieu ket qua thong ke tu Stored Procedure (Tiet 3)
 */
namespace MiniSupermarket.API.Models
{
    public class CashierRevenueDto
    {
        // Ten dang nhap cua thu ngan chiu trach nhiem ca ban
        public string CashierUsername { get; set; } = string.Empty;

        // Tong so luong don hang thu ngan da xu ly thanh cong
        public int TotalOrders { get; set; }

        // Tong so tien thu ve cho Tiem Rau cu qua Moc Garden (VND)
        public decimal TotalRevenue { get; set; }

        // Tong diem thuong da tich luy cho khach hang
        public int TotalPointsAwarded { get; set; }
    }

    // DTO phuc vu Bai tap mo rong 3.2 (sp_GetTop5SellingProducts)
    public class TopSellingProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
