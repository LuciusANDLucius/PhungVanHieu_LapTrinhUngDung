/*
 * Ho ten sinh vien: Phung Van Hieu
 * Ma sinh vien: 2414110192
 * Do an: Thiet ke va Lap trinh Phan mem Quan ly Kho hang va Ban hang da tang - Tiem Rau cu qua sach Moc Garden
 * Mo ta: Tap hop 10 thuc the CSDL chuan 3NF phuc vu Truy xuat 3 nguon hang, Dau moc so QC, Kho da tang FEFO & Tem Serial chong gia
 */
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MocGarden.API.Models
{
    public static class DomainConstants
    {
        // 5 Vai tro he thong (4 vai tro van hanh doc lap + Admin giam sat/quan tri danh muc)
        public const string RoleAdmin = "Admin";
        public const string RoleFarmStaff = "FarmStaff";
        public const string RoleQC = "QC";
        public const string RoleWarehouse = "Warehouse";
        public const string RoleCashier = "Cashier";

        // 3 Nguon hang dau vao
        public const string SourceSelfGrown = "SelfGrown_VietGAP";      // 1. Tu trong chuan VietGAP (Trang trai Moc Garden)
        public const string SourceDomestic = "Domestic_Partner";        // 2. Thu mua noi dia truy xuat (Nong trai doi tac)
        public const string SourceImported = "Imported_Official";       // 3. Nhap khau chinh ngach (Trai cay/rau cu ngoai)

        // Vung nhiet do bao quan Tang 2
        public const string ZoneCoolVietGap = "Cool_VietGAP";           // Kho mat (5 - 12°C) cho rau cu VietGAP
        public const string ZoneDeepColdImport = "DeepCold_Import";     // Kho lanh sau (0 - 4°C) cho trai cay nhap khau

        // 2 Hinh thuc ban hang tai Tang 1
        public const string SalePrePacked = "PrePacked";                // Hang dong goi san (quet 1 tem Serial = 1 khay/tui)
        public const string SaleBulkByWeight = "BulkByWeight";          // Hang ban can (1 QR Lo tai ke, tru ton theo kg)

        // Trang thai quy trinh Dau moc so QC
        public const string BatchPendingQc = "Pending_QC";
        public const string BatchApproved = "Approved";
        public const string BatchRejected = "Rejected";
        public const string BatchRecalled = "Recalled";
    }

    // 1. TAI KHOAN & PHAN QUYEN 5 VAI TRO
    [Table("Users")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        [Required, StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string Role { get; set; } = DomainConstants.RoleCashier;

        public bool IsActive { get; set; } = true;
    }

    // 2. NHOM HANG HOA & VUNG NHIET DO CHUAN
    [Table("Categories")]
    public class Category
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CategoryId { get; set; }

        [Required, StringLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Description { get; set; }

        [Required, StringLength(30)]
        public string RequiredTempZone { get; set; } = DomainConstants.ZoneCoolVietGap;

        [JsonIgnore]
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }

    // 3. DANH MUC SAN PHAM (PHAN BIET PREPACKED vs BULKBYWEIGHT, MA PLU, VUNG NHIET DO)
    [Table("Products")]
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }

        [Required, StringLength(50)]
        public string SkuBarcode { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string ProductName { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        [Required, StringLength(30)]
        public string SaleMode { get; set; } = DomainConstants.SalePrePacked; // PrePacked | BulkByWeight

        [Required, StringLength(30)]
        public string UnitName { get; set; } = "Khay 500g"; // Khay 500g | Bó 400g | Kg

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required, StringLength(30)]
        public string DefaultSourceType { get; set; } = DomainConstants.SourceSelfGrown;

        [Required, StringLength(30)]
        public string RequiredTempZone { get; set; } = DomainConstants.ZoneCoolVietGap;

        // Ma PLU tren trai cay nhap khau (VD: 93616 = Organic Apple, 4011 = Standard Banana)
        [StringLength(15)]
        public string? PluCode { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public virtual Category? Category { get; set; }
    }

    // 4. HO SO GIAY CHUNG NHAN & NHA CUNG CAP (VIETGAP / GLOBALG.A.P. / USDA ORGANIC)
    [Table("Certificates")]
    public class Certificate
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CertificateId { get; set; }

        [Required, StringLength(60)]
        public string CertificateNo { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string SourceType { get; set; } = DomainConstants.SourceSelfGrown;

        [Required, StringLength(150)]
        public string HolderName { get; set; } = string.Empty; // Trang trai Moc Garden / Doi tac / Nha xuat khau

        [Required, StringLength(50)]
        public string StandardName { get; set; } = "VietGAP"; // VietGAP | GlobalG.A.P. | USDA Organic | EU Organic

        [Required, StringLength(80)]
        public string CertOrganization { get; set; } = "TQC"; // TQC | Vinacontrol | Quacert | GlobalG.A.P. Secretariat | USDA

        [Required, StringLength(255)]
        public string VerifyPortalUrl { get; set; } = string.Empty; // Link cong tra cuu doc lap

        [StringLength(60)]
        public string? GrowingAreaCode { get; set; } // Ma vung trong (VD: VN-79-CUCHI-01)

        [Column(TypeName = "decimal(10,2)")]
        public decimal AreaHectares { get; set; } // Dien tich vung trong (ha)

        [Required, StringLength(400)]
        public string AllowedProductScope { get; set; } = string.Empty; // Pham vi san pham duoc cap phep tren giay

        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; } = "Active"; // Active | Suspended | Expired

        [StringLength(255)]
        public string? CertificateImageUrl { get; set; } // Anh chup chung tu goc
    }

    // 5. NHAT KY CANH TAC TAI TANG TRANG TRAI (CHO HANG TU TRONG VIETGAP)
    [Table("FarmingLogs")]
    public class FarmingLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FarmingLogId { get; set; }

        [Required, StringLength(40)]
        public string PlotCode { get; set; } = string.Empty; // Luong trong: LUONG-A01, NHAKINH-B02

        public int ProductId { get; set; }

        [Required, StringLength(100)]
        public string SeedVariety { get; set; } = string.Empty; // Giong cay trong

        public DateTime SowingDate { get; set; } // Ngay gieo trong

        [Required, StringLength(150)]
        public string LastInputUsed { get; set; } = string.Empty; // Phan bon huu co / che pham sinh hoc

        public DateTime LastApplicationDate { get; set; } // Ngay phun/bon gan nhat

        public int IsolationDays { get; set; } // Thoi gian cach ly bat buoc (ngay)

        [NotMapped]
        public DateTime SafeHarvestDate => LastApplicationDate.Date.AddDays(IsolationDays);

        [Required, StringLength(50)]
        public string RecordedByUsername { get; set; } = string.Empty;

        [StringLength(300)]
        public string? CareNotes { get; set; }

        [ForeignKey(nameof(ProductId))]
        public virtual Product? Product { get; set; }
    }

    // 6. LO HANG (BATCHES) - TRUNG TAM QUAN LY 3 NGUON HANG, DAU MOC SO QC & TON KHO DA TANG
    [Table("Batches")]
    public class Batch
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BatchId { get; set; }

        [Required, StringLength(50)]
        public string BatchCode { get; set; } = string.Empty; // VD: LOT-VG-202612-01

        public int ProductId { get; set; }

        [Required, StringLength(30)]
        public string SourceType { get; set; } = DomainConstants.SourceSelfGrown;

        public int CertificateId { get; set; }

        public int? FarmingLogId { get; set; } // Bat buoc neu SourceType == SelfGrown_VietGAP

        // Ho so Thu mua noi dia (Domestic_Partner)
        [StringLength(60)]
        public string? ContractNo { get; set; }

        [StringLength(60)]
        public string? GrowingAreaCode { get; set; }

        // Ho so Nhap khau chinh ngach (Imported_Official)
        [StringLength(60)]
        public string? OriginCountry { get; set; }

        [StringLength(60)]
        public string? CustomsDeclarationNo { get; set; }

        [StringLength(60)]
        public string? PhytosanitaryNo { get; set; }

        [StringLength(255)]
        public string? PhytosanitaryImageUrl { get; set; }

        [StringLength(15)]
        public string? PluCode { get; set; }

        // Thoi gian thu hoach/nhap kho & Han su dung (phuc vu FEFO va khoa ban tu dong)
        public DateTime HarvestOrImportDate { get; set; }
        public DateTime ExpiryDate { get; set; }

        // Khoi luong / So luong da tang (decimal(18,3) ho tro ca Khay nguyen va Kg le)
        [Column(TypeName = "decimal(18,3)")]
        public decimal InitialQty { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal Tier2Qty { get; set; } // Ton Tang 2 (Kho bao quan / Kho lanh)

        [Required, StringLength(30)]
        public string Tier2StorageZone { get; set; } = DomainConstants.ZoneCoolVietGap;

        [Column(TypeName = "decimal(18,3)")]
        public decimal Tier1Qty { get; set; } // Ton Tang 1 (Quay ban le FEFO)

        [Column(TypeName = "decimal(18,3)")]
        public decimal SoldQty { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal DisposedQty { get; set; }

        // Quy trinh "Dau moc so" QC (Approval Workflow)
        [Required, StringLength(30)]
        public string ApprovalStatus { get; set; } = DomainConstants.BatchPendingQc; // Pending_QC | Approved | Rejected | Recalled

        public bool QcCheckedExpiry { get; set; }
        public bool QcCheckedScope { get; set; }
        public bool QcCheckedAcreage { get; set; }
        public bool QcCheckedOrganization { get; set; }

        [StringLength(300)]
        public string? QcReviewNotes { get; set; }

        [Required, StringLength(50)]
        public string CreatedByUsername { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int? ApprovedByUserId { get; set; }

        [StringLength(50)]
        public string? ApprovedByUsername { get; set; }

        [StringLength(100)]
        public string? ApprovedByFullName { get; set; }

        public DateTime? ApprovedAt { get; set; }

        // Ma xac thuc so (DigitalStampHash HMAC-SHA256) sinh ra khi QC bam Phe duyet nguon
        [StringLength(128)]
        public string? DigitalStampHash { get; set; }

        [StringLength(250)]
        public string? RecallOrDisposalReason { get; set; }

        [ForeignKey(nameof(ProductId))]
        public virtual Product? Product { get; set; }

        [ForeignKey(nameof(CertificateId))]
        public virtual Certificate? Certificate { get; set; }

        [ForeignKey(nameof(FarmingLogId))]
        public virtual FarmingLog? FarmingLog { get; set; }
    }

    // 7. TEM DINH DANH SERIAL TUNG KHAY/TUI CHO HANG PREPACKED (CHONG SAO CHEP TEM)
    [Table("PackageStamps")]
    public class PackageStamp
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int StampId { get; set; }

        [Required, StringLength(60)]
        public string StampCode { get; set; } = string.Empty; // VD: MG-VG01-0001

        public int BatchId { get; set; }

        public DateTime PrintedAt { get; set; } = DateTime.Now;

        [Required, StringLength(50)]
        public string PrintedByUsername { get; set; } = string.Empty;

        // Active_Tier2 | OnShelf_Tier1 | Sold | Recalled_Or_Disposed
        [Required, StringLength(30)]
        public string Status { get; set; } = "OnShelf_Tier1";

        public int? SoldOrderId { get; set; }
        public DateTime? SoldAt { get; set; }

        public int CustomerScanCount { get; set; } = 0;
        public DateTime? LastScannedAt { get; set; }

        [ForeignKey(nameof(BatchId))]
        public virtual Batch? Batch { get; set; }
    }

    // 8. LICH SU LUAN CHUYEN KHO DA TANG & XUAT HUY HAO HUT (STOCK DISPOSAL)
    [Table("StockMovements")]
    public class StockMovement
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MovementId { get; set; }

        public int BatchId { get; set; }

        // Create_Draft | QC_Approved | Transfer_Tier2_To_Tier1_FEFO | POS_Sale | Disposal_Expired | Disposal_Damaged | Recall_Lock
        [Required, StringLength(40)]
        public string MovementType { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string FromLocation { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string ToLocation { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,3)")]
        public decimal Quantity { get; set; }

        [StringLength(255)]
        public string? Note { get; set; }

        [Required, StringLength(50)]
        public string PerformedByUsername { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey(nameof(BatchId))]
        public virtual Batch? Batch { get; set; }
    }

    // 9. KHACH HANG THAN THIET
    [Table("Customers")]
    public class Customer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerId { get; set; }

        [Required, StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [Required, Column(TypeName = "varchar(15)")]
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Address { get; set; }

        public int RewardPoints { get; set; } = 0;

        [Required, StringLength(50)]
        public string MembershipRank { get; set; } = "Chuẩn";
    }

    // 10. HOA DON BAN LE & CHI TIET HOA DON (HO TRO CA TEM PREPACKED VA KG BULKBYWEIGHT)
    [Table("Orders")]
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderId { get; set; }

        [Required, StringLength(50)]
        public string OrderCode { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public int CustomerId { get; set; }

        [Required, StringLength(50)]
        public string CashierUsername { get; set; } = string.Empty;

        public int TotalLines { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal FinalAmount { get; set; }

        public int RewardPoints { get; set; } = 0;

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer? Customer { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }

    [Table("OrderDetails")]
    public class OrderDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderDetailId { get; set; }

        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int BatchId { get; set; }

        [StringLength(60)]
        public string? StampCode { get; set; } // Co gia tri neu la hang PrePacked

        [Required, StringLength(30)]
        public string SaleMode { get; set; } = DomainConstants.SalePrePacked;

        [Column(TypeName = "decimal(18,3)")]
        public decimal Quantity { get; set; } // So khay hoac so Kg can thuc te

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal LineTotal { get; set; }

        [ForeignKey(nameof(OrderId)), JsonIgnore]
        public virtual Order? Order { get; set; }

        [ForeignKey(nameof(ProductId))]
        public virtual Product? Product { get; set; }

        [ForeignKey(nameof(BatchId))]
        public virtual Batch? Batch { get; set; }
    }
}
