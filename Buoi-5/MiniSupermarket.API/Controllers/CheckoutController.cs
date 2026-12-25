/*
 * Ho ten sinh vien: Phung Van Hieu
 * Ma sinh vien: 2414110192
 * Ngay tao: 26/12/2026
 * Mo ta: API Thanh toan POS da bang duoc bao ve boi SqlTransaction (ACID)
 *        va Bai tap mo rong: Huy don hang & Hoan tra ton kho
 */
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CheckoutController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        // Tiem IConfiguration de doc chuoi ket noi CSDL
        public CheckoutController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================================================
        // POST: api/checkout
        // Chuc nang: Thanh toan hoa don, tru ton kho va tich diem trong 1 Transaction
        // =========================================================================
        [HttpPost]
        public IActionResult ProcessCheckout([FromBody] CheckoutRequestDto request)
        {
            // 1. Kiem tra tinh hop le cua gio hang
            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Giá» hÃ ng rá»—ng, khÃ´ng thá»ƒ tiáº¿n hÃ nh thanh toÃ¡n!" });
            }

            if (string.IsNullOrWhiteSpace(request.CashierUsername))
            {
                return BadRequest(new { message = "Thiáº¿u thÃ´ng tin tÃ i khoáº£n thu ngÃ¢n láº­p hÃ³a Ä‘Æ¡n!" });
            }

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // 2. KHOI TAO TRANSACTION (Bat dau phien giao dich khep kin bao ve ACID)
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    // Xac dinh CustomerId (ho tro truyen CustomerId truc tiep hoac CustomerPhone, mac dinh = 15)
                    int resolvedCustomerId = request.CustomerId;
                    if (resolvedCustomerId <= 0 && !string.IsNullOrWhiteSpace(request.CustomerPhone))
                    {
                        const string findCustomerSql = "SELECT CustomerId FROM Customers WHERE PhoneNumber = @Phone";
                        using (SqlCommand cmdFindCustomer = new SqlCommand(findCustomerSql, connection, transaction))
                        {
                            cmdFindCustomer.Parameters.AddWithValue("@Phone", request.CustomerPhone.Trim());
                            object? foundId = cmdFindCustomer.ExecuteScalar();
                            if (foundId != null && foundId != DBNull.Value)
                            {
                                resolvedCustomerId = Convert.ToInt32(foundId);
                            }
                        }
                    }

                    if (resolvedCustomerId <= 0)
                    {
                        resolvedCustomerId = 15; // Khach vang lai mac dinh
                    }

                    // Tinh toan tong tien, tong so luong va diem thuong tich luy
                    decimal finalAmount = request.Items.Sum(i => i.Quantity * i.UnitPrice);
                    int totalItems = request.Items.Sum(i => i.Quantity);

                    // Quy tac tich diem sieu thi: Cu moi 10.000d mua hang duoc tang 1 diem thuong
                    int rewardPoints = (int)(finalAmount / 10000);

                    // Sinh ma hoa don theo cau truc: HD-YYYYMMDD-XXXX (4 ky tu ngau nhien)
                    string orderCode = $"HD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}";

                    // =============================================================
                    // BUOC 1: TAO HOA DON TONG THE TRONG BANG Orders
                    // Su dung OUTPUT INSERTED.OrderId de lay ve gia tri khoa chinh vua tu dong tang
                    // =============================================================
                    string insertOrderSql = @"
                        INSERT INTO Orders (OrderCode, CreatedDate, CashierUsername, CustomerId, TotalItems, FinalAmount, RewardPoints)
                        OUTPUT INSERTED.OrderId
                        VALUES (@OrderCode, GETDATE(), @CashierUsername, @CustomerId, @TotalItems, @FinalAmount, @RewardPoints)";

                    int orderId = 0;
                    using (SqlCommand cmdOrder = new SqlCommand(insertOrderSql, connection, transaction))
                    {
                        cmdOrder.Parameters.AddWithValue("@OrderCode", orderCode);
                        cmdOrder.Parameters.AddWithValue("@CashierUsername", request.CashierUsername.Trim());
                        cmdOrder.Parameters.AddWithValue("@CustomerId", resolvedCustomerId);
                        cmdOrder.Parameters.AddWithValue("@TotalItems", totalItems);
                        cmdOrder.Parameters.AddWithValue("@FinalAmount", finalAmount);
                        cmdOrder.Parameters.AddWithValue("@RewardPoints", rewardPoints);

                        orderId = (int)cmdOrder.ExecuteScalar();
                    }

                    // =============================================================
                    // BUOC 2 & 3: XU LY TUNG MON HANG (KIEM TRA, LUU CHI TIET VA TRU TON KHO)
                    // =============================================================
                    foreach (var item in request.Items)
                    {
                        if (item.Quantity <= 0)
                        {
                            throw new InvalidOperationException($"Sá»‘ lÆ°á»£ng mua cá»§a sáº£n pháº©m ID {item.ProductId} pháº£i lá»›n hÆ¡n 0!");
                        }

                        // 3.1. Kiem tra so luong ton kho thuc te truoc khi tru
                        string checkStockSql = "SELECT StockQuantity, ProductName FROM Products WHERE ProductId = @ProductId";
                        int currentStock = 0;
                        string productName = string.Empty;

                        using (SqlCommand cmdCheck = new SqlCommand(checkStockSql, connection, transaction))
                        {
                            cmdCheck.Parameters.AddWithValue("@ProductId", item.ProductId);

                            using (SqlDataReader reader = cmdCheck.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    throw new InvalidOperationException($"KhÃ´ng tÃ¬m tháº¥y sáº£n pháº©m cÃ³ ID: {item.ProductId}");
                                }
                                currentStock = Convert.ToInt32(reader["StockQuantity"]);
                                productName = reader["ProductName"].ToString() ?? string.Empty;
                            }
                        }

                        // 3.2. DIEM KIEM SOAT LOGIC: Neu so luong mua vuot qua ton kho -> Kich hoat Exception
                        if (currentStock < item.Quantity)
                        {
                            throw new InvalidOperationException(
                                $"Sáº£n pháº©m '{productName}' (ID: {item.ProductId}) khÃ´ng Ä‘á»§ tá»“n kho! " +
                                $"(Tá»“n kho thá»±c táº¿: {currentStock}, Sá»‘ lÆ°á»£ng yÃªu cáº§u mua: {item.Quantity})");
                        }

                        // 3.3. Them dong chi tiet vao bang OrderDetails
                        string insertDetailSql = @"
                            INSERT INTO OrderDetails (OrderId, ProductId, Quantity, UnitPrice, LineTotal)
                            VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice, @LineTotal)";

                        using (SqlCommand cmdDetail = new SqlCommand(insertDetailSql, connection, transaction))
                        {
                            cmdDetail.Parameters.AddWithValue("@OrderId", orderId);
                            cmdDetail.Parameters.AddWithValue("@ProductId", item.ProductId);
                            cmdDetail.Parameters.AddWithValue("@Quantity", item.Quantity);
                            cmdDetail.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                            cmdDetail.Parameters.AddWithValue("@LineTotal", item.Quantity * item.UnitPrice);
                            cmdDetail.ExecuteNonQuery();
                        }

                        // 3.4. Khau tru so luong ton kho trong bang Products
                        string updateStockSql = @"
                            UPDATE Products
                            SET StockQuantity = StockQuantity - @Qty
                            WHERE ProductId = @ProductId";

                        using (SqlCommand cmdStock = new SqlCommand(updateStockSql, connection, transaction))
                        {
                            cmdStock.Parameters.AddWithValue("@Qty", item.Quantity);
                            cmdStock.Parameters.AddWithValue("@ProductId", item.ProductId);
                            cmdStock.ExecuteNonQuery();
                        }
                    }

                    // =============================================================
                    // BUOC 4: CONG DIEM TICH LUY CHO KHACH HANG TRONG BANG Customers
                    // =============================================================
                    if (rewardPoints > 0)
                    {
                        string updatePointsSql = @"
                            UPDATE Customers
                            SET RewardPoints = RewardPoints + @Points
                            WHERE CustomerId = @CustomerId";

                        using (SqlCommand cmdCustomer = new SqlCommand(updatePointsSql, connection, transaction))
                        {
                            cmdCustomer.Parameters.AddWithValue("@Points", rewardPoints);
                            cmdCustomer.Parameters.AddWithValue("@CustomerId", resolvedCustomerId);
                            cmdCustomer.ExecuteNonQuery();
                        }
                    }

                    // =============================================================
                    // BUOC 5: XAC NHAN LUU VINH VIEN TOAN BO THAO TAC (COMMIT)
                    // =============================================================
                    transaction.Commit();

                    return Ok(new
                    {
                        success = true,
                        message = "Thanh toÃ¡n hÃ³a Ä‘Æ¡n POS thÃ nh cÃ´ng!",
                        orderId = orderId,
                        orderCode = orderCode,
                        totalItems = totalItems,
                        finalAmount = finalAmount,
                        rewardPointsAdded = rewardPoints
                    });
                }
                catch (Exception ex)
                {
                    // =============================================================
                    // BUOC 6: HOAN TAC TOAN BO DU LIEU SACH SE KHI CO BAT KY LOI NAO (ROLLBACK)
                    // =============================================================
                    try
                    {
                        transaction.Rollback();
                    }
                    catch (Exception rollbackEx)
                    {
                        return StatusCode(500, new
                        {
                            success = false,
                            message = "Lá»—i nghiÃªm trá»ng khi thá»±c thi Rollback: " + rollbackEx.Message
                        });
                    }

                    return BadRequest(new
                    {
                        success = false,
                        message = "Giao dá»‹ch thanh toÃ¡n bá»‹ há»§y vÃ  Ä‘Ã£ Ä‘Æ°á»£c Rollback an toÃ n!",
                        errorDetail = ex.Message
                    });
                }
            }
        }

        // =========================================================================
        // BAI TAP MO RONG TIET 5: HUY DON HANG BAN LE & HOAN TRA TON KHO (ACID)
        // DELETE: api/checkout/cancel/{orderId}
        // =========================================================================
        [HttpDelete("cancel/{orderId:int}")]
        public IActionResult CancelOrder(int orderId)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    // 1. Kiem tra hoa don va lay thong tin khach hang, diem thuong
                    string getOrderSql = "SELECT CustomerId, RewardPoints, OrderCode FROM Orders WHERE OrderId = @OrderId";
                    int customerId = 0;
                    int pointsToDeduct = 0;
                    string orderCode = string.Empty;

                    using (SqlCommand cmdGet = new SqlCommand(getOrderSql, connection, transaction))
                    {
                        cmdGet.Parameters.AddWithValue("@OrderId", orderId);
                        using (SqlDataReader reader = cmdGet.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                throw new InvalidOperationException($"KhÃ´ng tÃ¬m tháº¥y hÃ³a Ä‘Æ¡n ID = {orderId} Ä‘á»ƒ há»§y!");
                            }
                            customerId = Convert.ToInt32(reader["CustomerId"]);
                            pointsToDeduct = Convert.ToInt32(reader["RewardPoints"]);
                            orderCode = reader["OrderCode"].ToString() ?? string.Empty;
                        }
                    }

                    // 2. Lay danh sach san pham da mua de hoan tra kho
                    var itemsToRestore = new List<(int ProductId, int Quantity)>();
                    string getDetailsSql = "SELECT ProductId, Quantity FROM OrderDetails WHERE OrderId = @OrderId";

                    using (SqlCommand cmdDetails = new SqlCommand(getDetailsSql, connection, transaction))
                    {
                        cmdDetails.Parameters.AddWithValue("@OrderId", orderId);
                        using (SqlDataReader reader = cmdDetails.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                itemsToRestore.Add((
                                    Convert.ToInt32(reader["ProductId"]),
                                    Convert.ToInt32(reader["Quantity"])
                                ));
                            }
                        }
                    }

                    // 3. Hoan tra ton kho trong bang Products
                    foreach (var item in itemsToRestore)
                    {
                        string restoreStockSql = @"
                            UPDATE Products
                            SET StockQuantity = StockQuantity + @Qty
                            WHERE ProductId = @ProductId";

                        using (SqlCommand cmdRestore = new SqlCommand(restoreStockSql, connection, transaction))
                        {
                            cmdRestore.Parameters.AddWithValue("@Qty", item.Quantity);
                            cmdRestore.Parameters.AddWithValue("@ProductId", item.ProductId);
                            cmdRestore.ExecuteNonQuery();
                        }
                    }

                    // 4. Khau tru diem thuong da tich cua khach hang
                    if (pointsToDeduct > 0)
                    {
                        string deductPointsSql = @"
                            UPDATE Customers
                            SET RewardPoints = CASE
                                WHEN RewardPoints >= @Pts THEN RewardPoints - @Pts
                                ELSE 0
                            END
                            WHERE CustomerId = @CustomerId";

                        using (SqlCommand cmdDeduct = new SqlCommand(deductPointsSql, connection, transaction))
                        {
                            cmdDeduct.Parameters.AddWithValue("@Pts", pointsToDeduct);
                            cmdDeduct.Parameters.AddWithValue("@CustomerId", customerId);
                            cmdDeduct.ExecuteNonQuery();
                        }
                    }

                    // 5. Xoa chi tiet hoa don truoc (tranh vi pham rang buoc khoa ngoai)
                    string deleteDetailsSql = "DELETE FROM OrderDetails WHERE OrderId = @OrderId";
                    using (SqlCommand cmdDelDetails = new SqlCommand(deleteDetailsSql, connection, transaction))
                    {
                        cmdDelDetails.Parameters.AddWithValue("@OrderId", orderId);
                        cmdDelDetails.ExecuteNonQuery();
                    }

                    // 6. Xoa hoa don tong trong bang Orders
                    string deleteOrderSql = "DELETE FROM Orders WHERE OrderId = @OrderId";
                    using (SqlCommand cmdDelOrder = new SqlCommand(deleteOrderSql, connection, transaction))
                    {
                        cmdDelOrder.Parameters.AddWithValue("@OrderId", orderId);
                        cmdDelOrder.ExecuteNonQuery();
                    }

                    // 7. Xac nhan luu vinh vien (Commit)
                    transaction.Commit();

                    return Ok(new
                    {
                        success = true,
                        orderId,
                        orderCode,
                        restoredItemLines = itemsToRestore.Count,
                        message = $"ÄÃ£ há»§y thÃ nh cÃ´ng hÃ³a Ä‘Æ¡n #{orderId} ({orderCode}) vÃ  hoÃ n tráº£ toÃ n bá»™ tá»“n kho vÃ o CSDL!"
                    });
                }
                catch (Exception ex)
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch { }

                    return BadRequest(new
                    {
                        success = false,
                        message = "Há»§y hÃ³a Ä‘Æ¡n tháº¥t báº¡i, giao dá»‹ch Ä‘Ã£ Ä‘Æ°á»£c Rollback!",
                        errorDetail = ex.Message
                    });
                }
            }
        }

        // =========================================================================
        // GET: api/checkout/recent-orders (Ho tro WinForms tra cuu nhanh hoa don vua lap)
        // =========================================================================
        [HttpGet("recent-orders")]
        public IActionResult GetRecentOrders()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            var orders = new List<object>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                const string sql = @"
                    SELECT TOP 25 o.OrderId, o.OrderCode, o.CreatedDate, o.CashierUsername,
                           o.CustomerId, ISNULL(c.CustomerName, N'KhÃ¡ch láº»') AS CustomerName,
                           o.TotalItems, o.FinalAmount, o.RewardPoints
                    FROM Orders o
                    LEFT JOIN Customers c ON o.CustomerId = c.CustomerId
                    ORDER BY o.OrderId DESC";

                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                orders.Add(new
                                {
                                    OrderId = Convert.ToInt32(reader["OrderId"]),
                                    OrderCode = reader["OrderCode"].ToString() ?? string.Empty,
                                    CreatedDate = Convert.ToDateTime(reader["CreatedDate"]).ToString("dd/MM/yyyy HH:mm"),
                                    CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                                    CustomerId = Convert.ToInt32(reader["CustomerId"]),
                                    CustomerName = reader["CustomerName"].ToString() ?? string.Empty,
                                    TotalItems = Convert.ToInt32(reader["TotalItems"]),
                                    FinalAmount = Convert.ToDecimal(reader["FinalAmount"]),
                                    RewardPoints = Convert.ToInt32(reader["RewardPoints"])
                                });
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new { message = "Lá»—i Ä‘á»c danh sÃ¡ch hÃ³a Ä‘Æ¡n: " + ex.Message });
                    }
                }
            }

            return Ok(orders);
        }
    }
}
