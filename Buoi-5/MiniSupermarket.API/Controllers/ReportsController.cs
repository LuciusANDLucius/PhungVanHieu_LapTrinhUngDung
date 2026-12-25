/*
 * Ho ten sinh vien: Phung Van Hieu
 * Ma sinh vien: 2414110192
 * Ngay tao: 26/12/2026
 * Mo ta: Controller ADO.NET thuc thi Stored Procedure xuat bao cao ca ban & Top san pham
 */
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;
using System.Data;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        // Dependency Injection lay chuoi ket noi tu appsettings.json
        public ReportsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================================================
        // GET: api/reports/revenue-by-cashier
        // Chuc nang: Goi Stored Procedure sp_GetRevenueByCashier qua SqlDataReader
        // =========================================================================
        [HttpGet("revenue-by-cashier")]
        public IActionResult GetRevenueByCashier()
        {
            var reportList = new List<CashierRevenueDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            // 1. Khoi tao SqlConnection trong khoi using dam bao tu dong dong ket noi
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // 2. Gan CommandText la CHINH XAC ten Stored Procedure tren SQL Server
                using (SqlCommand command = new SqlCommand("sp_GetRevenueByCashier", connection))
                {
                    // 3. DIEM KHOA HOC QUAN TRONG: Thiet lap CommandType la StoredProcedure
                    command.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        // 4. Mo ket noi vat ly toi SQL Server
                        connection.Open();

                        // 5. Thuc thi bang ExecuteReader(): Nhan ve luong du lieu forward-only
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            // 6. Vong lap doc tung dong ket qua cua Stored Procedure
                            while (reader.Read())
                            {
                                var item = new CashierRevenueDto
                                {
                                    CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                                    TotalOrders = reader["TotalOrders"] != DBNull.Value
                                        ? Convert.ToInt32(reader["TotalOrders"])
                                        : 0,
                                    TotalRevenue = reader["TotalRevenue"] != DBNull.Value
                                        ? Convert.ToDecimal(reader["TotalRevenue"])
                                        : 0m,
                                    TotalPointsAwarded = reader["TotalPointsAwarded"] != DBNull.Value
                                        ? Convert.ToInt32(reader["TotalPointsAwarded"])
                                        : 0
                                };

                                reportList.Add(item);
                            }
                        } // reader tu dong Close() tai day
                    }
                    catch (SqlException ex)
                    {
                        // Bat loi neu quen tao Stored Procedure tren CSDL hoac sai chuoi ket noi
                        return StatusCode(500, new
                        {
                            success = false,
                            message = "Lá»—i thá»±c thi Stored Procedure trÃªn SQL Server: " + ex.Message
                        });
                    }
                }
            } // connection tu dong Close() va Dispose() tai day

            // 7. Tra ve ma 200 OK kem danh sach bao cao da tong hop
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

        // =========================================================================
        // BAI TAP 3.1: Goi Stored Procedure sp_GetRevenueByDateRange (@FromDate, @ToDate)
        // GET: api/reports/revenue-by-date-range?fromDate=2026-12-01&toDate=2026-12-31
        // =========================================================================
        [HttpGet("revenue-by-date-range")]
        public IActionResult GetRevenueByDateRange([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            DateTime start = (fromDate ?? new DateTime(2026, 12, 1)).Date;
            DateTime end = (toDate ?? DateTime.Now).Date.AddDays(1).AddTicks(-1);

            if (start > end)
            {
                return BadRequest(new { success = false, message = "NgÃ y báº¯t Ä‘áº§u khÃ´ng Ä‘Æ°á»£c lá»›n hÆ¡n ngÃ y káº¿t thÃºc!" });
            }

            var reportList = new List<CashierRevenueDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("sp_GetRevenueByDateRange", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@FromDate", start);
                command.Parameters.AddWithValue("@ToDate", end);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            reportList.Add(new CashierRevenueDto
                            {
                                CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                                TotalOrders = reader["TotalOrders"] != DBNull.Value
                                    ? Convert.ToInt32(reader["TotalOrders"])
                                    : 0,
                                TotalRevenue = reader["TotalRevenue"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["TotalRevenue"])
                                    : 0m,
                                TotalPointsAwarded = reader["TotalPointsAwarded"] != DBNull.Value
                                    ? Convert.ToInt32(reader["TotalPointsAwarded"])
                                    : 0
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Lá»—i thá»±c thi sp_GetRevenueByDateRange: " + ex.Message
                    });
                }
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

        // =========================================================================
        // BAI TAP 3.2: Goi Stored Procedure sp_GetTop5SellingProducts phuc vu Dashboard
        // GET: api/reports/top5-selling-products
        // =========================================================================
        [HttpGet("top5-selling-products")]
        public IActionResult GetTop5SellingProducts()
        {
            var topProducts = new List<TopSellingProductDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("sp_GetTop5SellingProducts", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            topProducts.Add(new TopSellingProductDto
                            {
                                ProductId = Convert.ToInt32(reader["ProductId"]),
                                Barcode = reader["Barcode"].ToString() ?? string.Empty,
                                ProductName = reader["ProductName"].ToString() ?? string.Empty,
                                TotalQuantitySold = reader["TotalQuantitySold"] != DBNull.Value
                                    ? Convert.ToInt32(reader["TotalQuantitySold"])
                                    : 0,
                                TotalRevenue = reader["TotalRevenue"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["TotalRevenue"])
                                    : 0m
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Lá»—i thá»±c thi sp_GetTop5SellingProducts: " + ex.Message
                    });
                }
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                bestSeller = topProducts.Count > 0
                    ? $"{topProducts[0].ProductName} ({topProducts[0].TotalQuantitySold} SP)"
                    : "ChÆ°a cÃ³ dá»¯ liá»‡u bÃ¡n hÃ ng",
                data = topProducts
            });
        }
    }
}
