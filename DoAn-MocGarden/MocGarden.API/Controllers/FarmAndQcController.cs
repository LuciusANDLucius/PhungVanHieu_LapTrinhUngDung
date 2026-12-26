/*
 * Ho ten sinh vien: Phung Van Hieu
 * Ma sinh vien: 2124110192
 * Mo ta: Nghiep vu Tang Trang trai, Kiem soat khoa tu dong 3 nguon hang & Quy trinh "Dau moc so" QC doc lap
 */
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MocGarden.API.Data;
using MocGarden.API.Models;
using System.Security.Claims;

namespace MocGarden.API.Controllers
{
    [Route("api")]
    [ApiController]
    [Authorize]
    public class FarmAndQcController : ControllerBase
    {
        private readonly MocGardenDbContext _db;
        private readonly IConfiguration _config;

        public FarmAndQcController(MocGardenDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        // =========================================================================
        // 1. NHAT KY CANH TAC TAI TANG TRANG TRAI (FARM LOGS)
        // =========================================================================
        [HttpGet("farm/logs")]
        public async Task<IActionResult> GetFarmingLogs()
        {
            var logs = await _db.FarmingLogs
                .Include(f => f.Product)
                .AsNoTracking()
                .OrderByDescending(f => f.FarmingLogId)
                .Select(f => new
                {
                    f.FarmingLogId,
                    f.PlotCode,
                    f.ProductId,
                    ProductName = f.Product != null ? f.Product.ProductName : "",
                    f.SeedVariety,
                    f.SowingDate,
                    f.LastInputUsed,
                    f.LastApplicationDate,
                    f.IsolationDays,
                    SafeHarvestDate = f.LastApplicationDate.Date.AddDays(f.IsolationDays),
                    IsSafeToHarvestToday = DateTime.Today >= f.LastApplicationDate.Date.AddDays(f.IsolationDays),
                    f.RecordedByUsername,
                    f.CareNotes
                })
                .ToListAsync();

            return Ok(logs);
        }

        [HttpPost("farm/logs")]
        [Authorize(Roles = "FarmStaff")]
        public async Task<IActionResult> CreateFarmingLog([FromBody] CreateFarmingLogDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.PlotCode) || string.IsNullOrWhiteSpace(dto.SeedVariety) || string.IsNullOrWhiteSpace(dto.LastInputUsed))
            {
                return BadRequest(new { message = "Mã luống trồng, giống cây và vật tư/phân bón sử dụng là bắt buộc!" });
            }

            if (dto.IsolationDays < 0)
            {
                return BadRequest(new { message = "Số ngày cách ly không hợp lệ!" });
            }

            var prod = await _db.Products.FindAsync(dto.ProductId);
            if (prod == null) return BadRequest(new { message = "Sản phẩm canh tác không tồn tại!" });

            var log = new FarmingLog
            {
                PlotCode = dto.PlotCode.Trim().ToUpperInvariant(),
                ProductId = dto.ProductId,
                SeedVariety = dto.SeedVariety.Trim(),
                SowingDate = dto.SowingDate.Date,
                LastInputUsed = dto.LastInputUsed.Trim(),
                LastApplicationDate = dto.LastApplicationDate.Date,
                IsolationDays = dto.IsolationDays,
                RecordedByUsername = User.Identity?.Name ?? "farm01",
                CareNotes = dto.CareNotes?.Trim()
            };

            _db.FarmingLogs.Add(log);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                message = $"Đã ghi nhật ký canh tác luống {log.PlotCode}! Ngày thu hoạch an toàn sớm nhất: {log.SafeHarvestDate:dd/MM/yyyy}",
                log
            });
        }

        // =========================================================================
        // 2. TAO LO HANG NHAP / LENH THU HOACH NHAP (PENDING_QC) VOI QUY TAC KHOA TU DONG 3 NGUON
        // =========================================================================
        [HttpPost("batches/create-draft")]
        [Authorize(Roles = "FarmStaff,Warehouse")]
        public async Task<IActionResult> CreateBatchDraft([FromBody] CreateBatchDraftDto dto)
        {
            if (dto.InitialQty <= 0)
            {
                return BadRequest(new { message = "Khối lượng / Số lượng lô hàng phải lớn hơn 0!" });
            }

            if (dto.ExpiryDate.Date <= dto.HarvestOrImportDate.Date)
            {
                return BadRequest(new { message = "Hạn sử dụng phải sau ngày thu hoạch / ngày nhập kho!" });
            }

            var product = await _db.Products.FindAsync(dto.ProductId);
            if (product == null) return BadRequest(new { message = "Sản phẩm không tồn tại!" });

            var cert = await _db.Certificates.FindAsync(dto.CertificateId);
            if (cert == null) return BadRequest(new { message = "Phải đính kèm Hồ sơ Giấy chứng nhận hợp lệ cho lô hàng!" });

            // KIEM TRA CHUNG CHO CA 3 NGUON: Tinh hieu luc cua Giay chung nhan
            if (cert.Status != "Active" || cert.ExpiryDate.Date < DateTime.Today)
            {
                return BadRequest(new
                {
                    locked = true,
                    rule = "CERT_EXPIRED_OR_SUSPENDED",
                    message = $"[KHÓA TỰ ĐỘNG]: Giấy chứng nhận '{cert.CertificateNo}' ({cert.HolderName}) đang ở trạng thái '{cert.Status}' hoặc đã hết hạn ({cert.ExpiryDate:dd/MM/yyyy})!"
                });
            }

            // KIEM TRA QUY TAC KHOA TU DONG THEO TUNG NGUON HANG (3 SOURCE TYPES)
            if (dto.SourceType == DomainConstants.SourceSelfGrown)
            {
                // Nguon 1: Tu trong chuan VietGAP (Trang trai Moc Garden)
                if (!dto.FarmingLogId.HasValue || dto.FarmingLogId.Value <= 0)
                {
                    return BadRequest(new
                    {
                        locked = true,
                        rule = "MISSING_FARMING_LOG",
                        message = "[KHÓA THU HOẠCH]: Hàng tự trồng VietGAP bắt buộc phải gắn Nhật ký canh tác tại luống!"
                    });
                }

                var farmLog = await _db.FarmingLogs.FindAsync(dto.FarmingLogId.Value);
                if (farmLog == null)
                {
                    return BadRequest(new { message = "Không tìm thấy Nhật ký canh tác được chọn!" });
                }

                DateTime safeDate = farmLog.LastApplicationDate.Date.AddDays(farmLog.IsolationDays);
                if (dto.HarvestOrImportDate.Date < safeDate)
                {
                    int remainingDays = (safeDate - dto.HarvestOrImportDate.Date).Days;
                    return BadRequest(new
                    {
                        locked = true,
                        rule = "QUARANTINE_ISOLATION_LOCK",
                        message = $"[KHÓA THU HOẠCH TỰ ĐỘNG]: Luống '{farmLog.PlotCode}' vừa bón/phun '{farmLog.LastInputUsed}' ngày {farmLog.LastApplicationDate:dd/MM/yyyy} " +
                                  $"(cách ly {farmLog.IsolationDays} ngày). Chưa đủ thời gian cách ly (còn thiếu {remainingDays} ngày; chỉ được thu hoạch từ ngày {safeDate:dd/MM/yyyy})!"
                    });
                }

                dto.GrowingAreaCode = cert.GrowingAreaCode ?? "VN-79-CUCHI-MG01";
            }
            else if (dto.SourceType == DomainConstants.SourceDomestic)
            {
                // Nguon 2: Thu mua noi dia truy xuat (Nong trai doi tac)
                if (string.IsNullOrWhiteSpace(dto.ContractNo) || string.IsNullOrWhiteSpace(dto.GrowingAreaCode))
                {
                    return BadRequest(new
                    {
                        locked = true,
                        rule = "MISSING_DOMESTIC_DOSSIER",
                        message = "[KHÓA NHẬP KHO]: Nguồn thu mua nội địa bắt buộc phải có Số hợp đồng nhà cung cấp và Mã vùng trồng!"
                    });
                }

                // Kiem tra san pham nhap co nam trong pham vi san pham duoc cap phep tren giay VietGAP hay khong
                if (!IsProductInCertifiedScope(product.ProductName, cert.AllowedProductScope))
                {
                    return BadRequest(new
                    {
                        locked = true,
                        rule = "OUT_OF_CERTIFIED_SCOPE",
                        message = $"[KHÓA NHẬP KHO TỰ ĐỘNG]: Sản phẩm '{product.ProductName}' NẰM NGOÀI phạm vi sản phẩm được cấp phép trên giấy chứng nhận '{cert.CertificateNo}' (Phạm vi cấp phép: {cert.AllowedProductScope})!"
                    });
                }
            }
            else if (dto.SourceType == DomainConstants.SourceImported)
            {
                // Nguon 3: Nhap khau chinh ngach (Trai cay / rau cu ngoai)
                if (string.IsNullOrWhiteSpace(dto.OriginCountry) ||
                    string.IsNullOrWhiteSpace(dto.CustomsDeclarationNo) ||
                    string.IsNullOrWhiteSpace(dto.PhytosanitaryNo))
                {
                    return BadRequest(new
                    {
                        locked = true,
                        rule = "MISSING_PHYTOSANITARY_OR_CUSTOMS",
                        message = "[KHÓA NHẬP KHO TỰ ĐỘNG]: Hàng nhập khẩu chính ngạch bắt buộc phải có Quốc gia xuất xứ, Số tờ khai hải quan và Số Giấy kiểm dịch thực vật!"
                    });
                }

                // Khoa nhap kho neu chon sai vung nhiet do bao quan (Hang nhap khau phai vao Kho lanh sau DeepCold_Import)
                if (dto.Tier2StorageZone != DomainConstants.ZoneDeepColdImport)
                {
                    return BadRequest(new
                    {
                        locked = true,
                        rule = "WRONG_TEMPERATURE_ZONE",
                        message = "[KHÓA NHẬP KHO TỰ ĐỘNG]: Sai vùng nhiệt độ bảo quản! Trái cây/rau củ nhập khẩu bắt buộc phải lưu tại Kho lạnh sâu Tầng 2 (DeepCold_Import: 0 - 4°C), không được đưa vào Kho mát thường!"
                    });
                }

                if (string.IsNullOrWhiteSpace(dto.PluCode))
                {
                    dto.PluCode = product.PluCode;
                }
            }
            else
            {
                return BadRequest(new { message = "Phân loại nguồn hàng (SourceType) không hợp lệ!" });
            }

            // Kiem tra vung nhiet do chuan cua san pham
            if (dto.Tier2StorageZone != product.RequiredTempZone)
            {
                return BadRequest(new
                {
                    locked = true,
                    rule = "PRODUCT_TEMP_ZONE_MISMATCH",
                    message = $"[KHÓA BẢO QUẢN]: Sản phẩm '{product.ProductName}' yêu cầu vùng nhiệt độ '{product.RequiredTempZone}', nhưng bạn đang chọn '{dto.Tier2StorageZone}'!"
                });
            }

            string prefix = dto.SourceType switch
            {
                DomainConstants.SourceSelfGrown => "LOT-VG",
                DomainConstants.SourceDomestic => "LOT-ND",
                _ => "LOT-NK"
            };
            string batchCode = string.IsNullOrWhiteSpace(dto.BatchCode)
                ? $"{prefix}-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpperInvariant()}"
                : dto.BatchCode.Trim().ToUpperInvariant();

            if (await _db.Batches.AnyAsync(b => b.BatchCode == batchCode))
            {
                return Conflict(new { message = $"Mã lô hàng '{batchCode}' đã tồn tại!" });
            }

            string creator = User.Identity?.Name ?? "farm01";
            var batch = new Batch
            {
                BatchCode = batchCode,
                ProductId = dto.ProductId,
                SourceType = dto.SourceType,
                CertificateId = dto.CertificateId,
                FarmingLogId = dto.SourceType == DomainConstants.SourceSelfGrown ? dto.FarmingLogId : null,
                ContractNo = dto.ContractNo?.Trim(),
                GrowingAreaCode = dto.GrowingAreaCode?.Trim(),
                OriginCountry = dto.OriginCountry?.Trim(),
                CustomsDeclarationNo = dto.CustomsDeclarationNo?.Trim(),
                PhytosanitaryNo = dto.PhytosanitaryNo?.Trim(),
                PhytosanitaryImageUrl = dto.PhytosanitaryImageUrl?.Trim(),
                PluCode = dto.PluCode?.Trim(),
                HarvestOrImportDate = dto.HarvestOrImportDate.Date,
                ExpiryDate = dto.ExpiryDate.Date,
                InitialQty = dto.InitialQty,
                Tier2Qty = 0m, // Chi cong ton Tang 2 sau khi QC dong Dau moc so Phe duyet!
                Tier2StorageZone = dto.Tier2StorageZone,
                Tier1Qty = 0m,
                ApprovalStatus = DomainConstants.BatchPendingQc,
                CreatedByUsername = creator,
                CreatedAt = DateTime.Now
            };

            _db.Batches.Add(batch);
            await _db.SaveChangesAsync();

            _db.StockMovements.Add(new StockMovement
            {
                BatchId = batch.BatchId,
                MovementType = "Create_Draft",
                FromLocation = dto.SourceType,
                ToLocation = "Pending_QC_Gate",
                Quantity = batch.InitialQty,
                Note = $"Khởi tạo hồ sơ lô {batch.BatchCode} chờ QC thẩm định dấu mộc số",
                PerformedByUsername = creator,
                CreatedAt = DateTime.Now
            });
            await _db.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = $"Đã tạo hồ sơ lô hàng '{batch.BatchCode}' ở trạng thái Chờ QC duyệt (Pending_QC)!",
                batch
            });
        }

        // =========================================================================
        // 3. DANH SACH LO HANG & CHI TIET HO SO PHAP LY
        // =========================================================================
        [HttpGet("batches")]
        public async Task<IActionResult> GetBatches([FromQuery] string? status)
        {
            var query = _db.Batches
                .Include(b => b.Product)
                .Include(b => b.Certificate)
                .Include(b => b.FarmingLog)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(b => b.ApprovalStatus == status.Trim());
            }

            var list = await query
                .OrderBy(b => b.ExpiryDate)
                .ThenByDescending(b => b.BatchId)
                .Select(b => new
                {
                    b.BatchId,
                    b.BatchCode,
                    b.ProductId,
                    ProductName = b.Product != null ? b.Product.ProductName : "",
                    SaleMode = b.Product != null ? b.Product.SaleMode : "",
                    UnitName = b.Product != null ? b.Product.UnitName : "",
                    UnitPrice = b.Product != null ? b.Product.Price : 0m,
                    b.SourceType,
                    b.CertificateId,
                    CertificateNo = b.Certificate != null ? b.Certificate.CertificateNo : "",
                    CertOrganization = b.Certificate != null ? b.Certificate.CertOrganization : "",
                    StandardName = b.Certificate != null ? b.Certificate.StandardName : "",
                    HolderName = b.Certificate != null ? b.Certificate.HolderName : "",
                    AllowedProductScope = b.Certificate != null ? b.Certificate.AllowedProductScope : "",
                    AreaHectares = b.Certificate != null ? b.Certificate.AreaHectares : 0m,
                    CertExpiryDate = b.Certificate != null ? b.Certificate.ExpiryDate : DateTime.MinValue,
                    VerifyPortalUrl = b.Certificate != null ? b.Certificate.VerifyPortalUrl : "",
                    CertificateImageUrl = b.Certificate != null ? b.Certificate.CertificateImageUrl : "",
                    b.FarmingLogId,
                    PlotCode = b.FarmingLog != null ? b.FarmingLog.PlotCode : "",
                    b.ContractNo,
                    b.GrowingAreaCode,
                    b.OriginCountry,
                    b.CustomsDeclarationNo,
                    b.PhytosanitaryNo,
                    b.PhytosanitaryImageUrl,
                    b.PluCode,
                    b.HarvestOrImportDate,
                    b.ExpiryDate,
                    IsExpired = b.ExpiryDate.Date < DateTime.Today,
                    b.InitialQty,
                    b.Tier2Qty,
                    b.Tier2StorageZone,
                    b.Tier1Qty,
                    b.SoldQty,
                    b.DisposedQty,
                    b.ApprovalStatus,
                    b.CreatedByUsername,
                    b.ApprovedByUsername,
                    b.ApprovedByFullName,
                    b.ApprovedAt,
                    b.DigitalStampHash,
                    b.QcReviewNotes,
                    b.RecallOrDisposalReason
                })
                .ToListAsync();

            return Ok(list);
        }

        // =========================================================================
        // 4. QUY TRINH "DAU MOC SO" QC (DOC QUYEN VAI TRO QC - CHONG GIAN LAN NOI BO)
        // =========================================================================
        [HttpPost("batches/{id:int}/qc-approve")]
        [Authorize(Roles = "QC")] // CHAN TUYET DOI ca Admin, FarmStaff, Warehouse, Cashier!
        public async Task<IActionResult> ApproveBatchWithDigitalStamp(int id, [FromBody] QcApprovalRequestDto dto)
        {
            var batch = await _db.Batches
                .Include(b => b.Product)
                .Include(b => b.Certificate)
                .Include(b => b.FarmingLog)
                .FirstOrDefaultAsync(b => b.BatchId == id);

            if (batch == null) return NotFound(new { message = "Không tìm thấy lô hàng cần thẩm định!" });

            if (batch.ApprovalStatus != DomainConstants.BatchPendingQc)
            {
                return BadRequest(new { message = $"Chỉ có thể phê duyệt lô đang ở trạng thái Pending_QC (Hiện tại: {batch.ApprovalStatus})!" });
            }

            string qcUsername = User.Identity?.Name ?? "qc01";
            string qcFullName = User.FindFirst("FullName")?.Value ?? qcUsername;
            int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int qcUserId);

            // Nguyen tac bat kiem nhiem chong gian lan
            if (string.Equals(batch.CreatedByUsername, qcUsername, StringComparison.OrdinalIgnoreCase))
            {
                return StatusCode(403, new { message = "Vi phạm quy tắc chống gian lận nội bộ: Người tạo lô không được tự ký Dấu mộc số QC!" });
            }

            // Bat buoc doi chieu du 4 tieu chi thuc te
            if (!dto.CheckedExpiry || !dto.CheckedScope || !dto.CheckedAcreage || !dto.CheckedOrganization)
            {
                return BadRequest(new
                {
                    message = "QC bắt buộc phải thẩm định và tích xác nhận ĐỦ 4 TIÊU CHÍ thực tế (Hạn dùng chứng nhận, Phạm vi sản phẩm, Diện tích vùng trồng, Tổ chức cấp TQC/Vinacontrol/Quacert/GlobalG.A.P.) trước khi đóng dấu mộc số!"
                });
            }

            // Kiem tra lai hieu luc giay chung nhan tai thoi diem ky duyet
            if (batch.Certificate == null || batch.Certificate.Status != "Active" || batch.Certificate.ExpiryDate.Date < DateTime.Today)
            {
                return BadRequest(new { message = "Không thể đóng dấu mộc số: Giấy chứng nhận của lô hàng đã hết hạn hoặc bị đình chỉ!" });
            }

            DateTime approvedAt = DateTime.Now;
            string hmacKey = _config["JwtSettings:DigitalStampHmacKey"] ?? "MocGardenQCStampHmacSecret2124110192!!";
            string digitalStamp = MocGardenDbContext.ComputeDigitalStamp(
                batch.BatchCode, batch.ProductId, batch.SourceType, batch.Certificate.CertificateNo,
                batch.ExpiryDate, qcUsername, approvedAt, hmacKey);

            batch.ApprovalStatus = DomainConstants.BatchApproved;
            batch.QcCheckedExpiry = true;
            batch.QcCheckedScope = true;
            batch.QcCheckedAcreage = true;
            batch.QcCheckedOrganization = true;
            batch.QcReviewNotes = string.IsNullOrWhiteSpace(dto.ReviewNotes)
                ? "Đã đối chiếu đủ 4 tiêu chí pháp lý & hồ sơ gốc, cho phép nhập Kho Tầng 2 và cấp quyền in tem QR."
                : dto.ReviewNotes.Trim();
            batch.ApprovedByUserId = qcUserId > 0 ? qcUserId : 4;
            batch.ApprovedByUsername = qcUsername;
            batch.ApprovedByFullName = qcFullName;
            batch.ApprovedAt = approvedAt;
            batch.DigitalStampHash = digitalStamp;

            // Khi QC dong dau moc so -> Hang chinh thuc duoc tiep nhan vao Tang 2 (Kho bao quan / Kho lanh)
            batch.Tier2Qty = batch.InitialQty;

            _db.StockMovements.Add(new StockMovement
            {
                BatchId = batch.BatchId,
                MovementType = "QC_Approved",
                FromLocation = "Pending_QC_Gate",
                ToLocation = $"Tier2_{batch.Tier2StorageZone}",
                Quantity = batch.InitialQty,
                Note = $"QC {qcFullName} đóng Dấu mộc số [{digitalStamp}] & nhập Kho Tầng 2 ({batch.Tier2StorageZone})",
                PerformedByUsername = qcUsername,
                CreatedAt = approvedAt
            });

            await _db.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = $"Đã đóng Dấu mộc số QC thành công cho lô '{batch.BatchCode}'! Lô hàng đã sẵn sàng tại Tầng 2 và được cấp quyền in tem QR.",
                digitalStampHash = digitalStamp,
                approvedBy = qcFullName,
                approvedAt = approvedAt.ToString("dd/MM/yyyy HH:mm:ss")
            });
        }

        [HttpPost("batches/{id:int}/qc-reject")]
        [Authorize(Roles = "QC")]
        public async Task<IActionResult> RejectBatch(int id, [FromBody] QcRejectRequestDto dto)
        {
            var batch = await _db.Batches.FindAsync(id);
            if (batch == null) return NotFound(new { message = "Không tìm thấy lô hàng!" });

            if (batch.ApprovalStatus != DomainConstants.BatchPendingQc)
            {
                return BadRequest(new { message = "Chỉ có thể từ chối lô đang chờ duyệt (Pending_QC)!" });
            }

            if (string.IsNullOrWhiteSpace(dto.Reason))
            {
                return BadRequest(new { message = "Vui lòng ghi rõ lý do QC từ chối lô hàng!" });
            }

            batch.ApprovalStatus = DomainConstants.BatchRejected;
            batch.QcReviewNotes = dto.Reason.Trim();
            batch.ApprovedByUsername = User.Identity?.Name ?? "qc01";
            batch.ApprovedAt = DateTime.Now;

            await _db.SaveChangesAsync();
            return Ok(new { success = true, message = $"QC đã từ chối lô hàng '{batch.BatchCode}'!" });
        }

        private static bool IsProductInCertifiedScope(string productName, string allowedScope)
        {
            if (string.IsNullOrWhiteSpace(allowedScope)) return false;
            string normProd = productName.Trim().ToLowerInvariant();
            var tokens = allowedScope.Split(new[] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var rawToken in tokens)
            {
                string token = rawToken.Trim().ToLowerInvariant();
                if (token.Length >= 3 && (normProd.Contains(token) || token.Contains(normProd)))
                {
                    return true;
                }
            }
            return false;
        }
    }

    public class CreateFarmingLogDto
    {
        public string PlotCode { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public string SeedVariety { get; set; } = string.Empty;
        public DateTime SowingDate { get; set; } = DateTime.Today.AddDays(-25);
        public string LastInputUsed { get; set; } = string.Empty;
        public DateTime LastApplicationDate { get; set; } = DateTime.Today.AddDays(-8);
        public int IsolationDays { get; set; } = 7;
        public string? CareNotes { get; set; }
    }

    public class CreateBatchDraftDto
    {
        public string? BatchCode { get; set; }
        public int ProductId { get; set; }
        public string SourceType { get; set; } = DomainConstants.SourceSelfGrown;
        public int CertificateId { get; set; }
        public int? FarmingLogId { get; set; }
        public string? ContractNo { get; set; }
        public string? GrowingAreaCode { get; set; }
        public string? OriginCountry { get; set; }
        public string? CustomsDeclarationNo { get; set; }
        public string? PhytosanitaryNo { get; set; }
        public string? PhytosanitaryImageUrl { get; set; }
        public string? PluCode { get; set; }
        public DateTime HarvestOrImportDate { get; set; } = DateTime.Today;
        public DateTime ExpiryDate { get; set; } = DateTime.Today.AddDays(7);
        public decimal InitialQty { get; set; }
        public string Tier2StorageZone { get; set; } = DomainConstants.ZoneCoolVietGap;
    }

    public class QcApprovalRequestDto
    {
        public bool CheckedExpiry { get; set; }
        public bool CheckedScope { get; set; }
        public bool CheckedAcreage { get; set; }
        public bool CheckedOrganization { get; set; }
        public string? ReviewNotes { get; set; }
    }

    public class QcRejectRequestDto
    {
        public string Reason { get; set; } = string.Empty;
    }
}
