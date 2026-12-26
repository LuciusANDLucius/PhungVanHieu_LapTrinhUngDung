/*
 * Ho ten sinh vien: Phung Van Hieu
 * Ma sinh vien: 2124110192
 * Ngay tao: 26/12/2026
 * Mo ta: Tich hop day du ADO.NET Connected Mode (SqlDataReader), Disconnected Mode (DataTable & SqlDataAdapter)
 *        va Stored Procedures (CommandType.StoredProcedure) cua Buoi 5 vao DoAn-MocGarden
 */
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace MocGarden.API.Controllers
{
    public class EnterpriseProductLookupDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string? PluCode { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SaleMode { get; set; } = string.Empty;
        public string UnitName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal Tier1ShelfQty { get; set; }
        public decimal Tier2WarehouseQty { get; set; }
        public decimal StockQuantity => Tier1ShelfQty + Tier2WarehouseQty;
    }

    public class EnterpriseCashierRevenueDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalPointsAwarded { get; set; }
    }

    public class EnterpriseTopProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string SaleMode { get; set; } = string.Empty;
        public string UnitName { get; set; } = string.Empty;
        public decimal TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    // =========================================================================
    // PHAN 1 (TIET 2 BUOI 5): TRA CUU BARCODE SIEU TOC & DATATABLE DISCONNECTED
    // =========================================================================
    [Route("api/ado-products")]
    [ApiController]
    public class AdoProductController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AdoProductController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET: api/ado-products/barcode/{barcode} (Connected Mode - SqlDataReader + SqlParameter)
        [HttpGet("barcode/{barcode}")]
        public IActionResult GetProductByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                return BadRequest(new { message = "Mã vạch không được để trống!" });
            }

            string connStr = _configuration.GetConnectionString("DefaultConnection")!;
            using var connection = new SqlConnection(connStr);

            const string query = @"
                SELECT
                    p.ProductId,
                    p.SkuBarcode,
                    p.PluCode,
                    p.ProductName,
                    p.SaleMode,
                    p.UnitName,
                    p.Price,
                    ISNULL(SUM(CASE WHEN b.ApprovalStatus = 'Approved' AND b.ExpiryDate >= CAST(GETDATE() AS DATE) THEN b.Tier1Qty ELSE 0 END), 0) AS Tier1Qty,
                    ISNULL(SUM(CASE WHEN b.ApprovalStatus = 'Approved' AND b.ExpiryDate >= CAST(GETDATE() AS DATE) THEN b.Tier2Qty ELSE 0 END), 0) AS Tier2Qty
                FROM Products p
                LEFT JOIN Batches b ON p.ProductId = b.ProductId
                WHERE p.SkuBarcode = @Barcode OR p.PluCode = @Barcode
                GROUP BY p.ProductId, p.SkuBarcode, p.PluCode, p.ProductName, p.SaleMode, p.UnitName, p.Price";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Barcode", barcode.Trim());

            try
            {
                connection.Open();
                using var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    return Ok(new EnterpriseProductLookupDto
                    {
                        ProductId = Convert.ToInt32(reader["ProductId"]),
                        Barcode = reader["SkuBarcode"].ToString() ?? string.Empty,
                        PluCode = reader["PluCode"] == DBNull.Value ? null : reader["PluCode"].ToString(),
                        ProductName = reader["ProductName"].ToString() ?? string.Empty,
                        SaleMode = reader["SaleMode"].ToString() ?? string.Empty,
                        UnitName = reader["UnitName"].ToString() ?? string.Empty,
                        Price = Convert.ToDecimal(reader["Price"]),
                        Tier1ShelfQty = Convert.ToDecimal(reader["Tier1Qty"]),
                        Tier2WarehouseQty = Convert.ToDecimal(reader["Tier2Qty"])
                    });
                }
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi truy vấn SQL ADO.NET: " + ex.Message });
            }

            return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch / PLU: {barcode}" });
        }

        // GET: api/ado-products/disconnected-cache (Disconnected Mode - DataTable & SqlDataAdapter)
        [HttpGet("disconnected-cache")]
        public IActionResult GetProductsDisconnected()
        {
            string connStr = _configuration.GetConnectionString("DefaultConnection")!;
            var productTable = new DataTable("CachedEnterpriseProducts");

            const string query = @"
                SELECT
                    p.ProductId,
                    p.SkuBarcode,
                    p.PluCode,
                    p.ProductName,
                    p.SaleMode,
                    p.UnitName,
                    p.Price,
                    ISNULL(SUM(CASE WHEN b.ApprovalStatus = 'Approved' AND b.ExpiryDate >= CAST(GETDATE() AS DATE) THEN b.Tier1Qty ELSE 0 END), 0) AS Tier1Qty,
                    ISNULL(SUM(CASE WHEN b.ApprovalStatus = 'Approved' AND b.ExpiryDate >= CAST(GETDATE() AS DATE) THEN b.Tier2Qty ELSE 0 END), 0) AS Tier2Qty
                FROM Products p
                LEFT JOIN Batches b ON p.ProductId = b.ProductId
                GROUP BY p.ProductId, p.SkuBarcode, p.PluCode, p.ProductName, p.SaleMode, p.UnitName, p.Price
                ORDER BY p.ProductId ASC";

            try
            {
                using var connection = new SqlConnection(connStr);
                using var command = new SqlCommand(query, connection);
                using var adapter = new SqlDataAdapter(command);
                // Tu dong Open -> Fill vao DataTable tren RAM -> Tu dong Close ket noi CSDL
                adapter.Fill(productTable);
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi nạp bộ đệm DataTable: " + ex.Message });
            }

            var resultList = new List<EnterpriseProductLookupDto>();
            foreach (DataRow row in productTable.Rows)
            {
                resultList.Add(new EnterpriseProductLookupDto
                {
                    ProductId = Convert.ToInt32(row["ProductId"]),
                    Barcode = row["SkuBarcode"].ToString() ?? string.Empty,
                    PluCode = row["PluCode"] == DBNull.Value ? null : row["PluCode"].ToString(),
                    ProductName = row["ProductName"].ToString() ?? string.Empty,
                    SaleMode = row["SaleMode"].ToString() ?? string.Empty,
                    UnitName = row["UnitName"].ToString() ?? string.Empty,
                    Price = Convert.ToDecimal(row["Price"]),
                    Tier1ShelfQty = Convert.ToDecimal(row["Tier1Qty"]),
                    Tier2WarehouseQty = Convert.ToDecimal(row["Tier2Qty"])
                });
            }

            return Ok(new
            {
                totalLoaded = productTable.Rows.Count,
                cachedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                data = resultList
            });
        }

        // BAI TAP 2.1: Loc san pham co ton ke Tang 1 <= @MinStock bang SqlDataReader
        [HttpGet("filter-stock")]
        public IActionResult FilterByStock([FromQuery] decimal minStock = 10)
        {
            if (minStock < 0)
            {
                return BadRequest(new { message = "Ngưỡng tồn kho minStock không được âm!" });
            }

            string connStr = _configuration.GetConnectionString("DefaultConnection")!;
            var lowStockList = new List<EnterpriseProductLookupDto>();

            const string query = @"
                SELECT *
                FROM (
                    SELECT
                        p.ProductId,
                        p.SkuBarcode,
                        p.PluCode,
                        p.ProductName,
                        p.SaleMode,
                        p.UnitName,
                        p.Price,
                        ISNULL(SUM(CASE WHEN b.ApprovalStatus = 'Approved' AND b.ExpiryDate >= CAST(GETDATE() AS DATE) THEN b.Tier1Qty ELSE 0 END), 0) AS Tier1Qty,
                        ISNULL(SUM(CASE WHEN b.ApprovalStatus = 'Approved' AND b.ExpiryDate >= CAST(GETDATE() AS DATE) THEN b.Tier2Qty ELSE 0 END), 0) AS Tier2Qty
                    FROM Products p
                    LEFT JOIN Batches b ON p.ProductId = b.ProductId
                    GROUP BY p.ProductId, p.SkuBarcode, p.PluCode, p.ProductName, p.SaleMode, p.UnitName, p.Price
                ) StockSummary
                WHERE Tier1Qty <= @MinStock
                ORDER BY Tier1Qty ASC";

            try
            {
                using var connection = new SqlConnection(connStr);
                using var cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@MinStock", minStock);
                connection.Open();

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lowStockList.Add(new EnterpriseProductLookupDto
                    {
                        ProductId = Convert.ToInt32(reader["ProductId"]),
                        Barcode = reader["SkuBarcode"].ToString() ?? string.Empty,
                        PluCode = reader["PluCode"] == DBNull.Value ? null : reader["PluCode"].ToString(),
                        ProductName = reader["ProductName"].ToString() ?? string.Empty,
                        SaleMode = reader["SaleMode"].ToString() ?? string.Empty,
                        UnitName = reader["UnitName"].ToString() ?? string.Empty,
                        Price = Convert.ToDecimal(reader["Price"]),
                        Tier1ShelfQty = Convert.ToDecimal(reader["Tier1Qty"]),
                        Tier2WarehouseQty = Convert.ToDecimal(reader["Tier2Qty"])
                    });
                }
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi lọc tồn kho ADO.NET: " + ex.Message });
            }

            return Ok(new
            {
                minStockThreshold = minStock,
                totalMatched = lowStockList.Count,
                data = lowStockList
            });
        }

        // BAI TAP 2.2: Dem so luong san pham theo nhom danh muc bang DataTable
        [HttpGet("count-by-category")]
        public IActionResult CountProductsByCategory()
        {
            string connStr = _configuration.GetConnectionString("DefaultConnection")!;
            var table = new DataTable("CategoryCounts");

            const string query = @"
                SELECT p.CategoryId, c.CategoryName, c.RequiredTempZone, COUNT(*) AS Total
                FROM Products p
                INNER JOIN Categories c ON p.CategoryId = c.CategoryId
                GROUP BY p.CategoryId, c.CategoryName, c.RequiredTempZone
                ORDER BY Total DESC, p.CategoryId ASC";

            try
            {
                using var connection = new SqlConnection(connStr);
                using var cmd = new SqlCommand(query, connection);
                using var adapter = new SqlDataAdapter(cmd);
                adapter.Fill(table);
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi thống kê danh mục DataTable: " + ex.Message });
            }

            var list = new List<object>();
            int totalProducts = 0;
            foreach (DataRow row in table.Rows)
            {
                int total = Convert.ToInt32(row["Total"]);
                totalProducts += total;
                list.Add(new
                {
                    CategoryId = Convert.ToInt32(row["CategoryId"]),
                    CategoryName = row["CategoryName"].ToString() ?? string.Empty,
                    RequiredTempZone = row["RequiredTempZone"].ToString() ?? string.Empty,
                    Total = total
                });
            }

            return Ok(new
            {
                totalCategories = list.Count,
                totalProducts,
                data = list
            });
        }
    }

    // =========================================================================
    // PHAN 2 (TIET 3 BUOI 5): STORED PROCEDURE BAO CAO DOANH THU CA BAN & TOP 5
    // =========================================================================
    [Route("api/reports")]
    [ApiController]
    public class EnterpriseStoredProcReportsController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public EnterpriseStoredProcReportsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET: api/reports/revenue-by-cashier (Stored Procedure sp_GetRevenueByCashier)
        [HttpGet("revenue-by-cashier")]
        public IActionResult GetRevenueByCashier()
        {
            var reportList = new List<EnterpriseCashierRevenueDto>();
            string connStr = _configuration.GetConnectionString("DefaultConnection")!;

            using var connection = new SqlConnection(connStr);
            using var command = new SqlCommand("sp_GetRevenueByCashier", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            try
            {
                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    reportList.Add(new EnterpriseCashierRevenueDto
                    {
                        CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                        TotalOrders = reader["TotalOrders"] != DBNull.Value ? Convert.ToInt32(reader["TotalOrders"]) : 0,
                        TotalRevenue = reader["TotalRevenue"] != DBNull.Value ? Convert.ToDecimal(reader["TotalRevenue"]) : 0m,
                        TotalPointsAwarded = reader["TotalPointsAwarded"] != DBNull.Value ? Convert.ToInt32(reader["TotalPointsAwarded"]) : 0
                    });
                }
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { success = false, message = "Lỗi thực thi sp_GetRevenueByCashier: " + ex.Message });
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                totalCashiers = reportList.Count,
                totalOrders = reportList.Sum(x => x.TotalOrders),
                grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
                data = reportList
            });
        }

        // GET: api/reports/revenue-by-date-range (Bai tap 3.1 - sp_GetRevenueByDateRange)
        [HttpGet("revenue-by-date-range")]
        public IActionResult GetRevenueByDateRange([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            DateTime start = (fromDate ?? DateTime.Today.AddDays(-30)).Date;
            DateTime end = (toDate ?? DateTime.Now).Date.AddDays(1).AddTicks(-1);
            if (start > end)
            {
                return BadRequest(new { success = false, message = "Ngày bắt đầu không được lớn hơn ngày kết thúc!" });
            }

            var reportList = new List<EnterpriseCashierRevenueDto>();
            string connStr = _configuration.GetConnectionString("DefaultConnection")!;

            using var connection = new SqlConnection(connStr);
            using var command = new SqlCommand("sp_GetRevenueByDateRange", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@FromDate", start);
            command.Parameters.AddWithValue("@ToDate", end);

            try
            {
                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    reportList.Add(new EnterpriseCashierRevenueDto
                    {
                        CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                        TotalOrders = reader["TotalOrders"] != DBNull.Value ? Convert.ToInt32(reader["TotalOrders"]) : 0,
                        TotalRevenue = reader["TotalRevenue"] != DBNull.Value ? Convert.ToDecimal(reader["TotalRevenue"]) : 0m,
                        TotalPointsAwarded = reader["TotalPointsAwarded"] != DBNull.Value ? Convert.ToInt32(reader["TotalPointsAwarded"]) : 0
                    });
                }
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { success = false, message = "Lỗi thực thi sp_GetRevenueByDateRange: " + ex.Message });
            }

            return Ok(new
            {
                success = true,
                fromDate = start.ToString("yyyy-MM-dd HH:mm:ss"),
                toDate = end.ToString("yyyy-MM-dd HH:mm:ss"),
                totalCashiers = reportList.Count,
                totalOrders = reportList.Sum(x => x.TotalOrders),
                grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
                data = reportList
            });
        }

        // GET: api/reports/top5-selling-products (Bai tap 3.2 - sp_GetTop5SellingProducts)
        [HttpGet("top5-selling-products")]
        public IActionResult GetTop5SellingProducts()
        {
            var list = new List<EnterpriseTopProductDto>();
            string connStr = _configuration.GetConnectionString("DefaultConnection")!;

            using var connection = new SqlConnection(connStr);
            using var command = new SqlCommand("sp_GetTop5SellingProducts", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            try
            {
                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new EnterpriseTopProductDto
                    {
                        ProductId = Convert.ToInt32(reader["ProductId"]),
                        Barcode = reader["Barcode"].ToString() ?? string.Empty,
                        ProductName = reader["ProductName"].ToString() ?? string.Empty,
                        SaleMode = reader["SaleMode"].ToString() ?? string.Empty,
                        UnitName = reader["UnitName"].ToString() ?? string.Empty,
                        TotalQuantitySold = reader["TotalQuantitySold"] != DBNull.Value ? Convert.ToDecimal(reader["TotalQuantitySold"]) : 0m,
                        TotalRevenue = reader["TotalRevenue"] != DBNull.Value ? Convert.ToDecimal(reader["TotalRevenue"]) : 0m
                    });
                }
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { success = false, message = "Lỗi thực thi sp_GetTop5SellingProducts: " + ex.Message });
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                bestSeller = list.Count > 0 ? $"{list[0].ProductName} ({list[0].TotalQuantitySold:0.###} {list[0].UnitName})" : "Chưa có dữ liệu bán hàng",
                data = list
            });
        }
    }
}
