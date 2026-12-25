/*
 * Ho ten sinh vien: Phung Van Hieu
 * Ma sinh vien: 2414110192
 * Mo ta: Quan ly Kho da tang (Tang 2 -> Tang 1 theo nguyen tac FEFO), Sinh Tem QR/Barcode Serial & Xuat huy/Thu hoi (StockDisposal)
 */
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MocGarden.API.Data;
using MocGarden.API.Models;

namespace MocGarden.API.Controllers
{
    [Route("api/warehouse")]
    [ApiController]
    [Authorize]
    public class WarehouseAndStampController : ControllerBase
    {
        private readonly MocGardenDbContext _db;

        public WarehouseAndStampController(MocGardenDbContext db)
        {
            _db = db;
        }

        // =========================================================================
        // 1. DIEU CHUYEN HANG TU TANG 2 (KHO LANH/KHO MAT) XUONG TANG 1 (QUAY BAN LE) THEO FEFO
        // =========================================================================
        [HttpPost("transfer-fefo")]
        [Authorize(Roles = "Warehouse")]
        public async Task<IActionResult> TransferTier2ToTier1Fefo([FromBody] TransferFefoRequestDto dto)
        {
            if (dto.Quantity <= 0)
            {
                return BadRequest(new { message = "Số lượng điều chuyển xuống Tầng 1 phải lớn hơn 0!" });
            }

            var batch = await _db.Batches
                .Include(b => b.Product)
                .FirstOrDefaultAsync(b => b.BatchId == dto.BatchId);

            if (batch == null) return NotFound(new { message = "Không tìm thấy lô hàng!" });

            if (batch.ApprovalStatus != DomainConstants.BatchApproved || string.IsNullOrEmpty(batch.DigitalStampHash))
            {
                return BadRequest(new { message = $"[CHẶN XUẤT KHO]: Lô '{batch.BatchCode}' chưa được QC đóng Dấu mộc số phê duyệt!" });
            }

            if (batch.ExpiryDate.Date < DateTime.Today)
            {
                return BadRequest(new { message = $"[CHẶN XUẤT KHO]: Lô '{batch.BatchCode}' đã quá hạn sử dụng ({batch.ExpiryDate:dd/MM/yyyy}), phải thực hiện Xuất hủy (StockDisposal)!" });
            }

            if (batch.Tier2Qty < dto.Quantity)
            {
                return BadRequest(new { message = $"Tồn kho Tầng 2 của lô '{batch.BatchCode}' không đủ (Hiện còn: {batch.Tier2Qty:0.###}, Yêu cầu xuất: {dto.Quantity:0.###})!" });
            }

            // KIEM TRA NGUYEN TAC FEFO (First Expired, First Out):
            // Tim xem cung san pham nay o Tang 2 co lo nao CON HAN nhung HET HAN SOM HON lo dang chon hay khong
            var earlierBatch = await _db.Batches
                .AsNoTracking()
                .Where(b => b.ProductId == batch.ProductId
                            && b.BatchId != batch.BatchId
                            && b.ApprovalStatus == DomainConstants.BatchApproved
                            && b.Tier2Qty > 0
                            && b.ExpiryDate.Date >= DateTime.Today
                            && b.ExpiryDate.Date < batch.ExpiryDate.Date)
                .OrderBy(b => b.ExpiryDate)
                .FirstOrDefaultAsync();

            if (earlierBatch != null && !dto.ForceOverrideFefo)
            {
                return Conflict(new
                {
                    fefoWarning = true,
                    recommendedBatchId = earlierBatch.BatchId,
                    recommendedBatchCode = earlierBatch.BatchCode,
                    recommendedExpiry = earlierBatch.ExpiryDate.ToString("dd/MM/yyyy"),
                    message = $"[CẢNH BÁO VI PHẠM FEFO (Hết hạn trước xuất trước)]: Tại Tầng 2 đang còn lô '{earlierBatch.BatchCode}' " +
                              $"(tồn {earlierBatch.Tier2Qty:0.###}, HSD: {earlierBatch.ExpiryDate:dd/MM/yyyy}) hết hạn SỚM HƠN lô '{batch.BatchCode}' (HSD: {batch.ExpiryDate:dd/MM/yyyy}). " +
                              $"Vui lòng ưu tiên xuất lô '{earlierBatch.BatchCode}' xuống Tầng 1 trước!"
                });
            }

            string staff = User.Identity?.Name ?? "warehouse01";
            batch.Tier2Qty -= dto.Quantity;
            batch.Tier1Qty += dto.Quantity;

            _db.StockMovements.Add(new StockMovement
            {
                BatchId = batch.BatchId,
                MovementType = "Transfer_Tier2_To_Tier1_FEFO",
                FromLocation = $"Tier2_{batch.Tier2StorageZone}",
                ToLocation = "Tier1_RetailShelf",
                Quantity = dto.Quantity,
                Note = earlierBatch != null
                    ? $"Xuất ngoại lệ có xác nhận xuống Tầng 1: {dto.Note}"
                    : $"Xuất chuẩn FEFO từ Tầng 2 xuống quầy bán lẻ Tầng 1",
                PerformedByUsername = staff,
                CreatedAt = DateTime.Now
            });

            await _db.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = $"Đã điều chuyển {dto.Quantity:0.###} ({batch.Product?.UnitName}) của lô '{batch.BatchCode}' từ Tầng 2 xuống Quầy bán lẻ Tầng 1!",
                tier2Remaining = batch.Tier2Qty,
                tier1Current = batch.Tier1Qty
            });
        }

        // =========================================================================
        // 2. SINH TEM DINH DANH QR / BARCODE (CHI CHO PHEP LO DA CO DAU MOC SO QC!)
        // =========================================================================
        [HttpPost("generate-stamps")]
        [Authorize(Roles = "Warehouse")]
        public async Task<IActionResult> GenerateBatchStamps([FromBody] GenerateStampsRequestDto dto)
        {
            var batch = await _db.Batches
                .Include(b => b.Product)
                .Include(b => b.Certificate)
                .FirstOrDefaultAsync(b => b.BatchId == dto.BatchId);

            if (batch == null) return NotFound(new { message = "Không tìm thấy lô hàng!" });

            // CHOT CHAN BAO MAT QUAN TRONG NHAT: Chi lo da duoc QC duyet va co DigitalStampHash moi duoc in tem QR!
            if (batch.ApprovalStatus != DomainConstants.BatchApproved || string.IsNullOrWhiteSpace(batch.DigitalStampHash))
            {
                return StatusCode(403, new
                {
                    locked = true,
                    message = $"[CHẶN IN TEM QR]: Lô hàng '{batch.BatchCode}' chưa có Dấu mộc số của bộ phận QC (Trạng thái: {batch.ApprovalStatus}). Tuyệt đối không được phép sinh hoặc in tem!"
                });
            }

            if (batch.ExpiryDate.Date < DateTime.Today)
            {
                return BadRequest(new { message = $"Lô hàng '{batch.BatchCode}' đã hết hạn sử dụng, không được phép in tem bán hàng!" });
            }

            string staff = User.Identity?.Name ?? "warehouse01";

            // Truong hop 1: Hang ban can (BulkByWeight) -> Dung 1 Tem QR Lo lon dat tai ro/ke trung bay Tang 1
            if (batch.Product?.SaleMode == DomainConstants.SaleBulkByWeight)
            {
                return Ok(new
                {
                    success = true,
                    saleMode = DomainConstants.SaleBulkByWeight,
                    shelfQrCode = batch.BatchCode,
                    pluCode = batch.PluCode ?? batch.Product.PluCode,
                    message = $"Hàng bán cân (BulkByWeight): Đã cấp mẫu Tem QR Bảng kệ Tầng 1 cho lô '{batch.BatchCode}'!"
                });
            }

            // Truong hop 2: Hang dong goi san (PrePacked) -> Sinh ma Serial rieng cho tung khay/tui
            int countToCreate = dto.Count <= 0 ? 5 : Math.Min(dto.Count, 100);
            int existingActiveStamps = await _db.PackageStamps.CountAsync(s => s.BatchId == batch.BatchId && s.Status != "Sold" && s.Status != "Recalled_Or_Disposed");
            int maxAllowed = (int)Math.Floor(batch.Tier1Qty + batch.Tier2Qty) - existingActiveStamps;

            if (maxAllowed <= 0)
            {
                return BadRequest(new { message = $"Toàn bộ số lượng tồn kho ({batch.Tier1Qty + batch.Tier2Qty:0}) của lô này đã được cấp đủ tem Serial!" });
            }

            if (countToCreate > maxAllowed)
            {
                countToCreate = maxAllowed;
            }

            int lastSeq = await _db.PackageStamps.CountAsync(s => s.BatchId == batch.BatchId);
            var createdStamps = new List<PackageStamp>();

            for (int i = 1; i <= countToCreate; i++)
            {
                int seq = lastSeq + i;
                string stampCode = $"MG-B{batch.BatchId:D2}-{seq:D4}";
                var stamp = new PackageStamp
                {
                    StampCode = stampCode,
                    BatchId = batch.BatchId,
                    PrintedAt = DateTime.Now,
                    PrintedByUsername = staff,
                    Status = batch.Tier1Qty > 0 ? "OnShelf_Tier1" : "Active_Tier2"
                };
                createdStamps.Add(stamp);
            }

            _db.PackageStamps.AddRange(createdStamps);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                saleMode = DomainConstants.SalePrePacked,
                createdCount = createdStamps.Count,
                stamps = createdStamps.Select(s => new { s.StampId, s.StampCode, s.Status, s.PrintedAt }),
                message = $"Đã sinh mới {createdStamps.Count} tem Serial chống giả cho lô '{batch.BatchCode}'!"
            });
        }

        [HttpGet("stamps/{batchId:int}")]
        public async Task<IActionResult> GetStampsByBatch(int batchId)
        {
            var stamps = await _db.PackageStamps
                .AsNoTracking()
                .Where(s => s.BatchId == batchId)
                .OrderByDescending(s => s.StampId)
                .ToListAsync();
            return Ok(stamps);
        }

        // =========================================================================
        // 3. QUAN LY HAO HUT & THU HOI LO HANG (STOCK DISPOSAL & RECALL AUTO-LOCK)
        // =========================================================================
        [HttpPost("dispose-or-recall")]
        [Authorize(Roles = "Warehouse,QC")]
        public async Task<IActionResult> DisposeOrRecallBatch([FromBody] StockDisposalRequestDto dto)
        {
            var batch = await _db.Batches
                .Include(b => b.Product)
                .FirstOrDefaultAsync(b => b.BatchId == dto.BatchId);

            if (batch == null) return NotFound(new { message = "Không tìm thấy lô hàng!" });

            if (string.IsNullOrWhiteSpace(dto.Reason))
            {
                return BadRequest(new { message = "Vui lòng nhập lý do xuất hủy hao hụt hoặc thu hồi!" });
            }

            string actor = User.Identity?.Name ?? "warehouse01";
            decimal disposedNow = 0m;

            if (dto.FullBatchRecall)
            {
                // Thu hoi & khoa toan bo lo hang (ca Tang 1 + Tang 2 + khoa toan bo tem QR chua ban)
                disposedNow = batch.Tier1Qty + batch.Tier2Qty;
                batch.DisposedQty += disposedNow;
                batch.Tier1Qty = 0m;
                batch.Tier2Qty = 0m;
                batch.ApprovalStatus = DomainConstants.BatchRecalled;
                batch.RecallOrDisposalReason = dto.Reason.Trim();

                var activeStamps = await _db.PackageStamps
                    .Where(s => s.BatchId == batch.BatchId && s.Status != "Sold")
                    .ToListAsync();
                foreach (var st in activeStamps)
                {
                    st.Status = "Recalled_Or_Disposed";
                }

                _db.StockMovements.Add(new StockMovement
                {
                    BatchId = batch.BatchId,
                    MovementType = "Recall_Lock",
                    FromLocation = "Tier1_And_Tier2",
                    ToLocation = "Recalled_Quarantine",
                    Quantity = disposedNow,
                    Note = $"THU HỒI & KHÓA MÃ QR: {dto.Reason.Trim()}",
                    PerformedByUsername = actor,
                    CreatedAt = DateTime.Now
                });
            }
            else
            {
                // Xuat huy hao hut mot phan (dap nat / het han tai Tang 1 hoac Tang 2)
                if (dto.Quantity <= 0)
                {
                    return BadRequest(new { message = "Số lượng xuất hủy phải lớn hơn 0!" });
                }

                if (dto.FromTier == "Tier2")
                {
                    if (batch.Tier2Qty < dto.Quantity)
                        return BadRequest(new { message = $"Tồn Tầng 2 không đủ để hủy (Còn: {batch.Tier2Qty:0.###})!" });
                    batch.Tier2Qty -= dto.Quantity;
                }
                else
                {
                    if (batch.Tier1Qty < dto.Quantity)
                        return BadRequest(new { message = $"Tồn Tầng 1 không đủ để hủy (Còn: {batch.Tier1Qty:0.###})!" });
                    batch.Tier1Qty -= dto.Quantity;
                }

                disposedNow = dto.Quantity;
                batch.DisposedQty += disposedNow;
                batch.RecallOrDisposalReason = dto.Reason.Trim();

                if (batch.ExpiryDate.Date < DateTime.Today && batch.Tier1Qty == 0 && batch.Tier2Qty == 0)
                {
                    batch.ApprovalStatus = DomainConstants.BatchRecalled;
                }

                _db.StockMovements.Add(new StockMovement
                {
                    BatchId = batch.BatchId,
                    MovementType = batch.ExpiryDate.Date < DateTime.Today ? "Disposal_Expired" : "Disposal_Damaged",
                    FromLocation = dto.FromTier == "Tier2" ? $"Tier2_{batch.Tier2StorageZone}" : "Tier1_RetailShelf",
                    ToLocation = "Disposed_Waste",
                    Quantity = disposedNow,
                    Note = $"Xuất hủy hao hụt: {dto.Reason.Trim()}",
                    PerformedByUsername = actor,
                    CreatedAt = DateTime.Now
                });
            }

            await _db.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                disposedQuantity = disposedNow,
                approvalStatus = batch.ApprovalStatus,
                message = dto.FullBatchRecall
                    ? $"Đã THU HỒI toàn bộ lô '{batch.BatchCode}', tự động khóa bán trên POS và bật cảnh báo đỏ trên mã QR!"
                    : $"Đã ghi nhận xuất hủy {disposedNow:0.###} ({batch.Product?.UnitName}) của lô '{batch.BatchCode}'!"
            });
        }

        [HttpGet("movements")]
        public async Task<IActionResult> GetRecentMovements()
        {
            var list = await _db.StockMovements
                .Include(m => m.Batch)
                .ThenInclude(b => b!.Product)
                .AsNoTracking()
                .OrderByDescending(m => m.MovementId)
                .Take(50)
                .Select(m => new
                {
                    m.MovementId,
                    m.BatchId,
                    BatchCode = m.Batch != null ? m.Batch.BatchCode : "",
                    ProductName = m.Batch != null && m.Batch.Product != null ? m.Batch.Product.ProductName : "",
                    m.MovementType,
                    m.FromLocation,
                    m.ToLocation,
                    m.Quantity,
                    m.Note,
                    m.PerformedByUsername,
                    CreatedAt = m.CreatedAt.ToString("dd/MM/yyyy HH:mm")
                })
                .ToListAsync();

            return Ok(list);
        }
    }

    public class TransferFefoRequestDto
    {
        public int BatchId { get; set; }
        public decimal Quantity { get; set; }
        public bool ForceOverrideFefo { get; set; } = false;
        public string? Note { get; set; }
    }

    public class GenerateStampsRequestDto
    {
        public int BatchId { get; set; }
        public int Count { get; set; } = 5;
    }

    public class StockDisposalRequestDto
    {
        public int BatchId { get; set; }
        public string FromTier { get; set; } = "Tier1"; // Tier1 | Tier2
        public decimal Quantity { get; set; }
        public bool FullBatchRecall { get; set; } = false;
        public string Reason { get; set; } = string.Empty;
    }
}
