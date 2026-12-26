/*
 * Ho ten sinh vien: Phung Van Hieu
 * Ma sinh vien: 2124110192
 * Mo ta: Quay POS Kep (PrePacked quet tem Serial + BulkByWeight can Kg) boc trong ADO.NET SqlTransaction,
 *        API Truy xuat Nguon goc QR cong khai cho Khach hang & Bao cao Tong hop
 */
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MocGarden.API.Data;
using MocGarden.API.Models;

namespace MocGarden.API.Controllers
{
    [Route("api")]
    [ApiController]
    public class PosAndTraceController : ControllerBase
    {
        private readonly MocGardenDbContext _db;
        private readonly IConfiguration _config;

        public PosAndTraceController(MocGardenDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        // =========================================================================
        // 1. QUET MA TAI QUAY THU NGAN POS (TU DONG NHAN DIEN TEM SERIAL PREPACKED HOAC LO KE HANG CAN)
        // =========================================================================
        [HttpGet("pos/scan/{code}")]
        [Authorize(Roles = "Cashier,Admin")]
        public async Task<IActionResult> ScanItemAtPos(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return BadRequest(new { message = "Mã quét không được để trống!" });
            }

            string clean = code.Trim();

            // BUOC A: Kiem tra xem co phai Tem Serial cua hang dong goi san (PrePacked) khong (VD: MG-VG01-0003)
            var stamp = await _db.PackageStamps
                .Include(s => s.Batch)
                .ThenInclude(b => b!.Product)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StampCode == clean);

            if (stamp != null && stamp.Batch != null && stamp.Batch.Product != null)
            {
                var b = stamp.Batch;
                var p = b.Product;

                if (b.ApprovalStatus == DomainConstants.BatchRecalled || stamp.Status == "Recalled_Or_Disposed" || b.ExpiryDate.Date < DateTime.Today)
                {
                    return BadRequest(new
                    {
                        locked = true,
                        alertType = "EXPIRED_OR_RECALLED",
                        message = $"[KHÓA BÁN TỰ ĐỘNG]: Lô '{b.BatchCode}' ({p.ProductName}) đã HẾT HẠN ({b.ExpiryDate:dd/MM/yyyy}) hoặc ĐÃ BỊ THU HỒI! Vui lòng tách riêng sản phẩm khỏi quầy!"
                    });
                }

                if (stamp.Status == "Sold")
                {
                    return BadRequest(new
                    {
                        locked = true,
                        alertType = "STAMP_ALREADY_SOLD",
                        message = $"[CẢNH BÁO CHỐNG GIẢ TEM]: Tem Serial '{stamp.StampCode}' ĐÃ ĐƯỢC THANH TOÁN trước đó lúc {stamp.SoldAt:dd/MM/yyyy HH:mm}! Không thể bán lại!"
                    });
                }

                if (b.ApprovalStatus != DomainConstants.BatchApproved || string.IsNullOrEmpty(b.DigitalStampHash))
                {
                    return BadRequest(new { locked = true, message = "Lô hàng chưa có Dấu mộc số QC!" });
                }

                return Ok(new
                {
                    scanKind = "PrePacked_Stamp",
                    stampCode = stamp.StampCode,
                    batchId = b.BatchId,
                    batchCode = b.BatchCode,
                    productId = p.ProductId,
                    productName = p.ProductName,
                    saleMode = p.SaleMode,
                    unitName = p.UnitName,
                    unitPrice = p.Price,
                    sourceType = b.SourceType,
                    pluCode = b.PluCode ?? p.PluCode,
                    expiryDate = b.ExpiryDate.ToString("dd/MM/yyyy"),
                    availableTier1Qty = b.Tier1Qty,
                    defaultQuantity = 1m
                });
            }

            // BUOC B: Kiem tra xem co phai Ma Lo hang (LOT-...) hoac SKU Barcode / Ma PLU tren ke Tang 1 khong
            var candidateBatches = await _db.Batches
                .Include(b => b.Product)
                .AsNoTracking()
                .Where(b => b.BatchCode == clean
                            || (b.Product != null && (b.Product.SkuBarcode == clean || b.Product.PluCode == clean))
                            || b.PluCode == clean)
                .OrderBy(b => b.ExpiryDate) // Uu tien lo FEFO het han som nhat tren ke Tang 1
                .ToListAsync();

            if (candidateBatches.Count == 0)
            {
                return NotFound(new { message = $"Không tìm thấy Tem Serial, Mã Lô, Barcode hay Mã PLU '{clean}'!" });
            }

            // Neu quet dich danh 1 BatchCode da het han / thu hoi -> Khoa ban ngay va canh bao do!
            var exactBatch = candidateBatches.FirstOrDefault(b => string.Equals(b.BatchCode, clean, StringComparison.OrdinalIgnoreCase));
            if (exactBatch != null)
            {
                if (exactBatch.ApprovalStatus == DomainConstants.BatchRecalled || exactBatch.ExpiryDate.Date < DateTime.Today)
                {
                    return BadRequest(new
                    {
                        locked = true,
                        alertType = "EXPIRED_OR_RECALLED",
                        message = $"[KHÓA BÁN TỰ ĐỘNG]: Lô hàng '{exactBatch.BatchCode}' đã HẾT HẠN SỬ DỤNG ({exactBatch.ExpiryDate:dd/MM/yyyy}) hoặc BỊ THU HỒI!"
                    });
                }

                if (exactBatch.ApprovalStatus != DomainConstants.BatchApproved || string.IsNullOrEmpty(exactBatch.DigitalStampHash))
                {
                    return BadRequest(new { locked = true, message = $"Lô '{exactBatch.BatchCode}' chưa được QC đóng Dấu mộc số!" });
                }

                if (exactBatch.Tier1Qty <= 0)
                {
                    return BadRequest(new { message = $"Lô '{exactBatch.BatchCode}' hiện không còn tồn trên Kệ Tầng 1 (Tồn Tầng 2: {exactBatch.Tier2Qty:0.###} - cần Thủ kho xuất FEFO xuống Tầng 1)!" });
                }

                var prod = exactBatch.Product!;
                return Ok(new
                {
                    scanKind = "Batch_FEFO",
                    stampCode = (string?)null,
                    batchId = exactBatch.BatchId,
                    batchCode = exactBatch.BatchCode,
                    productId = prod.ProductId,
                    productName = prod.ProductName,
                    saleMode = prod.SaleMode,
                    unitName = prod.UnitName,
                    unitPrice = prod.Price,
                    sourceType = exactBatch.SourceType,
                    pluCode = exactBatch.PluCode ?? prod.PluCode,
                    expiryDate = exactBatch.ExpiryDate.ToString("dd/MM/yyyy"),
                    availableTier1Qty = exactBatch.Tier1Qty,
                    defaultQuantity = prod.SaleMode == DomainConstants.SaleBulkByWeight ? 1.000m : 1m
                });
            }

            // Neu quet theo SKU / PLU -> Chon lo Approved con han & con ton Tang 1 som nhat (FEFO)
            var fefoBatch = candidateBatches.FirstOrDefault(b =>
                b.ApprovalStatus == DomainConstants.BatchApproved
                && !string.IsNullOrEmpty(b.DigitalStampHash)
                && b.ExpiryDate.Date >= DateTime.Today
                && b.Tier1Qty > 0);

            if (fefoBatch == null)
            {
                return BadRequest(new
                {
                    locked = true,
                    message = "Sản phẩm này hiện không có lô hàng nào còn hạn / còn tồn trên Quầy bán lẻ Tầng 1!"
                });
            }

            var pInfo = fefoBatch.Product!;
            return Ok(new
            {
                scanKind = "SKU_Or_PLU_FEFO",
                stampCode = (string?)null,
                batchId = fefoBatch.BatchId,
                batchCode = fefoBatch.BatchCode,
                productId = pInfo.ProductId,
                productName = pInfo.ProductName,
                saleMode = pInfo.SaleMode,
                unitName = pInfo.UnitName,
                unitPrice = pInfo.Price,
                sourceType = fefoBatch.SourceType,
                pluCode = fefoBatch.PluCode ?? pInfo.PluCode,
                expiryDate = fefoBatch.ExpiryDate.ToString("dd/MM/yyyy"),
                availableTier1Qty = fefoBatch.Tier1Qty,
                defaultQuantity = pInfo.SaleMode == DomainConstants.SaleBulkByWeight ? 1.000m : 1m
            });
        }

        // =========================================================================
        // 2. THANH TOAN POS DA TANG BOC TRONG ADO.NET SQLTRANSACTION (CHUAN ACID)
        // =========================================================================
        [HttpPost("pos/checkout")]
        [Authorize(Roles = "Cashier")]
        public IActionResult CheckoutPosWithTransaction([FromBody] EnterprisePosCheckoutDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { success = false, message = "Giỏ hàng POS đang rỗng!" });
            }

            string cashier = User.Identity?.Name ?? (string.IsNullOrWhiteSpace(request.CashierUsername) ? "cashier01" : request.CashierUsername.Trim());
            string connStr = _config.GetConnectionString("DefaultConnection")!;

            using var connection = new SqlConnection(connStr);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                int customerId = request.CustomerId;
                if (customerId <= 0 && !string.IsNullOrWhiteSpace(request.CustomerPhone))
                {
                    using var cmdCust = new SqlCommand("SELECT CustomerId FROM Customers WHERE PhoneNumber = @Phone", connection, transaction);
                    cmdCust.Parameters.AddWithValue("@Phone", request.CustomerPhone.Trim());
                    object? cid = cmdCust.ExecuteScalar();
                    if (cid != null && cid != DBNull.Value) customerId = Convert.ToInt32(cid);
                }
                if (customerId <= 0) customerId = 15; // Khach vang lai

                decimal finalAmount = Math.Round(request.Items.Sum(i => i.Quantity * i.UnitPrice), 0);
                int rewardPoints = (int)(finalAmount / 10000m);
                string orderCode = $"HD-MG-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpperInvariant()}";

                // Buoc 1: Tao Orders voi OUTPUT INSERTED.OrderId
                const string insertOrderSql = @"
                    INSERT INTO Orders (OrderCode, CreatedDate, CustomerId, CashierUsername, TotalLines, FinalAmount, RewardPoints)
                    OUTPUT INSERTED.OrderId
                    VALUES (@OrderCode, GETDATE(), @CustomerId, @Cashier, @Lines, @Amount, @Points)";

                int orderId;
                using (var cmdOrder = new SqlCommand(insertOrderSql, connection, transaction))
                {
                    cmdOrder.Parameters.AddWithValue("@OrderCode", orderCode);
                    cmdOrder.Parameters.AddWithValue("@CustomerId", customerId);
                    cmdOrder.Parameters.AddWithValue("@Cashier", cashier);
                    cmdOrder.Parameters.AddWithValue("@Lines", request.Items.Count);
                    cmdOrder.Parameters.AddWithValue("@Amount", finalAmount);
                    cmdOrder.Parameters.AddWithValue("@Points", rewardPoints);
                    orderId = (int)cmdOrder.ExecuteScalar();
                }

                // Buoc 2: Kiem tra & Tru ton Tang 1 cua tung Lo + Danh dau Tem Serial da ban + Ghi lich su kho
                foreach (var item in request.Items)
                {
                    if (item.Quantity <= 0)
                    {
                        throw new InvalidOperationException("Số lượng / trọng lượng mua phải lớn hơn 0!");
                    }

                    const string checkBatchSql = @"
                        SELECT BatchCode, Tier1Qty, ExpiryDate, ApprovalStatus, DigitalStampHash
                        FROM Batches WHERE BatchId = @BatchId";

                    string batchCode;
                    decimal tier1Qty;
                    DateTime expiryDate;
                    string approvalStatus;
                    string? stampHash;

                    using (var cmdBatch = new SqlCommand(checkBatchSql, connection, transaction))
                    {
                        cmdBatch.Parameters.AddWithValue("@BatchId", item.BatchId);
                        using var reader = cmdBatch.ExecuteReader();
                        if (!reader.Read())
                            throw new InvalidOperationException($"Không tìm thấy Lô hàng ID = {item.BatchId}!");

                        batchCode = reader["BatchCode"].ToString() ?? "";
                        tier1Qty = Convert.ToDecimal(reader["Tier1Qty"]);
                        expiryDate = Convert.ToDateTime(reader["ExpiryDate"]);
                        approvalStatus = reader["ApprovalStatus"].ToString() ?? "";
                        stampHash = reader["DigitalStampHash"] == DBNull.Value ? null : reader["DigitalStampHash"].ToString();
                    }

                    if (approvalStatus != DomainConstants.BatchApproved || string.IsNullOrEmpty(stampHash))
                    {
                        throw new InvalidOperationException($"Lô '{batchCode}' chưa có Dấu mộc số hợp lệ hoặc đã bị thu hồi!");
                    }

                    if (expiryDate.Date < DateTime.Today)
                    {
                        throw new InvalidOperationException($"Lô '{batchCode}' đã hết hạn sử dụng ({expiryDate:dd/MM/yyyy}) - Hệ thống tự động khóa bán!");
                    }

                    if (tier1Qty < item.Quantity)
                    {
                        throw new InvalidOperationException($"Tồn kệ Tầng 1 của lô '{batchCode}' không đủ (Còn: {tier1Qty:0.###}, Mua: {item.Quantity:0.###})!");
                    }

                    // Neu co Tem Serial (PrePacked) -> Kiem tra va khoa tem sang trang thai 'Sold'
                    if (!string.IsNullOrWhiteSpace(item.StampCode))
                    {
                        const string checkStampSql = "SELECT Status FROM PackageStamps WHERE StampCode = @StampCode AND BatchId = @BatchId";
                        using var cmdCheckStamp = new SqlCommand(checkStampSql, connection, transaction);
                        cmdCheckStamp.Parameters.AddWithValue("@StampCode", item.StampCode.Trim());
                        cmdCheckStamp.Parameters.AddWithValue("@BatchId", item.BatchId);
                        object? stObj = cmdCheckStamp.ExecuteScalar();
                        if (stObj == null)
                        {
                            throw new InvalidOperationException($"Mã tem Serial '{item.StampCode}' không thuộc lô '{batchCode}'!");
                        }
                        string stStatus = stObj.ToString() ?? "";
                        if (stStatus == "Sold" || stStatus == "Recalled_Or_Disposed")
                        {
                            throw new InvalidOperationException($"Mã tem Serial '{item.StampCode}' đã bán hoặc đã bị hủy ({stStatus})!");
                        }

                        const string markSoldSql = @"
                            UPDATE PackageStamps
                            SET Status = 'Sold', SoldOrderId = @OrderId, SoldAt = GETDATE()
                            WHERE StampCode = @StampCode";
                        using var cmdMarkStamp = new SqlCommand(markSoldSql, connection, transaction);
                        cmdMarkStamp.Parameters.AddWithValue("@OrderId", orderId);
                        cmdMarkStamp.Parameters.AddWithValue("@StampCode", item.StampCode.Trim());
                        cmdMarkStamp.ExecuteNonQuery();
                    }

                    // Luu OrderDetails
                    decimal lineTotal = Math.Round(item.Quantity * item.UnitPrice, 0);
                    const string insertDetailSql = @"
                        INSERT INTO OrderDetails (OrderId, ProductId, BatchId, StampCode, SaleMode, Quantity, UnitPrice, LineTotal)
                        VALUES (@OrderId, @ProductId, @BatchId, @StampCode, @SaleMode, @Qty, @Price, @Total)";
                    using (var cmdDetail = new SqlCommand(insertDetailSql, connection, transaction))
                    {
                        cmdDetail.Parameters.AddWithValue("@OrderId", orderId);
                        cmdDetail.Parameters.AddWithValue("@ProductId", item.ProductId);
                        cmdDetail.Parameters.AddWithValue("@BatchId", item.BatchId);
                        cmdDetail.Parameters.AddWithValue("@StampCode", string.IsNullOrWhiteSpace(item.StampCode) ? DBNull.Value : item.StampCode.Trim());
                        cmdDetail.Parameters.AddWithValue("@SaleMode", item.SaleMode);
                        cmdDetail.Parameters.AddWithValue("@Qty", item.Quantity);
                        cmdDetail.Parameters.AddWithValue("@Price", item.UnitPrice);
                        cmdDetail.Parameters.AddWithValue("@Total", lineTotal);
                        cmdDetail.ExecuteNonQuery();
                    }

                    // Tru ton Tang 1 va cong SoldQty cua Batch
                    const string updateBatchSql = @"
                        UPDATE Batches
                        SET Tier1Qty = Tier1Qty - @Qty, SoldQty = SoldQty + @Qty
                        WHERE BatchId = @BatchId";
                    using (var cmdUpdBatch = new SqlCommand(updateBatchSql, connection, transaction))
                    {
                        cmdUpdBatch.Parameters.AddWithValue("@Qty", item.Quantity);
                        cmdUpdBatch.Parameters.AddWithValue("@BatchId", item.BatchId);
                        cmdUpdBatch.ExecuteNonQuery();
                    }

                    // Ghi StockMovements
                    const string insertMovSql = @"
                        INSERT INTO StockMovements (BatchId, MovementType, FromLocation, ToLocation, Quantity, Note, PerformedByUsername, CreatedAt)
                        VALUES (@BatchId, 'POS_Sale', 'Tier1_RetailShelf', 'Customer_Checkout', @Qty, @Note, @User, GETDATE())";
                    using (var cmdMov = new SqlCommand(insertMovSql, connection, transaction))
                    {
                        cmdMov.Parameters.AddWithValue("@BatchId", item.BatchId);
                        cmdMov.Parameters.AddWithValue("@Qty", item.Quantity);
                        cmdMov.Parameters.AddWithValue("@Note", $"Bán lẻ hóa đơn {orderCode}" + (string.IsNullOrWhiteSpace(item.StampCode) ? " (Hàng cân)" : $" (Tem: {item.StampCode})"));
                        cmdMov.Parameters.AddWithValue("@User", cashier);
                        cmdMov.ExecuteNonQuery();
                    }
                }

                // Buoc 3: Cong diem thuong Khach hang
                if (rewardPoints > 0)
                {
                    using var cmdPts = new SqlCommand("UPDATE Customers SET RewardPoints = RewardPoints + @Pts WHERE CustomerId = @Cid", connection, transaction);
                    cmdPts.Parameters.AddWithValue("@Pts", rewardPoints);
                    cmdPts.Parameters.AddWithValue("@Cid", customerId);
                    cmdPts.ExecuteNonQuery();
                }

                transaction.Commit();

                return Ok(new
                {
                    success = true,
                    message = "Thanh toán hóa đơn Mộc Garden thành công (SqlTransaction Commit)!",
                    orderId,
                    orderCode,
                    finalAmount,
                    rewardPointsAdded = rewardPoints
                });
            }
            catch (Exception ex)
            {
                try { transaction.Rollback(); } catch { }
                return BadRequest(new
                {
                    success = false,
                    message = "Giao dịch thanh toán bị hủy và đã Rollback toàn bộ!",
                    errorDetail = ex.Message
                });
            }
        }

        // =========================================================================
        // 2B. HUY HOA DON BAN LE, HOAN TRA TON KE TANG 1 & MO KHOA TEM SERIAL (ACID SQLTRANSACTION)
        //     (Bai tap mo rong Tiet 5 Buoi 5 tich hop vao DoAn-MocGarden)
        // =========================================================================
        [HttpDelete("pos/cancel/{orderId:int}")]
        [HttpDelete("checkout/cancel/{orderId:int}")]
        [Authorize(Roles = "Cashier,Admin")]
        public IActionResult CancelPosOrderWithTransaction(int orderId)
        {
            string actor = User.Identity?.Name ?? "cashier01";
            string connStr = _config.GetConnectionString("DefaultConnection")!;

            using var connection = new SqlConnection(connStr);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                // 1. Kiem tra hoa don ton tai va lay CustomerId, RewardPoints, OrderCode
                int customerId;
                int pointsToDeduct;
                string orderCode;

                const string getOrderSql = "SELECT CustomerId, RewardPoints, OrderCode FROM Orders WHERE OrderId = @OrderId";
                using (var cmdGet = new SqlCommand(getOrderSql, connection, transaction))
                {
                    cmdGet.Parameters.AddWithValue("@OrderId", orderId);
                    using var reader = cmdGet.ExecuteReader();
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException($"Không tìm thấy hóa đơn ID = {orderId} để hủy!");
                    }
                    customerId = Convert.ToInt32(reader["CustomerId"]);
                    pointsToDeduct = Convert.ToInt32(reader["RewardPoints"]);
                    orderCode = reader["OrderCode"].ToString() ?? string.Empty;
                }

                // 2. Doc danh sach cac dong OrderDetails (BatchId, StampCode, Quantity)
                var itemsToRestore = new List<(int BatchId, string? StampCode, decimal Quantity)>();
                const string getDetailsSql = "SELECT BatchId, StampCode, Quantity FROM OrderDetails WHERE OrderId = @OrderId";
                using (var cmdDetails = new SqlCommand(getDetailsSql, connection, transaction))
                {
                    cmdDetails.Parameters.AddWithValue("@OrderId", orderId);
                    using var reader = cmdDetails.ExecuteReader();
                    while (reader.Read())
                    {
                        itemsToRestore.Add((
                            Convert.ToInt32(reader["BatchId"]),
                            reader["StampCode"] == DBNull.Value ? null : reader["StampCode"].ToString(),
                            Convert.ToDecimal(reader["Quantity"])
                        ));
                    }
                }

                // 3. Hoan tra ton ke Tang 1 cho tung Lo, khoi phuc Tem Serial ve 'OnShelf_Tier1' & ghi StockMovements
                foreach (var item in itemsToRestore)
                {
                    const string restoreBatchSql = @"
                        UPDATE Batches
                        SET Tier1Qty = Tier1Qty + @Qty,
                            SoldQty = CASE WHEN SoldQty >= @Qty THEN SoldQty - @Qty ELSE 0 END
                        WHERE BatchId = @BatchId";
                    using (var cmdBatch = new SqlCommand(restoreBatchSql, connection, transaction))
                    {
                        cmdBatch.Parameters.AddWithValue("@Qty", item.Quantity);
                        cmdBatch.Parameters.AddWithValue("@BatchId", item.BatchId);
                        cmdBatch.ExecuteNonQuery();
                    }

                    if (!string.IsNullOrWhiteSpace(item.StampCode))
                    {
                        const string restoreStampSql = @"
                            UPDATE PackageStamps
                            SET Status = 'OnShelf_Tier1', SoldOrderId = NULL, SoldAt = NULL
                            WHERE StampCode = @StampCode";
                        using var cmdStamp = new SqlCommand(restoreStampSql, connection, transaction);
                        cmdStamp.Parameters.AddWithValue("@StampCode", item.StampCode.Trim());
                        cmdStamp.ExecuteNonQuery();
                    }

                    const string insertMovSql = @"
                        INSERT INTO StockMovements (BatchId, MovementType, FromLocation, ToLocation, Quantity, Note, PerformedByUsername, CreatedAt)
                        VALUES (@BatchId, 'POS_Cancel_Restore', 'Customer_Return', 'Tier1_RetailShelf', @Qty, @Note, @User, GETDATE())";
                    using (var cmdMov = new SqlCommand(insertMovSql, connection, transaction))
                    {
                        cmdMov.Parameters.AddWithValue("@BatchId", item.BatchId);
                        cmdMov.Parameters.AddWithValue("@Qty", item.Quantity);
                        cmdMov.Parameters.AddWithValue("@Note", $"Hủy hóa đơn {orderCode} — hoàn kệ Tầng 1" + (string.IsNullOrWhiteSpace(item.StampCode) ? "" : $" & mở lại tem {item.StampCode}"));
                        cmdMov.Parameters.AddWithValue("@User", actor);
                        cmdMov.ExecuteNonQuery();
                    }
                }

                // 4. Khau tru diem thuong da cong cho khach hang
                if (pointsToDeduct > 0)
                {
                    const string deductPtsSql = @"
                        UPDATE Customers
                        SET RewardPoints = CASE WHEN RewardPoints >= @Pts THEN RewardPoints - @Pts ELSE 0 END
                        WHERE CustomerId = @CustomerId";
                    using var cmdPts = new SqlCommand(deductPtsSql, connection, transaction);
                    cmdPts.Parameters.AddWithValue("@Pts", pointsToDeduct);
                    cmdPts.Parameters.AddWithValue("@CustomerId", customerId);
                    cmdPts.ExecuteNonQuery();
                }

                // 5. Xoa OrderDetails truoc, sau do xoa Orders
                using (var cmdDelDetails = new SqlCommand("DELETE FROM OrderDetails WHERE OrderId = @OrderId", connection, transaction))
                {
                    cmdDelDetails.Parameters.AddWithValue("@OrderId", orderId);
                    cmdDelDetails.ExecuteNonQuery();
                }

                using (var cmdDelOrder = new SqlCommand("DELETE FROM Orders WHERE OrderId = @OrderId", connection, transaction))
                {
                    cmdDelOrder.Parameters.AddWithValue("@OrderId", orderId);
                    cmdDelOrder.ExecuteNonQuery();
                }

                // 6. Xac nhan Commit toan bo giao dich
                transaction.Commit();

                return Ok(new
                {
                    success = true,
                    orderId,
                    orderCode,
                    restoredLines = itemsToRestore.Count,
                    message = $"Đã hủy hóa đơn #{orderId} ({orderCode}), hoàn trả tồn Kệ Tầng 1 và khôi phục trạng thái Tem Serial (SqlTransaction Commit)!"
                });
            }
            catch (Exception ex)
            {
                try { transaction.Rollback(); } catch { }
                return BadRequest(new
                {
                    success = false,
                    message = "Hủy hóa đơn thất bại, giao dịch đã được Rollback an toàn!",
                    errorDetail = ex.Message
                });
            }
        }

        // Danh sach 20 hoa don POS gan nhat (SqlDataReader)
        [HttpGet("pos/recent-orders")]
        [Authorize(Roles = "Cashier,Admin")]
        public IActionResult GetRecentPosOrders()
        {
            string connStr = _config.GetConnectionString("DefaultConnection")!;
            var list = new List<object>();

            const string sql = @"
                SELECT TOP 20 o.OrderId, o.OrderCode, o.CreatedDate, o.CashierUsername,
                       o.CustomerId, ISNULL(c.CustomerName, N'Khách vãng lai') AS CustomerName,
                       o.TotalLines, o.FinalAmount, o.RewardPoints
                FROM Orders o
                LEFT JOIN Customers c ON o.CustomerId = c.CustomerId
                ORDER BY o.OrderId DESC";

            try
            {
                using var conn = new SqlConnection(connStr);
                using var cmd = new SqlCommand(sql, conn);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new
                    {
                        OrderId = Convert.ToInt32(reader["OrderId"]),
                        OrderCode = reader["OrderCode"].ToString() ?? "",
                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"]).ToString("dd/MM/yyyy HH:mm"),
                        CashierUsername = reader["CashierUsername"].ToString() ?? "",
                        CustomerName = reader["CustomerName"].ToString() ?? "",
                        TotalLines = Convert.ToInt32(reader["TotalLines"]),
                        FinalAmount = Convert.ToDecimal(reader["FinalAmount"]),
                        RewardPoints = Convert.ToInt32(reader["RewardPoints"])
                    });
                }
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi đọc danh sách hóa đơn: " + ex.Message });
            }

            return Ok(list);
        }

        // =========================================================================
        // 3. API TRUY XUAT NGUON GOC CONG KHAI CHO KHACH HANG QUET QR (MOBILE WEB)
        // =========================================================================
        [HttpGet("trace/{code}")]
        [AllowAnonymous]
        public async Task<IActionResult> TraceByQrCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return BadRequest(new { message = "Mã truy xuất QR không được để trống!" });
            }

            string clean = code.Trim();
            PackageStamp? stamp = await _db.PackageStamps
                .FirstOrDefaultAsync(s => s.StampCode == clean);

            Batch? batch;
            if (stamp != null)
            {
                stamp.CustomerScanCount += 1;
                stamp.LastScannedAt = DateTime.Now;
                await _db.SaveChangesAsync();

                batch = await _db.Batches
                    .Include(b => b.Product).ThenInclude(p => p!.Category)
                    .Include(b => b.Certificate)
                    .Include(b => b.FarmingLog)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(b => b.BatchId == stamp.BatchId);
            }
            else
            {
                batch = await _db.Batches
                    .Include(b => b.Product).ThenInclude(p => p!.Category)
                    .Include(b => b.Certificate)
                    .Include(b => b.FarmingLog)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(b => b.BatchCode == clean);
            }

            if (batch == null || batch.Product == null)
            {
                return NotFound(new
                {
                    found = false,
                    queriedCode = clean,
                    message = "CẢNH BÁO: Mã QR này KHÔNG TỒN TẠI trên hệ thống dữ liệu chính thức của Mộc Garden! Vui lòng cẩn trọng hàng giả mạo!"
                });
            }

            bool isExpired = batch.ExpiryDate.Date < DateTime.Today;
            bool isRecalled = batch.ApprovalStatus == DomainConstants.BatchRecalled || stamp?.Status == "Recalled_Or_Disposed";

            // Xac dinh trang thai canh bao an toan & chong lam gia tem
            string verificationBadge;
            string verificationMessage;
            if (isExpired || isRecalled)
            {
                verificationBadge = "DANGER_EXPIRED_OR_RECALLED";
                verificationMessage = isRecalled
                    ? $"CẢNH BÁO KHẨN CẤP: Lô hàng này ĐÃ BỊ THU HỒI / HỦY BỎ! Lý do: {batch.RecallOrDisposalReason ?? "Hết hạn / không đạt chuẩn"}. Vui lòng không sử dụng!"
                    : $"CẢNH BÁO AN TOÀN: Lô hàng này ĐÃ HẾT HẠN SỬ DỤNG từ ngày {batch.ExpiryDate:dd/MM/yyyy}!";
            }
            else if (batch.ApprovalStatus != DomainConstants.BatchApproved || string.IsNullOrEmpty(batch.DigitalStampHash))
            {
                verificationBadge = "WARNING_UNAPPROVED";
                verificationMessage = "CẢNH BÁO: Lô hàng chưa được bộ phận QC đóng Dấu mộc số phê duyệt xuất bán!";
            }
            else if (stamp != null && stamp.Status == "Sold")
            {
                verificationBadge = "WARNING_ALREADY_SOLD";
                verificationMessage = $"Tem Serial '{stamp.StampCode}' là hàng chính hãng ĐÃ THANH TOÁN tại quầy POS lúc {stamp.SoldAt:dd/MM/yyyy HH:mm} (Lượt quét thứ #{stamp.CustomerScanCount}). " +
                                      "Lưu ý: Nếu bạn đang thấy tem này dán trên sản phẩm CHƯA BÁN tại kệ, đây có thể là tem bị sao chép trái phép!";
            }
            else
            {
                verificationBadge = "VERIFIED_AUTHENTIC";
                verificationMessage = stamp != null
                    ? $"XÁC THỰC CHÍNH HÃNG: Khay/túi mang tem Serial '{stamp.StampCode}' đã được đóng Dấu mộc số QC và đang trưng bày hợp lệ tại Mộc Garden."
                    : $"XÁC THỰC CHÍNH HÃNG: Lô hàng kệ trưng bày Tầng 1 '{batch.BatchCode}' đã được đóng Dấu mộc số QC và còn hạn đến {batch.ExpiryDate:dd/MM/yyyy}.";
            }

            // Phan mau nhan dien bao bi & huy hieu phap ly theo 3 nhom nguon goc
            var (sourceLabel, packagingColorName, packagingHex, legalBadge) = batch.SourceType switch
            {
                DomainConstants.SourceSelfGrown => ("Tự trồng chuẩn VietGAP (Trang trại Mộc Garden)", "Tem/Khay Xanh Lá Mộc", "#168048", "VIETGAP"),
                DomainConstants.SourceDomestic => ("Thu mua Nội địa Truy xuất (Nông trại Đối tác)", "Tem/Khay Xanh Dương Truy Xuất", "#1E64B4", batch.Certificate?.StandardName ?? "VIETGAP"),
                _ => ("Nhập khẩu Chính ngạch Quốc tế", "Tem/Khay Tím Vàng Kim Thượng Hạng", "#6C3483", batch.Certificate?.StandardName ?? "GLOBALG.A.P. / ORGANIC")
            };

            string? plu = batch.PluCode ?? batch.Product.PluCode;
            string? pluMeaning = string.IsNullOrWhiteSpace(plu)
                ? null
                : (plu.StartsWith("9") && plu.Length == 5
                    ? $"Mã PLU {plu} (5 chữ số bắt đầu bằng số 9): Chứng nhận canh tác HỮU CƠ (100% Organic) chuẩn quốc tế IFPS."
                    : $"Mã PLU {plu} (4 chữ số): Trái cây nhập khẩu canh tác tiêu chuẩn kiểm soát GlobalG.A.P. chuẩn quốc tế IFPS.");

            var movements = await _db.StockMovements
                .AsNoTracking()
                .Where(m => m.BatchId == batch.BatchId)
                .OrderBy(m => m.CreatedAt)
                .Select(m => new
                {
                    m.MovementType,
                    m.FromLocation,
                    m.ToLocation,
                    m.Quantity,
                    m.Note,
                    m.PerformedByUsername,
                    Timestamp = m.CreatedAt.ToString("dd/MM/yyyy HH:mm")
                })
                .ToListAsync();

            return Ok(new
            {
                found = true,
                queriedCode = clean,
                isSerializedStamp = stamp != null,
                stampInfo = stamp == null ? null : new
                {
                    stamp.StampCode,
                    stamp.Status,
                    PrintedAt = stamp.PrintedAt.ToString("dd/MM/yyyy HH:mm"),
                    SoldAt = stamp.SoldAt?.ToString("dd/MM/yyyy HH:mm"),
                    stamp.CustomerScanCount
                },
                verificationBadge,
                verificationMessage,
                visualIdentity = new
                {
                    sourceType = batch.SourceType,
                    sourceLabel,
                    packagingColorName,
                    packagingHex,
                    legalBadge,
                    pluCode = plu,
                    pluMeaning
                },
                product = new
                {
                    batch.Product.ProductId,
                    batch.Product.ProductName,
                    batch.Product.SkuBarcode,
                    batch.Product.SaleMode,
                    batch.Product.UnitName,
                    batch.Product.Price,
                    CategoryName = batch.Product.Category?.CategoryName ?? ""
                },
                batchInfo = new
                {
                    batch.BatchId,
                    batch.BatchCode,
                    HarvestOrImportDate = batch.HarvestOrImportDate.ToString("dd/MM/yyyy"),
                    ExpiryDate = batch.ExpiryDate.ToString("dd/MM/yyyy"),
                    batch.Tier2StorageZone,
                    StorageZoneDisplay = batch.Tier2StorageZone == DomainConstants.ZoneDeepColdImport
                        ? "Kho lạnh sâu Tầng 2 (0°C - 4°C)"
                        : "Kho mát bảo quản VietGAP Tầng 2 (5°C - 12°C)",
                    batch.Tier1Qty,
                    batch.GrowingAreaCode,
                    batch.ContractNo,
                    batch.OriginCountry,
                    batch.CustomsDeclarationNo,
                    batch.PhytosanitaryNo,
                    batch.PhytosanitaryImageUrl
                },
                farmingDiary = batch.FarmingLog == null ? null : new
                {
                    batch.FarmingLog.PlotCode,
                    batch.FarmingLog.SeedVariety,
                    SowingDate = batch.FarmingLog.SowingDate.ToString("dd/MM/yyyy"),
                    batch.FarmingLog.LastInputUsed,
                    LastApplicationDate = batch.FarmingLog.LastApplicationDate.ToString("dd/MM/yyyy"),
                    batch.FarmingLog.IsolationDays,
                    SafeHarvestDate = batch.FarmingLog.SafeHarvestDate.ToString("dd/MM/yyyy"),
                    batch.FarmingLog.RecordedByUsername,
                    batch.FarmingLog.CareNotes
                },
                qcDigitalStamp = new
                {
                    batch.ApprovalStatus,
                    batch.DigitalStampHash,
                    batch.ApprovedByFullName,
                    batch.ApprovedByUsername,
                    ApprovedAt = batch.ApprovedAt?.ToString("dd/MM/yyyy HH:mm:ss"),
                    batch.QcCheckedExpiry,
                    batch.QcCheckedScope,
                    batch.QcCheckedAcreage,
                    batch.QcCheckedOrganization,
                    batch.QcReviewNotes
                },
                certificate = batch.Certificate == null ? null : new
                {
                    batch.Certificate.CertificateNo,
                    batch.Certificate.HolderName,
                    batch.Certificate.StandardName,
                    batch.Certificate.CertOrganization,
                    batch.Certificate.VerifyPortalUrl,
                    batch.Certificate.GrowingAreaCode,
                    batch.Certificate.AreaHectares,
                    batch.Certificate.AllowedProductScope,
                    IssueDate = batch.Certificate.IssueDate.ToString("dd/MM/yyyy"),
                    ExpiryDate = batch.Certificate.ExpiryDate.ToString("dd/MM/yyyy"),
                    batch.Certificate.Status,
                    batch.Certificate.CertificateImageUrl
                },
                journeyTimeline = movements
            });
        }

        // Danh sach cac ma QR mau de khach / giang vien bam test nhanh tren Trang Mobile Web
        [HttpGet("trace/samples")]
        [AllowAnonymous]
        public async Task<IActionResult> GetTraceSamples()
        {
            var stamps = await _db.PackageStamps
                .Include(s => s.Batch).ThenInclude(b => b!.Product)
                .AsNoTracking()
                .OrderBy(s => s.StampId)
                .Take(10)
                .Select(s => new
                {
                    Code = s.StampCode,
                    Type = "Tem Khay PrePacked (" + s.Status + ")",
                    Title = s.Batch != null && s.Batch.Product != null ? s.Batch.Product.ProductName : ""
                })
                .ToListAsync();

            var batches = await _db.Batches
                .Include(b => b.Product)
                .AsNoTracking()
                .OrderBy(b => b.BatchId)
                .Select(b => new
                {
                    Code = b.BatchCode,
                    Type = "Mã Lô (" + b.SourceType + " - " + b.ApprovalStatus + ")",
                    Title = b.Product != null ? b.Product.ProductName : ""
                })
                .ToListAsync();

            return Ok(new { stamps, batches });
        }

        // =========================================================================
        // 4. BAO CAO TONG HOP QUAN TRI DA TANG (DASHBOARD ADMIN / QC / WAREHOUSE)
        // =========================================================================
        [HttpGet("reports/dashboard")]
        [Authorize(Roles = "Admin,QC,Warehouse")]
        public async Task<IActionResult> GetEnterpriseDashboard()
        {
            var orders = await _db.Orders.AsNoTracking().ToListAsync();
            var batches = await _db.Batches.Include(b => b.Product).AsNoTracking().ToListAsync();

            var cashierStats = orders
                .GroupBy(o => o.CashierUsername)
                .Select(g => new
                {
                    CashierUsername = g.Key,
                    TotalOrders = g.Count(),
                    TotalRevenue = g.Sum(x => x.FinalAmount),
                    TotalPoints = g.Sum(x => x.RewardPoints)
                })
                .OrderByDescending(x => x.TotalRevenue)
                .ToList();

            var nearExpiryBatches = batches
                .Where(b => b.ApprovalStatus == DomainConstants.BatchApproved
                            && (b.Tier1Qty + b.Tier2Qty) > 0
                            && b.ExpiryDate.Date <= DateTime.Today.AddDays(5))
                .OrderBy(b => b.ExpiryDate)
                .Select(b => new
                {
                    b.BatchCode,
                    ProductName = b.Product != null ? b.Product.ProductName : "",
                    b.SourceType,
                    ExpiryDate = b.ExpiryDate.ToString("dd/MM/yyyy"),
                    b.Tier2Qty,
                    b.Tier1Qty
                })
                .ToList();

            return Ok(new
            {
                totalOrders = orders.Count,
                totalRevenue = orders.Sum(o => o.FinalAmount),
                pendingQcBatches = batches.Count(b => b.ApprovalStatus == DomainConstants.BatchPendingQc),
                approvedActiveBatches = batches.Count(b => b.ApprovalStatus == DomainConstants.BatchApproved && (b.Tier1Qty + b.Tier2Qty) > 0),
                tier2CoolTotal = batches.Where(b => b.Tier2StorageZone == DomainConstants.ZoneCoolVietGap).Sum(b => b.Tier2Qty),
                tier2DeepColdTotal = batches.Where(b => b.Tier2StorageZone == DomainConstants.ZoneDeepColdImport).Sum(b => b.Tier2Qty),
                tier1ShelfTotal = batches.Sum(b => b.Tier1Qty),
                totalDisposedQty = batches.Sum(b => b.DisposedQty),
                cashierStats,
                nearExpiryBatches
            });
        }
    }

    public class EnterprisePosItemDto
    {
        public int ProductId { get; set; }
        public int BatchId { get; set; }
        public string? StampCode { get; set; }
        public string SaleMode { get; set; } = DomainConstants.SalePrePacked;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class EnterprisePosCheckoutDto
    {
        public string? CashierUsername { get; set; }
        public int CustomerId { get; set; } = 15;
        public string? CustomerPhone { get; set; }
        public List<EnterprisePosItemDto> Items { get; set; } = new();
    }
}
