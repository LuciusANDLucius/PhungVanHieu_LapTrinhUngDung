/*
 * Ho ten sinh vien: Phung Van Hieu
 * Ma sinh vien: 2414110192
 * Ngay tao: 26/12/2026
 * Mo ta: Controller ADO.NET thuan - Tra cuu ma vach sieu toc (Connected Mode),
 *        demo DataTable (Disconnected Mode) va cac Bai tap thuc hanh 2.1, 2.2
 */
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace MiniSupermarket.API.Controllers
{
    // DTO tra cuu san pham cho quay POS Moc Garden
    public class ProductLookupDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }

    // DTO thong ke so luong san pham theo nhom danh muc (Bai tap 2.2)
    public class CategoryProductCountDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int Total { get; set; }
    }

    [Route("api/ado-products")]
    [ApiController]
    public class AdoProductController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        // Constructor tiem IConfiguration de doc chuoi ket noi tu appsettings.json
        public AdoProductController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================================================
        // THAO TAC 1: TRA CUU THEO MA VACH (CONNECTED MODE - SQLDATAREADER)
        // GET: api/ado-products/barcode/8936001000011
        // =========================================================================
        [HttpGet("barcode/{barcode}")]
        public IActionResult GetProductByBarcode(string barcode)
        {
            // 1. Kiem tra tinh hop le cua tham so dau vao
            if (string.IsNullOrWhiteSpace(barcode))
            {
                return BadRequest(new { message = "MÃ£ váº¡ch khÃ´ng Ä‘Æ°á»£c Ä‘á»ƒ trá»‘ng!" });
            }

            // 2. Lay chuoi ket noi toi SQL Server
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            // 3. Su dung khoi using de dam bao SqlConnection luon duoc dong va giai phong
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // 4. Cau lenh SELECT co tham so hoa @Barcode chong SQL Injection
                string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                 FROM Products
                                 WHERE Barcode = @Barcode";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // 5. Gan gia tri an toan qua SqlParameter
                    command.Parameters.AddWithValue("@Barcode", barcode.Trim());

                    try
                    {
                        // 6. Mo ket noi vat ly toi SQL Server
                        connection.Open();

                        // 7. Khoi tao luong doc nhanh Forward-Only SqlDataReader
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            // 8. Doc ban ghi: reader.Read() tra ve true neu tim thay dong du lieu
                            if (reader.Read())
                            {
                                var productDto = new ProductLookupDto
                                {
                                    ProductId = Convert.ToInt32(reader["ProductId"]),
                                    Barcode = reader["Barcode"].ToString() ?? string.Empty,
                                    ProductName = reader["ProductName"].ToString() ?? string.Empty,
                                    Price = Convert.ToDecimal(reader["Price"]),
                                    StockQuantity = Convert.ToInt32(reader["StockQuantity"])
                                };

                                // Tra ve ma 200 OK kem du lieu san pham
                                return Ok(productDto);
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        // Bat loi neu ket noi CSDL gap su co
                        return StatusCode(500, new { message = "Lá»—i truy váº¥n SQL: " + ex.Message });
                    }
                }
            } // Ket thuc using, connection.Close() tu dong duoc thuc thi tai day

            // 9. Neu khong tim thay san pham nao khop ma vach -> Tra ve 404 Not Found
            return NotFound(new { message = $"KhÃ´ng tÃ¬m tháº¥y sáº£n pháº©m cÃ³ mÃ£ váº¡ch: {barcode}" });
        }

        // =========================================================================
        // THAO TAC 2: TAI DANH SACH LUU DEM (DISCONNECTED MODE - DATATABLE & ADAPTER)
        // GET: api/ado-products/disconnected-cache
        // =========================================================================
        [HttpGet("disconnected-cache")]
        public IActionResult GetProductsDisconnected()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            // 1. Khoi tao bang ao DataTable tren RAM
            DataTable productTable = new DataTable("CachedProducts");

            try
            {
                // 2. Mo ket noi va su dung SqlDataAdapter de nap du lieu
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                     FROM Products
                                     ORDER BY ProductId ASC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // 3. SqlDataAdapter lam cau noi giua Command va DataTable
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            // 4. Phuong thuc Fill(): Tu dong Open -> Doc du lieu do vao DataTable -> Tu dong Close
                            adapter.Fill(productTable);
                        }
                    }
                } // Tai day, ket noi CSDL DA DUOC DONG HOAN TOAN!
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { message = "Lá»—i náº¡p bá»™ nhá»› Ä‘á»‡m DataTable: " + ex.Message });
            }

            // 5. Thao tac doc lap tren bo nho RAM (Khong can ket noi toi SQL Server nua)
            var resultList = new List<ProductLookupDto>();

            foreach (DataRow row in productTable.Rows)
            {
                resultList.Add(new ProductLookupDto
                {
                    ProductId = Convert.ToInt32(row["ProductId"]),
                    Barcode = row["Barcode"].ToString() ?? string.Empty,
                    ProductName = row["ProductName"].ToString() ?? string.Empty,
                    Price = Convert.ToDecimal(row["Price"]),
                    StockQuantity = Convert.ToInt32(row["StockQuantity"])
                });
            }

            return Ok(new
            {
                totalLoaded = productTable.Rows.Count,
                cachedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                data = resultList
            });
        }

        // =========================================================================
        // BAI TAP 2.1: TRA CUU THEO NGUONG TON KHO CANH BAO (SQLDATAREADER + @MinStock)
        // GET: api/ado-products/filter-stock?minStock=20
        // =========================================================================
        [HttpGet("filter-stock")]
        public IActionResult FilterByStock([FromQuery] int minStock = 20)
        {
            if (minStock < 0)
            {
                return BadRequest(new { message = "NgÆ°á»¡ng tá»“n kho minStock khÃ´ng Ä‘Æ°á»£c Ã¢m!" });
            }

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            var lowStockItems = new List<ProductLookupDto>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                 FROM Products
                                 WHERE StockQuantity <= @MinStock
                                 ORDER BY StockQuantity ASC";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@MinStock", minStock);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lowStockItems.Add(new ProductLookupDto
                                {
                                    ProductId = Convert.ToInt32(reader["ProductId"]),
                                    Barcode = reader["Barcode"].ToString() ?? string.Empty,
                                    ProductName = reader["ProductName"].ToString() ?? string.Empty,
                                    Price = Convert.ToDecimal(reader["Price"]),
                                    StockQuantity = Convert.ToInt32(reader["StockQuantity"])
                                });
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new { message = "Lá»—i truy váº¥n lá»c tá»“n kho: " + ex.Message });
                    }
                }
            }

            return Ok(new
            {
                minStockThreshold = minStock,
                totalMatched = lowStockItems.Count,
                data = lowStockItems
            });
        }

        // =========================================================================
        // BAI TAP 2.2: DEM SO LUONG SAN PHAM THEO NHOM DANH MUC BANG DATATABLE
        // GET: api/ado-products/count-by-category
        // =========================================================================
        [HttpGet("count-by-category")]
        public IActionResult CountProductsByCategory()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            DataTable groupTable = new DataTable("CategoryProductCounts");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT p.CategoryId, c.CategoryName, COUNT(*) AS Total
                                     FROM Products p
                                     INNER JOIN Categories c ON p.CategoryId = c.CategoryId
                                     GROUP BY p.CategoryId, c.CategoryName
                                     ORDER BY Total DESC, p.CategoryId ASC";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(groupTable);
                    }
                }
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { message = "Lá»—i thá»‘ng kÃª nhÃ³m danh má»¥c: " + ex.Message });
            }

            var summary = new List<CategoryProductCountDto>();
            foreach (DataRow row in groupTable.Rows)
            {
                summary.Add(new CategoryProductCountDto
                {
                    CategoryId = Convert.ToInt32(row["CategoryId"]),
                    CategoryName = row["CategoryName"].ToString() ?? string.Empty,
                    Total = Convert.ToInt32(row["Total"])
                });
            }

            return Ok(new
            {
                totalCategoriesWithProducts = summary.Count,
                totalProducts = summary.Sum(x => x.Total),
                data = summary
            });
        }
    }
}
