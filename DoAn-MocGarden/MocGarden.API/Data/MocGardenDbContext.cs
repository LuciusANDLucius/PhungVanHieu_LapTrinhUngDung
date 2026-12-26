/*
 * Ho ten sinh vien: Phung Van Hieu
 * Ma sinh vien: 2124110192
 * Mo ta: DbContext he thong Do an Moc Garden da tang kem Data Seeding thuc te cho 5 vai tro & 3 nguon hang
 */
using Microsoft.EntityFrameworkCore;
using MocGarden.API.Models;
using System.Security.Cryptography;
using System.Text;

namespace MocGarden.API.Data
{
    public class MocGardenDbContext : DbContext
    {
        public MocGardenDbContext(DbContextOptions<MocGardenDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Certificate> Certificates { get; set; }
        public DbSet<FarmingLog> FarmingLogs { get; set; }
        public DbSet<Batch> Batches { get; set; }
        public DbSet<PackageStamp> PackageStamps { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        public static string ComputeSha256(string raw) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));

        public static string ComputeDigitalStamp(
            string batchCode, int productId, string sourceType, string certNo, DateTime expiryDate, string qcUsername, DateTime approvedAt, string secret = "MocGardenQCStampHmacSecret2124110192!!")
        {
            string payload = $"{batchCode}|{productId}|{sourceType}|{certNo}|{expiryDate:yyyy-MM-dd}|{qcUsername}|{approvedAt:yyyy-MM-ddTHH:mm:ss}";
            byte[] hash = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(payload));
            return "MGSIG-" + Convert.ToHexString(hash)[..32];
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unique Indexes
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<Product>().HasIndex(p => p.SkuBarcode).IsUnique();
            modelBuilder.Entity<Certificate>().HasIndex(c => c.CertificateNo).IsUnique();
            modelBuilder.Entity<Batch>().HasIndex(b => b.BatchCode).IsUnique();
            modelBuilder.Entity<PackageStamp>().HasIndex(s => s.StampCode).IsUnique();
            modelBuilder.Entity<Customer>().HasIndex(c => c.PhoneNumber).IsUnique();
            modelBuilder.Entity<Order>().HasIndex(o => o.OrderCode).IsUnique();

            // Tranh Multiple Cascade Paths trong SQL Server
            modelBuilder.Entity<FarmingLog>()
                .HasOne(f => f.Product)
                .WithMany()
                .HasForeignKey(f => f.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Batch>()
                .HasOne(b => b.Product)
                .WithMany()
                .HasForeignKey(b => b.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Batch>()
                .HasOne(b => b.Certificate)
                .WithMany()
                .HasForeignKey(b => b.CertificateId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Batch>()
                .HasOne(b => b.FarmingLog)
                .WithMany()
                .HasForeignKey(b => b.FarmingLogId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Product)
                .WithMany()
                .HasForeignKey(od => od.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Batch)
                .WithMany()
                .HasForeignKey(od => od.BatchId)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================================================================
            // DATA SEEDING TOAN DIEN CHO DO AN MOC GARDEN
            // =========================================================================
            string defaultPassHash = ComputeSha256("123456");

            // 1. USERS (5 Vai tro doc lap - mat khau chuan: 123456)
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin", PasswordHash = defaultPassHash, FullName = "Phùng Văn Hiếu (Quản trị Hệ thống)", Role = DomainConstants.RoleAdmin, IsActive = true },
                new User { UserId = 2, Username = "farm01", PasswordHash = defaultPassHash, FullName = "Nguyễn Kỹ Thuật (Trang trại Củ Chi)", Role = DomainConstants.RoleFarmStaff, IsActive = true },
                new User { UserId = 3, Username = "farm02", PasswordHash = defaultPassHash, FullName = "Trần Minh Nông (Nhà kính Đà Lạt)", Role = DomainConstants.RoleFarmStaff, IsActive = true },
                new User { UserId = 4, Username = "qc01", PasswordHash = defaultPassHash, FullName = "Lê Thanh Kiểm (Trưởng bộ phận QC - Giữ dấu mộc)", Role = DomainConstants.RoleQC, IsActive = true },
                new User { UserId = 5, Username = "qc02", PasswordHash = defaultPassHash, FullName = "Phạm Bảo Châu (Chuyên viên Thẩm định QC)", Role = DomainConstants.RoleQC, IsActive = true },
                new User { UserId = 6, Username = "warehouse01", PasswordHash = defaultPassHash, FullName = "Đặng Thủ Kho (Quản lý Kho Tầng 2 & Tầng 1)", Role = DomainConstants.RoleWarehouse, IsActive = true },
                new User { UserId = 7, Username = "warehouse02", PasswordHash = defaultPassHash, FullName = "Võ Quốc Tuấn (Thủ kho Lạnh sâu Tầng 2)", Role = DomainConstants.RoleWarehouse, IsActive = true },
                new User { UserId = 8, Username = "cashier01", PasswordHash = defaultPassHash, FullName = "Hoàng Thu Ngân (Quầy POS Tầng 1 - Ca sáng)", Role = DomainConstants.RoleCashier, IsActive = true },
                new User { UserId = 9, Username = "cashier02", PasswordHash = defaultPassHash, FullName = "Bùi Ngọc Ánh (Quầy POS Tầng 1 - Ca chiều)", Role = DomainConstants.RoleCashier, IsActive = true }
            );

            // 2. CATEGORIES
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Rau ăn lá VietGAP (Tự trồng)", Description = "Canh tác tại Trang trại Mộc Garden, bảo quản Kho mát Tầng 2", RequiredTempZone = DomainConstants.ZoneCoolVietGap },
                new Category { CategoryId = 2, CategoryName = "Củ quả Đà Lạt (Đối tác nội địa)", Description = "Thu mua HTX đối tác có mã vùng trồng & VietGAP", RequiredTempZone = DomainConstants.ZoneCoolVietGap },
                new Category { CategoryId = 3, CategoryName = "Trái cây đặc sản Nội địa", Description = "Bơ sáp, cam sành, bưởi da xanh truy xuất vùng trồng", RequiredTempZone = DomainConstants.ZoneCoolVietGap },
                new Category { CategoryId = 4, CategoryName = "Trái cây Nhập khẩu Organic & GlobalG.A.P.", Description = "Bảo quản bắt buộc tại Kho lạnh sâu 0-4°C Tầng 2", RequiredTempZone = DomainConstants.ZoneDeepColdImport }
            );

            // 3. PRODUCTS (Ket hop ca PrePacked va BulkByWeight + PLU)
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, SkuBarcode = "8936001000011", ProductName = "Cải xanh hữu cơ Mộc Garden", CategoryId = 1, SaleMode = DomainConstants.SalePrePacked, UnitName = "Khay 500g", Price = 22000m, DefaultSourceType = DomainConstants.SourceSelfGrown, RequiredTempZone = DomainConstants.ZoneCoolVietGap },
                new Product { ProductId = 2, SkuBarcode = "8936001000028", ProductName = "Xà lách Thủy tinh Mộc Garden", CategoryId = 1, SaleMode = DomainConstants.SalePrePacked, UnitName = "Khay 400g", Price = 28000m, DefaultSourceType = DomainConstants.SourceSelfGrown, RequiredTempZone = DomainConstants.ZoneCoolVietGap },
                new Product { ProductId = 3, SkuBarcode = "8936001000073", ProductName = "Cà chua bi giống Nhật (HTX Đà Lạt)", CategoryId = 2, SaleMode = DomainConstants.SalePrePacked, UnitName = "Hộp 500g", Price = 45000m, DefaultSourceType = DomainConstants.SourceDomestic, RequiredTempZone = DomainConstants.ZoneCoolVietGap },
                new Product { ProductId = 4, SkuBarcode = "8936001000042", ProductName = "Khoai lang mật Đà Lạt (Bán cân)", CategoryId = 2, SaleMode = DomainConstants.SaleBulkByWeight, UnitName = "Kg", Price = 38000m, DefaultSourceType = DomainConstants.SourceDomestic, RequiredTempZone = DomainConstants.ZoneCoolVietGap },
                new Product { ProductId = 5, SkuBarcode = "8936001000127", ProductName = "Bơ sáp 034 Đắk Lắk (Bán cân)", CategoryId = 3, SaleMode = DomainConstants.SaleBulkByWeight, UnitName = "Kg", Price = 68000m, DefaultSourceType = DomainConstants.SourceDomestic, RequiredTempZone = DomainConstants.ZoneCoolVietGap },
                new Product { ProductId = 6, SkuBarcode = "9421001009361", ProductName = "Táo Envy Organic New Zealand (Bán cân)", CategoryId = 4, SaleMode = DomainConstants.SaleBulkByWeight, UnitName = "Kg", Price = 165000m, DefaultSourceType = DomainConstants.SourceImported, RequiredTempZone = DomainConstants.ZoneDeepColdImport, PluCode = "93616" },
                new Product { ProductId = 7, SkuBarcode = "9421001004030", ProductName = "Kiwi Vàng Zespri New Zealand (Hộp 1kg)", CategoryId = 4, SaleMode = DomainConstants.SalePrePacked, UnitName = "Hộp 1kg", Price = 185000m, DefaultSourceType = DomainConstants.SourceImported, RequiredTempZone = DomainConstants.ZoneDeepColdImport, PluCode = "4030" },
                new Product { ProductId = 8, SkuBarcode = "8801001009401", ProductName = "Nho Mẫu Đơn Organic Hàn Quốc", CategoryId = 4, SaleMode = DomainConstants.SalePrePacked, UnitName = "Hộp 600g", Price = 240000m, DefaultSourceType = DomainConstants.SourceImported, RequiredTempZone = DomainConstants.ZoneDeepColdImport, PluCode = "94022" }
            );

            // 4. CERTIFICATES (Bao gom ca giay Active va 1 giay Expired/Suspended de demo Khoa tu dong!)
            modelBuilder.Entity<Certificate>().HasData(
                new Certificate
                {
                    CertificateId = 1,
                    CertificateNo = "VietGAP-TT-TQC-2026-0188",
                    SourceType = DomainConstants.SourceSelfGrown,
                    HolderName = "Trang trại Hữu cơ Mộc Garden - Nông trường Củ Chi",
                    StandardName = "VietGAP",
                    CertOrganization = "TQC CGLOBAL",
                    VerifyPortalUrl = "https://tqc.vn/tra-cuu-chung-nhan",
                    GrowingAreaCode = "VN-79-CUCHI-MG01",
                    AreaHectares = 4.50m,
                    AllowedProductScope = "Cải xanh hữu cơ Mộc Garden, Xà lách Thủy tinh Mộc Garden, Rau muống, Cải bó xôi",
                    IssueDate = new DateTime(2025, 6, 1),
                    ExpiryDate = new DateTime(2028, 6, 1),
                    Status = "Active",
                    CertificateImageUrl = "/uploads/certificates/cert-mocgarden-vietgap.svg"
                },
                new Certificate
                {
                    CertificateId = 2,
                    CertificateNo = "VietGAP-TT-VNC-2026-4092",
                    SourceType = DomainConstants.SourceDomestic,
                    HolderName = "HTX Nông nghiệp Công nghệ cao Đà Lạt Xanh",
                    StandardName = "VietGAP",
                    CertOrganization = "Vinacontrol",
                    VerifyPortalUrl = "https://www.vinacontrol.com.vn/",
                    GrowingAreaCode = "VN-68-DALAT-DL09",
                    AreaHectares = 12.00m,
                    AllowedProductScope = "Cà chua bi giống Nhật (HTX Đà Lạt), Khoai lang mật Đà Lạt (Bán cân), Bơ sáp 034 Đắk Lắk (Bán cân)",
                    IssueDate = new DateTime(2025, 3, 15),
                    ExpiryDate = new DateTime(2027, 12, 31),
                    Status = "Active",
                    CertificateImageUrl = "/uploads/certificates/cert-dalat-partner-vietgap.svg"
                },
                new Certificate
                {
                    CertificateId = 3,
                    CertificateNo = "GGN-4059883192004-USDA",
                    SourceType = DomainConstants.SourceImported,
                    HolderName = "Hawke's Bay Organic Orchards Ltd. (New Zealand)",
                    StandardName = "GlobalG.A.P. & USDA Organic",
                    CertOrganization = "GlobalG.A.P. / BioGro NZ",
                    VerifyPortalUrl = "https://database.globalgap.org/",
                    GrowingAreaCode = "NZ-HB-ORCHARD-08",
                    AreaHectares = 48.00m,
                    AllowedProductScope = "Táo Envy Organic New Zealand (Bán cân), Kiwi Vàng Zespri New Zealand (Hộp 1kg), Nho Mẫu Đơn Organic Hàn Quốc",
                    IssueDate = new DateTime(2025, 1, 10),
                    ExpiryDate = new DateTime(2027, 10, 30),
                    Status = "Active",
                    CertificateImageUrl = "/uploads/certificates/cert-globalgap-import.svg"
                },
                new Certificate
                {
                    CertificateId = 4,
                    CertificateNo = "VietGAP-QC-EXPIRED-2024-99",
                    SourceType = DomainConstants.SourceDomestic,
                    HolderName = "Nông trại Liên Kết Cũ (Đã hết hạn giấy phép - Dùng test khóa tự động)",
                    StandardName = "VietGAP",
                    CertOrganization = "Quacert",
                    VerifyPortalUrl = "https://quacert.gov.vn/",
                    GrowingAreaCode = "VN-75-BIENHOA-03",
                    AreaHectares = 2.10m,
                    AllowedProductScope = "Cà chua bi giống Nhật (HTX Đà Lạt)",
                    IssueDate = new DateTime(2023, 1, 1),
                    ExpiryDate = new DateTime(2025, 1, 1),
                    Status = "Expired",
                    CertificateImageUrl = "/uploads/certificates/cert-dalat-partner-vietgap.svg"
                }
            );

            // 5. FARMING LOGS (2 luong da du thoi gian cach ly + 1 luong CHUA DU ngay cach ly de demo Khoa thu hoach!)
            modelBuilder.Entity<FarmingLog>().HasData(
                new FarmingLog
                {
                    FarmingLogId = 1,
                    PlotCode = "LUONG-A01",
                    ProductId = 1,
                    SeedVariety = "Giống Cải xanh mỡ F1 Điền Trang",
                    SowingDate = new DateTime(2026, 11, 20),
                    LastInputUsed = "Phân trùn quế hữu cơ & Chế phẩm vi sinh Trichoderma",
                    LastApplicationDate = new DateTime(2026, 12, 12),
                    IsolationDays = 7, // SafeHarvestDate = 19/12/2026 -> ĐÃ ĐỦ CÁCH LY
                    RecordedByUsername = "farm01",
                    CareNotes = "Tưới nhỏ giọt nước giếng lọc, không sâu bệnh, đủ tiêu chuẩn cắt gốc."
                },
                new FarmingLog
                {
                    FarmingLogId = 2,
                    PlotCode = "NHAKINH-B02",
                    ProductId = 2,
                    SeedVariety = "Xà lách Thủy tinh Rijk Zwaan (Hà Lan)",
                    SowingDate = new DateTime(2026, 11, 18),
                    LastInputUsed = "Dịch đạm cá hữu cơ vi sinh",
                    LastApplicationDate = new DateTime(2026, 12, 14),
                    IsolationDays = 7, // SafeHarvestDate = 21/12/2026 -> ĐÃ ĐỦ CÁCH LY
                    RecordedByUsername = "farm02",
                    CareNotes = "Trồng thủy canh hồi lưu trong nhà màng, lá giòn ngọt."
                },
                new FarmingLog
                {
                    FarmingLogId = 3,
                    PlotCode = "LUONG-C05-CACHLY",
                    ProductId = 1,
                    SeedVariety = "Cải xanh hữu cơ lứa mới",
                    SowingDate = new DateTime(2026, 12, 5),
                    LastInputUsed = "Chế phẩm thảo mộc tỏi ớt sinh học phòng rầy",
                    LastApplicationDate = new DateTime(2026, 12, 24),
                    IsolationDays = 10, // SafeHarvestDate = 03/01/2027 -> CHƯA ĐỦ NGÀY CÁCH LY (Dùng test khóa thu hoạch!)
                    RecordedByUsername = "farm01",
                    CareNotes = "Vừa phun thảo mộc sinh học ngày 24/12, đang trong thời gian cách ly 10 ngày."
                }
            );

            // 6. BATCHES (Phu du 3 nguon hang, FEFO 2 lo cung san pham, 1 lo Pending_QC, va 1 lo Recalled/Het han de test canh bao QR!)
            DateTime qcApproveTime1 = new DateTime(2026, 12, 23, 8, 30, 0);
            DateTime qcApproveTime2 = new DateTime(2026, 12, 24, 9, 0, 0);
            DateTime qcApproveTime3 = new DateTime(2026, 12, 22, 14, 15, 0);
            DateTime qcApproveTime4 = new DateTime(2026, 12, 20, 10, 0, 0);

            string stamp1 = ComputeDigitalStamp("LOT-VG-202612-01", 1, DomainConstants.SourceSelfGrown, "VietGAP-TT-TQC-2026-0188", new DateTime(2026, 12, 30), "qc01", qcApproveTime1);
            string stamp2 = ComputeDigitalStamp("LOT-VG-202612-02", 1, DomainConstants.SourceSelfGrown, "VietGAP-TT-TQC-2026-0188", new DateTime(2027, 1, 4), "qc01", qcApproveTime2);
            string stamp3 = ComputeDigitalStamp("LOT-ND-202612-01", 3, DomainConstants.SourceDomestic, "VietGAP-TT-VNC-2026-4092", new DateTime(2027, 1, 5), "qc01", qcApproveTime3);
            string stamp4 = ComputeDigitalStamp("LOT-NK-202612-01", 6, DomainConstants.SourceImported, "GGN-4059883192004-USDA", new DateTime(2027, 2, 15), "qc01", qcApproveTime4);
            string stamp5 = ComputeDigitalStamp("LOT-ND-OLD-EXPIRED", 3, DomainConstants.SourceDomestic, "VietGAP-TT-VNC-2026-4092", new DateTime(2026, 12, 20), "qc01", new DateTime(2026, 12, 10, 8, 0, 0));

            modelBuilder.Entity<Batch>().HasData(
                // Lô 1: Tự trồng VietGAP - Cải xanh (Hết hạn sớm hơn: 30/12 -> Ưu tiên FEFO trên Kệ Tầng 1)
                new Batch
                {
                    BatchId = 1,
                    BatchCode = "LOT-VG-202612-01",
                    ProductId = 1,
                    SourceType = DomainConstants.SourceSelfGrown,
                    CertificateId = 1,
                    FarmingLogId = 1,
                    GrowingAreaCode = "VN-79-CUCHI-MG01",
                    HarvestOrImportDate = new DateTime(2026, 12, 23),
                    ExpiryDate = new DateTime(2026, 12, 30),
                    InitialQty = 30m,
                    Tier2Qty = 10m,
                    Tier2StorageZone = DomainConstants.ZoneCoolVietGap,
                    Tier1Qty = 18m,
                    SoldQty = 2m,
                    DisposedQty = 0m,
                    ApprovalStatus = DomainConstants.BatchApproved,
                    QcCheckedExpiry = true,
                    QcCheckedScope = true,
                    QcCheckedAcreage = true,
                    QcCheckedOrganization = true,
                    QcReviewNotes = "Đã đối chiếu sổ canh tác LUONG-A01 (đủ 7 ngày cách ly) và chứng nhận TQC còn hiệu lực.",
                    CreatedByUsername = "farm01",
                    CreatedAt = new DateTime(2026, 12, 23, 7, 15, 0),
                    ApprovedByUserId = 4,
                    ApprovedByUsername = "qc01",
                    ApprovedByFullName = "Lê Thanh Kiểm (Trưởng bộ phận QC)",
                    ApprovedAt = qcApproveTime1,
                    DigitalStampHash = stamp1
                },
                // Lô 2: Tự trồng VietGAP - Cải xanh lứa sau (Hết hạn muộn hơn: 04/01/2027 -> Đang nằm ở Tầng 2 chờ FEFO sau Lô 1!)
                new Batch
                {
                    BatchId = 2,
                    BatchCode = "LOT-VG-202612-02",
                    ProductId = 1,
                    SourceType = DomainConstants.SourceSelfGrown,
                    CertificateId = 1,
                    FarmingLogId = 1,
                    GrowingAreaCode = "VN-79-CUCHI-MG01",
                    HarvestOrImportDate = new DateTime(2026, 12, 24),
                    ExpiryDate = new DateTime(2027, 1, 4),
                    InitialQty = 25m,
                    Tier2Qty = 25m,
                    Tier2StorageZone = DomainConstants.ZoneCoolVietGap,
                    Tier1Qty = 0m,
                    SoldQty = 0m,
                    DisposedQty = 0m,
                    ApprovalStatus = DomainConstants.BatchApproved,
                    QcCheckedExpiry = true,
                    QcCheckedScope = true,
                    QcCheckedAcreage = true,
                    QcCheckedOrganization = true,
                    QcReviewNotes = "Đạt chuẩn VietGAP TQC, lưu kho mát Tầng 2 chờ xuất FEFO sau LOT-VG-202612-01.",
                    CreatedByUsername = "farm01",
                    CreatedAt = new DateTime(2026, 12, 24, 8, 0, 0),
                    ApprovedByUserId = 4,
                    ApprovedByUsername = "qc01",
                    ApprovedByFullName = "Lê Thanh Kiểm (Trưởng bộ phận QC)",
                    ApprovedAt = qcApproveTime2,
                    DigitalStampHash = stamp2
                },
                // Lô 3: Thu mua Nội địa đối tác - Cà chua bi Đà Lạt (PrePacked)
                new Batch
                {
                    BatchId = 3,
                    BatchCode = "LOT-ND-202612-01",
                    ProductId = 3,
                    SourceType = DomainConstants.SourceDomestic,
                    CertificateId = 2,
                    ContractNo = "HD-DLX-2026/128",
                    GrowingAreaCode = "VN-68-DALAT-DL09",
                    HarvestOrImportDate = new DateTime(2026, 12, 22),
                    ExpiryDate = new DateTime(2027, 1, 5),
                    InitialQty = 40m,
                    Tier2Qty = 20m,
                    Tier2StorageZone = DomainConstants.ZoneCoolVietGap,
                    Tier1Qty = 20m,
                    SoldQty = 0m,
                    DisposedQty = 0m,
                    ApprovalStatus = DomainConstants.BatchApproved,
                    QcCheckedExpiry = true,
                    QcCheckedScope = true,
                    QcCheckedAcreage = true,
                    QcCheckedOrganization = true,
                    QcReviewNotes = "Hợp đồng HTX Đà Lạt Xanh hợp lệ, chứng nhận Vinacontrol khớp phạm vi Cà chua bi.",
                    CreatedByUsername = "warehouse01",
                    CreatedAt = new DateTime(2026, 12, 22, 13, 0, 0),
                    ApprovedByUserId = 4,
                    ApprovedByUsername = "qc01",
                    ApprovedByFullName = "Lê Thanh Kiểm (Trưởng bộ phận QC)",
                    ApprovedAt = qcApproveTime3,
                    DigitalStampHash = stamp3
                },
                // Lô 4: Nhập khẩu chính ngạch - Táo Envy Organic New Zealand (BulkByWeight - Bán cân theo Kg, PLU 93616)
                new Batch
                {
                    BatchId = 4,
                    BatchCode = "LOT-NK-202612-01",
                    ProductId = 6,
                    SourceType = DomainConstants.SourceImported,
                    CertificateId = 3,
                    OriginCountry = "New Zealand",
                    CustomsDeclarationNo = "TK-105889234110/NK",
                    PhytosanitaryNo = "PHYTO-NZ-2026-77812",
                    PhytosanitaryImageUrl = "/uploads/certificates/cert-phyto-import.svg",
                    PluCode = "93616",
                    HarvestOrImportDate = new DateTime(2026, 12, 20),
                    ExpiryDate = new DateTime(2027, 2, 15),
                    InitialQty = 80.000m,
                    Tier2Qty = 50.000m,
                    Tier2StorageZone = DomainConstants.ZoneDeepColdImport,
                    Tier1Qty = 28.500m,
                    SoldQty = 1.500m,
                    DisposedQty = 0m,
                    ApprovalStatus = DomainConstants.BatchApproved,
                    QcCheckedExpiry = true,
                    QcCheckedScope = true,
                    QcCheckedAcreage = true,
                    QcCheckedOrganization = true,
                    QcReviewNotes = "Đủ tờ khai hải quan, giấy kiểm dịch thực vật New Zealand, mã PLU đầu 9 (Organic), lưu Kho lạnh sâu 2°C.",
                    CreatedByUsername = "warehouse02",
                    CreatedAt = new DateTime(2026, 12, 20, 9, 0, 0),
                    ApprovedByUserId = 4,
                    ApprovedByUsername = "qc01",
                    ApprovedByFullName = "Lê Thanh Kiểm (Trưởng bộ phận QC)",
                    ApprovedAt = qcApproveTime4,
                    DigitalStampHash = stamp4
                },
                // Lô 5: Lệnh thu hoạch nháp đang chờ QC đóng Dấu mộc số (Pending_QC)
                new Batch
                {
                    BatchId = 5,
                    BatchCode = "LOT-VG-202612-03",
                    ProductId = 2,
                    SourceType = DomainConstants.SourceSelfGrown,
                    CertificateId = 1,
                    FarmingLogId = 2,
                    GrowingAreaCode = "VN-79-CUCHI-MG01",
                    HarvestOrImportDate = new DateTime(2026, 12, 25),
                    ExpiryDate = new DateTime(2027, 1, 3),
                    InitialQty = 35m,
                    Tier2Qty = 0m,
                    Tier2StorageZone = DomainConstants.ZoneCoolVietGap,
                    Tier1Qty = 0m,
                    SoldQty = 0m,
                    DisposedQty = 0m,
                    ApprovalStatus = DomainConstants.BatchPendingQc,
                    CreatedByUsername = "farm02",
                    CreatedAt = new DateTime(2026, 12, 25, 16, 0, 0)
                },
                // Lô 6: Lô đã hết hạn & thu hồi (Dùng để demo khóa bán tự động trên POS & Cảnh báo Đỏ khi quét QR cũ!)
                new Batch
                {
                    BatchId = 6,
                    BatchCode = "LOT-ND-OLD-EXPIRED",
                    ProductId = 3,
                    SourceType = DomainConstants.SourceDomestic,
                    CertificateId = 2,
                    ContractNo = "HD-DLX-2026/099",
                    GrowingAreaCode = "VN-68-DALAT-DL09",
                    HarvestOrImportDate = new DateTime(2026, 12, 10),
                    ExpiryDate = new DateTime(2026, 12, 20), // ĐÃ HẾT HẠN (< 26/12/2026)
                    InitialQty = 15m,
                    Tier2Qty = 0m,
                    Tier2StorageZone = DomainConstants.ZoneCoolVietGap,
                    Tier1Qty = 0m,
                    SoldQty = 10m,
                    DisposedQty = 5m,
                    ApprovalStatus = DomainConstants.BatchRecalled,
                    QcCheckedExpiry = true,
                    QcCheckedScope = true,
                    QcCheckedAcreage = true,
                    QcCheckedOrganization = true,
                    CreatedByUsername = "warehouse01",
                    CreatedAt = new DateTime(2026, 12, 10, 7, 30, 0),
                    ApprovedByUserId = 4,
                    ApprovedByUsername = "qc01",
                    ApprovedByFullName = "Lê Thanh Kiểm (Trưởng bộ phận QC)",
                    ApprovedAt = new DateTime(2026, 12, 10, 8, 0, 0),
                    DigitalStampHash = stamp5,
                    RecallOrDisposalReason = "Lô hàng đã quá hạn sử dụng ngày 20/12/2026 - Đã xuất hủy 5 hộp tồn cuối và khóa mã QR."
                }
            );

            // 7. CUSTOMERS
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Minh Anh", PhoneNumber = "0901122334", Address = "12 Nguyễn Trãi, Phường Chợ Lớn, TP.HCM", RewardPoints = 180, MembershipRank = "Vàng" },
                new Customer { CustomerId = 2, CustomerName = "Trần Thu Thảo", PhoneNumber = "0918877665", Address = "45 Lê Văn Sỹ, Phường Nhiêu Lộc, TP.HCM", RewardPoints = 95, MembershipRank = "Bạc" },
                new Customer { CustomerId = 3, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "102 Quang Trung, Phường Hạnh Thông, TP.HCM", RewardPoints = 540, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 15, CustomerName = "Khách vãng lai Mộc Garden", PhoneNumber = "0900000000", Address = "Quầy bán lẻ Tầng 1 - Mộc Garden", RewardPoints = 0, MembershipRank = "Chuẩn" }
            );

            // 8. ORDERS & ORDERDETAILS MAU
            modelBuilder.Entity<Order>().HasData(
                new Order
                {
                    OrderId = 1,
                    OrderCode = "HD-MG-20261224-001",
                    CreatedDate = new DateTime(2026, 12, 24, 17, 20, 0),
                    CustomerId = 1,
                    CashierUsername = "cashier01",
                    TotalLines = 3,
                    FinalAmount = 291500m,
                    RewardPoints = 29
                }
            );

            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, BatchId = 1, StampCode = "MG-VG01-0001", SaleMode = DomainConstants.SalePrePacked, Quantity = 1m, UnitPrice = 22000m, LineTotal = 22000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 1, BatchId = 1, StampCode = "MG-VG01-0002", SaleMode = DomainConstants.SalePrePacked, Quantity = 1m, UnitPrice = 22000m, LineTotal = 22000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 1, ProductId = 6, BatchId = 4, StampCode = null, SaleMode = DomainConstants.SaleBulkByWeight, Quantity = 1.500m, UnitPrice = 165000m, LineTotal = 247500m }
            );

            // 9. PACKAGE STAMPS (Tem Serial tung khay PrePacked: co tem ĐÃ BÁN để demo cảnh báo chống giả, và các tem ĐANG TRÊN KỆ TẦNG 1 để quét POS!)
            modelBuilder.Entity<PackageStamp>().HasData(
                new PackageStamp { StampId = 1, StampCode = "MG-VG01-0001", BatchId = 1, PrintedAt = new DateTime(2026, 12, 23, 9, 0, 0), PrintedByUsername = "warehouse01", Status = "Sold", SoldOrderId = 1, SoldAt = new DateTime(2026, 12, 24, 17, 20, 0), CustomerScanCount = 2 },
                new PackageStamp { StampId = 2, StampCode = "MG-VG01-0002", BatchId = 1, PrintedAt = new DateTime(2026, 12, 23, 9, 0, 0), PrintedByUsername = "warehouse01", Status = "Sold", SoldOrderId = 1, SoldAt = new DateTime(2026, 12, 24, 17, 20, 0), CustomerScanCount = 1 },
                new PackageStamp { StampId = 3, StampCode = "MG-VG01-0003", BatchId = 1, PrintedAt = new DateTime(2026, 12, 23, 9, 0, 0), PrintedByUsername = "warehouse01", Status = "OnShelf_Tier1" },
                new PackageStamp { StampId = 4, StampCode = "MG-VG01-0004", BatchId = 1, PrintedAt = new DateTime(2026, 12, 23, 9, 0, 0), PrintedByUsername = "warehouse01", Status = "OnShelf_Tier1" },
                new PackageStamp { StampId = 5, StampCode = "MG-VG01-0005", BatchId = 1, PrintedAt = new DateTime(2026, 12, 23, 9, 0, 0), PrintedByUsername = "warehouse01", Status = "OnShelf_Tier1" },
                new PackageStamp { StampId = 6, StampCode = "MG-ND01-0001", BatchId = 3, PrintedAt = new DateTime(2026, 12, 22, 15, 0, 0), PrintedByUsername = "warehouse01", Status = "OnShelf_Tier1" },
                new PackageStamp { StampId = 7, StampCode = "MG-ND01-0002", BatchId = 3, PrintedAt = new DateTime(2026, 12, 22, 15, 0, 0), PrintedByUsername = "warehouse01", Status = "OnShelf_Tier1" },
                new PackageStamp { StampId = 8, StampCode = "MG-OLD-EXP01", BatchId = 6, PrintedAt = new DateTime(2026, 12, 10, 9, 0, 0), PrintedByUsername = "warehouse01", Status = "Recalled_Or_Disposed" }
            );

            // 10. STOCK MOVEMENTS MAU
            modelBuilder.Entity<StockMovement>().HasData(
                new StockMovement { MovementId = 1, BatchId = 1, MovementType = "QC_Approved", FromLocation = "Farm_CuChi", ToLocation = "Tier2_Cool_VietGAP", Quantity = 30m, Note = "QC Lê Thanh Kiểm đóng dấu mộc số & nhập Kho mát Tầng 2", PerformedByUsername = "qc01", CreatedAt = qcApproveTime1 },
                new StockMovement { MovementId = 2, BatchId = 1, MovementType = "Transfer_Tier2_To_Tier1_FEFO", FromLocation = "Tier2_Cool_VietGAP", ToLocation = "Tier1_RetailShelf", Quantity = 20m, Note = "Xuất FEFO xuống kệ bán lẻ Tầng 1", PerformedByUsername = "warehouse01", CreatedAt = new DateTime(2026, 12, 23, 9, 10, 0) },
                new StockMovement { MovementId = 3, BatchId = 4, MovementType = "QC_Approved", FromLocation = "Import_Port", ToLocation = "Tier2_DeepCold_Import", Quantity = 80m, Note = "Nhập Táo Envy Organic vào Kho lạnh sâu 2°C Tầng 2", PerformedByUsername = "qc01", CreatedAt = qcApproveTime4 },
                new StockMovement { MovementId = 4, BatchId = 4, MovementType = "Transfer_Tier2_To_Tier1_FEFO", FromLocation = "Tier2_DeepCold_Import", ToLocation = "Tier1_RetailShelf", Quantity = 30m, Note = "Đưa ra tủ mát trưng bày hàng cân Tầng 1", PerformedByUsername = "warehouse02", CreatedAt = new DateTime(2026, 12, 21, 8, 0, 0) },
                new StockMovement { MovementId = 5, BatchId = 6, MovementType = "Disposal_Expired", FromLocation = "Tier1_RetailShelf", ToLocation = "Disposed_Waste", Quantity = 5m, Note = "Xuất hủy 5 hộp cà chua quá hạn ngày 20/12 & khóa mã QR", PerformedByUsername = "warehouse01", CreatedAt = new DateTime(2026, 12, 21, 7, 30, 0) }
            );
        }
    }
}
