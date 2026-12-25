namespace MiniSupermarket.WinForms
{
    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }

    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public bool IsLowStock { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }

    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }

    public class UserDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class QuickReportOrderRowDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public string CreatedDate { get; set; } = string.Empty;
        public string CashierUsername { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public int TotalItems { get; set; }
        public decimal FinalAmount { get; set; }
        public int RewardPoints { get; set; }
    }

    public class QuickReportResponseDto
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public string BestSeller { get; set; } = string.Empty;
        public List<QuickReportOrderRowDto> Orders { get; set; } = new();
    }

    // =========================================================================
    // CAC LOP DTO BO SUNG CHO BUOI 5 (ADO.NET, STORED PROCEDURE & POS CHECKOUT)
    // =========================================================================
    public class DisconnectedCacheResponseDto
    {
        public int TotalLoaded { get; set; }
        public string CachedAt { get; set; } = string.Empty;
        public List<ProductDto> Data { get; set; } = new();
    }

    public class FilterStockResponseDto
    {
        public int MinStockThreshold { get; set; }
        public int TotalMatched { get; set; }
        public List<ProductDto> Data { get; set; } = new();
    }

    public class CategoryCountItemDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int Total { get; set; }
    }

    public class CategoryCountResponseDto
    {
        public int TotalCategoriesWithProducts { get; set; }
        public int TotalProducts { get; set; }
        public List<CategoryCountItemDto> Data { get; set; } = new();
    }

    public class CashierRevenueItemDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalPointsAwarded { get; set; }
    }

    public class CashierRevenueReportResponseDto
    {
        public bool Success { get; set; }
        public string GeneratedAt { get; set; } = string.Empty;
        public int TotalCashiers { get; set; }
        public int TotalOrders { get; set; }
        public decimal GrandTotalRevenue { get; set; }
        public List<CashierRevenueItemDto> Data { get; set; } = new();
    }

    public class TopSellingProductItemDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class TopSellingReportResponseDto
    {
        public bool Success { get; set; }
        public string BestSeller { get; set; } = string.Empty;
        public List<TopSellingProductItemDto> Data { get; set; } = new();
    }
}
