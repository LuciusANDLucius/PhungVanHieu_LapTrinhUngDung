using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    /// <summary>
    /// Ngữ cảnh cơ sở dữ liệu SQL Server - Tiệm Rau củ quả sạch Mộc Garden
    /// Quản lý đủ 6 thực thể 3NF (Users, Categories, Products, Customers, Orders, OrderDetails)
    /// và nạp dữ liệu mẫu toàn diện (>= 15 dòng/bảng)
    /// </summary>
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        // 6 bảng dữ liệu cốt lõi của hệ thống
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================================================================
            // A. CẤU HÌNH RÀNG BUỘC CHỈ MỤC DUY NHẤT (UNIQUE INDEX) & GIÁ TRỊ MẶC ĐỊNH
            // =========================================================================
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<Category>().HasIndex(c => c.CategoryName).IsUnique();
            modelBuilder.Entity<Product>().HasIndex(p => p.Barcode).IsUnique();
            modelBuilder.Entity<Customer>().HasIndex(c => c.PhoneNumber).IsUnique();
            modelBuilder.Entity<Order>().HasIndex(o => o.OrderCode).IsUnique();

            modelBuilder.Entity<Customer>().Property(c => c.RewardPoints).HasDefaultValue(0);
            modelBuilder.Entity<Customer>().Property(c => c.MembershipRank).HasDefaultValue("Chuẩn");

            // =========================================================================
            // B. DATA SEEDING CHO 6 BẢNG - CHỦ ĐỀ TIỆM RAU CỦ QUẢ SẠCH MỘC GARDEN
            // =========================================================================

            // 1. USERS (15 nhân viên: Admin, Cashier, Warehouse - PasswordHash là SHA-256 chữ HOA)
            // Mật khẩu mẫu tương ứng: admin@123 | manager@123 | cashier@123 | wh@123 | lock@123
            const string adminHash = "7676AAAFB027C825BD9ABAB78B234070E702752F625B752E55E55B48E607E358";
            const string managerHash = "324D52EA400E79AE65163F0B369E295C4993D26204C66317EE8E53F31AE003E3";
            const string cashierHash = "015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB";
            const string whHash = "2A10C2FB1CC0B9CCD5DDE06BA24779418629C7A439D11A22C3C4102CDFA19385";
            const string lockHash = "CF2D3705A7D1FBAC1A379E63566E40849F10EDE9771EA1FFFDD1A8680F6AB334";

            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin", PasswordHash = adminHash, FullName = "Nguyễn Quản Trị", Role = "Admin", IsActive = true },
                new User { UserId = 2, Username = "manager01", PasswordHash = managerHash, FullName = "Trần Cửa Hàng Trưởng", Role = "Admin", IsActive = true },
                new User { UserId = 3, Username = "cashier01", PasswordHash = cashierHash, FullName = "Lê Thu Ngân 1", Role = "Cashier", IsActive = true },
                new User { UserId = 4, Username = "cashier02", PasswordHash = cashierHash, FullName = "Phạm Thu Ngân 2", Role = "Cashier", IsActive = true },
                new User { UserId = 5, Username = "cashier03", PasswordHash = cashierHash, FullName = "Hoàng Thu Ngân 3", Role = "Cashier", IsActive = true },
                new User { UserId = 6, Username = "cashier04", PasswordHash = cashierHash, FullName = "Vũ Thu Ngân 4", Role = "Cashier", IsActive = true },
                new User { UserId = 7, Username = "cashier05", PasswordHash = cashierHash, FullName = "Đỗ Thu Ngân 5", Role = "Cashier", IsActive = true },
                new User { UserId = 8, Username = "cashier06", PasswordHash = cashierHash, FullName = "Ngô Thu Ngân 6", Role = "Cashier", IsActive = true },
                new User { UserId = 9, Username = "cashier07", PasswordHash = cashierHash, FullName = "Bùi Thu Ngân 7", Role = "Cashier", IsActive = true },
                new User { UserId = 10, Username = "warehouse01", PasswordHash = whHash, FullName = "Đặng Thủ Kho 1", Role = "Warehouse", IsActive = true },
                new User { UserId = 11, Username = "warehouse02", PasswordHash = whHash, FullName = "Trương Thủ Kho 2", Role = "Warehouse", IsActive = true },
                new User { UserId = 12, Username = "warehouse03", PasswordHash = whHash, FullName = "Lý Kiểm Kê", Role = "Warehouse", IsActive = true },
                new User { UserId = 13, Username = "cashier08", PasswordHash = cashierHash, FullName = "Mai Thu Ngân 8", Role = "Cashier", IsActive = true },
                new User { UserId = 14, Username = "cashier09", PasswordHash = cashierHash, FullName = "Dương Thu Ngân 9", Role = "Cashier", IsActive = true },
                new User { UserId = 15, Username = "staff_lock", PasswordHash = lockHash, FullName = "Hồ Nhân Viên Nghỉ Việc", Role = "Cashier", IsActive = false }
            );

            // 2. CATEGORIES (15 nhóm hàng sạch tại Tiệm Rau củ quả Mộc Garden)
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Rau ăn lá hữu cơ", Description = "Cải xanh, xà lách, rau muống, cải ngọt, cải bó xôi" },
                new Category { CategoryId = 2, CategoryName = "Củ & Rễ sạch", Description = "Cà rốt Đà Lạt, khoai tây, củ dền, khoai lang mật" },
                new Category { CategoryId = 3, CategoryName = "Quả & Cà tươi", Description = "Cà chua bi, dưa leo baby, bí đỏ hồ lô, ớt chuông" },
                new Category { CategoryId = 4, CategoryName = "Trái cây Việt theo mùa", Description = "Cam sành, ổi lê, bơ sáp Đắk Lắk, thanh long ruột đỏ" },
                new Category { CategoryId = 5, CategoryName = "Trái cây nhập khẩu", Description = "Táo Envy, nho đen không hạt, kiwi vàng, lê Hàn Quốc" },
                new Category { CategoryId = 6, CategoryName = "Nấm tươi các loại", Description = "Nấm rơm, nấm đùi gà, nấm kim châm, nấm hương tươi" },
                new Category { CategoryId = 7, CategoryName = "Đậu hũ & Giá đỗ sạch", Description = "Đậu hũ non hữu cơ, tàu hũ ky, giá đỗ xanh không hóa chất" },
                new Category { CategoryId = 8, CategoryName = "Rau thơm & Gia vị tươi", Description = "Hành lá, ngò rí, gừng tươi, sả cây, ớt hiểm, tỏi Lý Sơn" },
                new Category { CategoryId = 9, CategoryName = "Rau mầm & Salad trộn", Description = "Rau mầm cải ngọt, mầm hướng dương, hộp salad trộn sẵn" },
                new Category { CategoryId = 10, CategoryName = "Ngũ cốc & Hạt dinh dưỡng", Description = "Yến mạch cán dẹt, hạt chia, óc chó, hạnh nhân rang mộc" },
                new Category { CategoryId = 11, CategoryName = "Gạo sạch & Nông sản khô", Description = "Gạo ST25 hữu cơ, đậu xanh tách vỏ, mè đen, nấm mèo khô" },
                new Category { CategoryId = 12, CategoryName = "Trứng & Thực phẩm tự nhiên", Description = "Trứng gà ta thả vườn, mật ong rừng nguyên chất, dầu ép lạnh" },
                new Category { CategoryId = 13, CategoryName = "Nước ép & Trà thảo mộc", Description = "Nước ép cần tây tươi, nước ép ổi hồng, trà hoa cúc sấy lạnh" },
                new Category { CategoryId = 14, CategoryName = "Gia vị hữu cơ & Nước chấm", Description = "Nước tương lên men tự nhiên, muối hồng Himalaya, đường mía thô" },
                new Category { CategoryId = 15, CategoryName = "Bao bì sinh học & Giỏ quà", Description = "Túi phân hủy sinh học, hộp giấy kraft, giỏ quà trái cây Mộc Garden" }
            );

            // 3. PRODUCTS (20 sản phẩm Mộc Garden, gồm cả sản phẩm tồn kho <= 20 để kiểm thử IsLowStock)
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8936001000011", ProductName = "Cải xanh hữu cơ (bó 500g)", Price = 18000m, StockQuantity = 40, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "8936001000028", ProductName = "Xà lách lô lô xanh (500g)", Price = 25000m, StockQuantity = 30, CategoryId = 1 },
                new Product { ProductId = 3, Barcode = "8936001000035", ProductName = "Rau muống sạch (bó 400g)", Price = 12000m, StockQuantity = 50, CategoryId = 1 },
                new Product { ProductId = 4, Barcode = "8936001000042", ProductName = "Cà rốt Đà Lạt (kg)", Price = 28000m, StockQuantity = 60, CategoryId = 2 },
                new Product { ProductId = 5, Barcode = "8936001000059", ProductName = "Khoai tây Đà Lạt (kg)", Price = 32000m, StockQuantity = 70, CategoryId = 2 },
                new Product { ProductId = 6, Barcode = "8936001000066", ProductName = "Củ dền đỏ hữu cơ (kg)", Price = 35000m, StockQuantity = 15, CategoryId = 2 },
                new Product { ProductId = 7, Barcode = "8936001000073", ProductName = "Cà chua bi (hộp 500g)", Price = 45000m, StockQuantity = 35, CategoryId = 3 },
                new Product { ProductId = 8, Barcode = "8936001000080", ProductName = "Dưa leo baby (kg)", Price = 30000m, StockQuantity = 45, CategoryId = 3 },
                new Product { ProductId = 9, Barcode = "8936001000097", ProductName = "Bí đỏ hồ lô (kg)", Price = 22000m, StockQuantity = 18, CategoryId = 3 },
                new Product { ProductId = 10, Barcode = "8936001000103", ProductName = "Cam sành Vĩnh Long (kg)", Price = 38000m, StockQuantity = 55, CategoryId = 4 },
                new Product { ProductId = 11, Barcode = "8936001000110", ProductName = "Ổi lê Đài Loan (kg)", Price = 42000m, StockQuantity = 30, CategoryId = 4 },
                new Product { ProductId = 12, Barcode = "8936001000127", ProductName = "Bơ sáp Đắk Lắk (kg)", Price = 65000m, StockQuantity = 12, CategoryId = 4 },
                new Product { ProductId = 13, Barcode = "8936001000134", ProductName = "Táo Envy New Zealand (kg)", Price = 145000m, StockQuantity = 16, CategoryId = 5 },
                new Product { ProductId = 14, Barcode = "8936001000141", ProductName = "Nấm rơm tươi (hộp 300g)", Price = 38000m, StockQuantity = 22, CategoryId = 6 },
                new Product { ProductId = 15, Barcode = "8936001000158", ProductName = "Đậu hũ non hữu cơ (hộp)", Price = 10000m, StockQuantity = 80, CategoryId = 7 },
                new Product { ProductId = 16, Barcode = "8936001000165", ProductName = "Hành lá & Ngò rí sạch (bó 150g)", Price = 8000m, StockQuantity = 90, CategoryId = 8 },
                new Product { ProductId = 17, Barcode = "8936001000172", ProductName = "Hộp Salad trộn thập cẩm (300g)", Price = 36000m, StockQuantity = 19, CategoryId = 9 },
                new Product { ProductId = 18, Barcode = "8936001000189", ProductName = "Hạt chia hữu cơ Úc (gói 250g)", Price = 85000m, StockQuantity = 28, CategoryId = 10 },
                new Product { ProductId = 19, Barcode = "8936001000196", ProductName = "Gạo ST25 hữu cơ (túi 5kg)", Price = 195000m, StockQuantity = 25, CategoryId = 11 },
                new Product { ProductId = 20, Barcode = "8936001000202", ProductName = "Nước ép cần tây táo xanh (chai 330ml)", Price = 35000m, StockQuantity = 14, CategoryId = 13 }
            );

            // 4. CUSTOMERS (15 khách hàng thân thiết - địa chỉ hành chính 2 cấp sau sáp nhập, không quận)
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "12 Nguyễn Trãi, Phường Chợ Lớn, TP.HCM", RewardPoints = 150, MembershipRank = "Vàng" },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "45 Lê Văn Sỹ, Phường Nhiêu Lộc, TP.HCM", RewardPoints = 50, MembershipRank = "Bạc" },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "78 Cách Mạng Tháng 8, Phường Bàn Cờ, TP.HCM", RewardPoints = 10, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 4, CustomerName = "Phạm Thu Hà", PhoneNumber = "0932211443", Address = "9 Phan Xích Long, Phường Phú Nhuận, TP.HCM", RewardPoints = 320, MembershipRank = "Vàng" },
                new Customer { CustomerId = 5, CustomerName = "Võ Minh Khôi", PhoneNumber = "0977665544", Address = "23 Xô Viết Nghệ Tĩnh, Phường Bình Thạnh, TP.HCM", RewardPoints = 85, MembershipRank = "Bạc" },
                new Customer { CustomerId = 6, CustomerName = "Đặng Ngọc Lan", PhoneNumber = "0966778899", Address = "6 Hoàng Hoa Thám, Phường Tân Sơn Nhất, TP.HCM", RewardPoints = 20, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 7, CustomerName = "Trần Văn Hoàng", PhoneNumber = "0903123456", Address = "123 Lê Lợi, Phường Bến Thành, TP.HCM", RewardPoints = 120, MembershipRank = "Bạc" },
                new Customer { CustomerId = 8, CustomerName = "Nguyễn Thị Kim Loan", PhoneNumber = "0918234567", Address = "45 Điện Biên Phủ, Phường Gia Định, TP.HCM", RewardPoints = 350, MembershipRank = "Vàng" },
                new Customer { CustomerId = 9, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "102 Quang Trung, Phường Hạnh Thông, TP.HCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 10, CustomerName = "Hoàng Quốc Bảo", PhoneNumber = "0944789012", Address = "312 Ba Tháng Hai, Phường Diên Hồng, TP.HCM", RewardPoints = 15, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 11, CustomerName = "Bùi Lan Hương", PhoneNumber = "0966890123", Address = "56 Nguyễn Thị Thập, Phường Tân Hưng, TP.HCM", RewardPoints = 410, MembershipRank = "Vàng" },
                new Customer { CustomerId = 12, CustomerName = "Ngô Thanh Vân", PhoneNumber = "0971012345", Address = "18 Hoàng Diệu, Phường Xóm Chiếu, TP.HCM", RewardPoints = 650, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 13, CustomerName = "Đỗ Thị Mỹ Duyên", PhoneNumber = "0933678901", Address = "234 Hoàng Văn Thụ, Phường Tân Sơn Hòa, TP.HCM", RewardPoints = 210, MembershipRank = "Bạc" },
                new Customer { CustomerId = 14, CustomerName = "Phan Bích Thủy", PhoneNumber = "0936456789", Address = "142 Phạm Thế Hiển, Phường Phú Định, TP.HCM", RewardPoints = 480, MembershipRank = "Vàng" },
                new Customer { CustomerId = 15, CustomerName = "Dương Gia Huy", PhoneNumber = "0977567890", Address = "56 Võ Văn Tần, Phường Xuân Hòa, TP.HCM", RewardPoints = 0, MembershipRank = "Chuẩn" }
            );

            // 5. ORDERS (15 hóa đơn bán lẻ, tổng số lượng và tổng tiền khớp 100% với OrderDetails)
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderCode = "HD20261201-001", CreatedDate = new DateTime(2026, 12, 1, 8, 30, 0), CustomerId = 1, CashierUsername = "cashier01", TotalItems = 5, FinalAmount = 80000m, RewardPoints = 8 },
                new Order { OrderId = 2, OrderCode = "HD20261201-002", CreatedDate = new DateTime(2026, 12, 1, 9, 15, 0), CustomerId = 2, CashierUsername = "cashier01", TotalItems = 3, FinalAmount = 221000m, RewardPoints = 22 },
                new Order { OrderId = 3, OrderCode = "HD20261201-003", CreatedDate = new DateTime(2026, 12, 1, 10, 5, 0), CustomerId = 3, CashierUsername = "cashier02", TotalItems = 5, FinalAmount = 56000m, RewardPoints = 5 },
                new Order { OrderId = 4, OrderCode = "HD20261202-001", CreatedDate = new DateTime(2026, 12, 2, 8, 45, 0), CustomerId = 4, CashierUsername = "cashier02", TotalItems = 2, FinalAmount = 260000m, RewardPoints = 26 },
                new Order { OrderId = 5, OrderCode = "HD20261202-002", CreatedDate = new DateTime(2026, 12, 2, 11, 20, 0), CustomerId = 5, CashierUsername = "cashier03", TotalItems = 3, FinalAmount = 115000m, RewardPoints = 11 },
                new Order { OrderId = 6, OrderCode = "HD20261203-001", CreatedDate = new DateTime(2026, 12, 3, 14, 10, 0), CustomerId = 6, CashierUsername = "cashier03", TotalItems = 4, FinalAmount = 142000m, RewardPoints = 14 },
                new Order { OrderId = 7, OrderCode = "HD20261203-002", CreatedDate = new DateTime(2026, 12, 3, 16, 40, 0), CustomerId = 7, CashierUsername = "cashier04", TotalItems = 3, FinalAmount = 94000m, RewardPoints = 9 },
                new Order { OrderId = 8, OrderCode = "HD20261204-001", CreatedDate = new DateTime(2026, 12, 4, 9, 5, 0), CustomerId = 8, CashierUsername = "cashier04", TotalItems = 2, FinalAmount = 170000m, RewardPoints = 17 },
                new Order { OrderId = 9, OrderCode = "HD20261204-002", CreatedDate = new DateTime(2026, 12, 4, 13, 30, 0), CustomerId = 9, CashierUsername = "cashier05", TotalItems = 3, FinalAmount = 122000m, RewardPoints = 12 },
                new Order { OrderId = 10, OrderCode = "HD20261205-001", CreatedDate = new DateTime(2026, 12, 5, 10, 50, 0), CustomerId = 10, CashierUsername = "cashier05", TotalItems = 4, FinalAmount = 114000m, RewardPoints = 11 },
                new Order { OrderId = 11, OrderCode = "HD20261205-002", CreatedDate = new DateTime(2026, 12, 5, 17, 15, 0), CustomerId = 11, CashierUsername = "cashier06", TotalItems = 2, FinalAmount = 290000m, RewardPoints = 29 },
                new Order { OrderId = 12, OrderCode = "HD20261206-001", CreatedDate = new DateTime(2026, 12, 6, 8, 20, 0), CustomerId = 12, CashierUsername = "cashier06", TotalItems = 1, FinalAmount = 195000m, RewardPoints = 19 },
                new Order { OrderId = 13, OrderCode = "HD20261206-002", CreatedDate = new DateTime(2026, 12, 6, 15, 0, 0), CustomerId = 13, CashierUsername = "cashier07", TotalItems = 2, FinalAmount = 130000m, RewardPoints = 13 },
                new Order { OrderId = 14, OrderCode = "HD20261207-001", CreatedDate = new DateTime(2026, 12, 7, 12, 10, 0), CustomerId = 14, CashierUsername = "cashier07", TotalItems = 3, FinalAmount = 114000m, RewardPoints = 11 },
                new Order { OrderId = 15, OrderCode = "HD20261207-002", CreatedDate = new DateTime(2026, 12, 7, 18, 45, 0), CustomerId = 15, CashierUsername = "cashier01", TotalItems = 5, FinalAmount = 66000m, RewardPoints = 6 }
            );

            // 6. ORDERDETAILS (26 dòng chi tiết phủ đủ 15 hóa đơn, khớp đơn giá sản phẩm)
            modelBuilder.Entity<OrderDetail>().HasData(
                // Đơn 1: 2 Cải xanh (36k) + 1 Cà rốt (28k) + 2 Hành lá (16k) = 80k (5 món)
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 18000m, LineTotal = 36000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 4, Quantity = 1, UnitPrice = 28000m, LineTotal = 28000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 1, ProductId = 16, Quantity = 2, UnitPrice = 8000m, LineTotal = 16000m },
                // Đơn 2: 1 Táo Envy (145k) + 2 Cam sành (76k) = 221k (3 món)
                new OrderDetail { OrderDetailId = 4, OrderId = 2, ProductId = 13, Quantity = 1, UnitPrice = 145000m, LineTotal = 145000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 2, ProductId = 10, Quantity = 2, UnitPrice = 38000m, LineTotal = 76000m },
                // Đơn 3: 3 Rau muống (36k) + 2 Đậu hũ non (20k) = 56k (5 món)
                new OrderDetail { OrderDetailId = 6, OrderId = 3, ProductId = 3, Quantity = 3, UnitPrice = 12000m, LineTotal = 36000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 3, ProductId = 15, Quantity = 2, UnitPrice = 10000m, LineTotal = 20000m },
                // Đơn 4: 1 Gạo ST25 (195k) + 1 Bơ sáp (65k) = 260k (2 món)
                new OrderDetail { OrderDetailId = 8, OrderId = 4, ProductId = 19, Quantity = 1, UnitPrice = 195000m, LineTotal = 195000m },
                new OrderDetail { OrderDetailId = 9, OrderId = 4, ProductId = 12, Quantity = 1, UnitPrice = 65000m, LineTotal = 65000m },
                // Đơn 5: 2 Cà chua bi (90k) + 1 Xà lách (25k) = 115k (3 món)
                new OrderDetail { OrderDetailId = 10, OrderId = 5, ProductId = 7, Quantity = 2, UnitPrice = 45000m, LineTotal = 90000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 5, ProductId = 2, Quantity = 1, UnitPrice = 25000m, LineTotal = 25000m },
                // Đơn 6: 2 Salad trộn (72k) + 2 Nước ép cần tây (70k) = 142k (4 món)
                new OrderDetail { OrderDetailId = 12, OrderId = 6, ProductId = 17, Quantity = 2, UnitPrice = 36000m, LineTotal = 72000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 6, ProductId = 20, Quantity = 2, UnitPrice = 35000m, LineTotal = 70000m },
                // Đơn 7: 2 Khoai tây (64k) + 1 Dưa leo baby (30k) = 94k (3 món)
                new OrderDetail { OrderDetailId = 14, OrderId = 7, ProductId = 5, Quantity = 2, UnitPrice = 32000m, LineTotal = 64000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 7, ProductId = 8, Quantity = 1, UnitPrice = 30000m, LineTotal = 30000m },
                // Đơn 8: 2 Hạt chia Úc (170k) = 170k (2 món)
                new OrderDetail { OrderDetailId = 16, OrderId = 8, ProductId = 18, Quantity = 2, UnitPrice = 85000m, LineTotal = 170000m },
                // Đơn 9: 2 Ổi lê (84k) + 1 Nấm rơm (38k) = 122k (3 món)
                new OrderDetail { OrderDetailId = 17, OrderId = 9, ProductId = 11, Quantity = 2, UnitPrice = 42000m, LineTotal = 84000m },
                new OrderDetail { OrderDetailId = 18, OrderId = 9, ProductId = 14, Quantity = 1, UnitPrice = 38000m, LineTotal = 38000m },
                // Đơn 10: 2 Củ dền đỏ (70k) + 2 Bí đỏ hồ lô (44k) = 114k (4 món)
                new OrderDetail { OrderDetailId = 19, OrderId = 10, ProductId = 6, Quantity = 2, UnitPrice = 35000m, LineTotal = 70000m },
                new OrderDetail { OrderDetailId = 20, OrderId = 10, ProductId = 9, Quantity = 2, UnitPrice = 22000m, LineTotal = 44000m },
                // Đơn 11: 2 Táo Envy (290k) = 290k (2 món)
                new OrderDetail { OrderDetailId = 21, OrderId = 11, ProductId = 13, Quantity = 2, UnitPrice = 145000m, LineTotal = 290000m },
                // Đơn 12: 1 Gạo ST25 (195k) = 195k (1 món)
                new OrderDetail { OrderDetailId = 22, OrderId = 12, ProductId = 19, Quantity = 1, UnitPrice = 195000m, LineTotal = 195000m },
                // Đơn 13: 2 Bơ sáp (130k) = 130k (2 món)
                new OrderDetail { OrderDetailId = 23, OrderId = 13, ProductId = 12, Quantity = 2, UnitPrice = 65000m, LineTotal = 130000m },
                // Đơn 14: 3 Cam sành (114k) = 114k (3 món)
                new OrderDetail { OrderDetailId = 24, OrderId = 14, ProductId = 10, Quantity = 3, UnitPrice = 38000m, LineTotal = 114000m },
                // Đơn 15: 2 Cải xanh (36k) + 3 Đậu hũ non (30k) = 66k (5 món)
                new OrderDetail { OrderDetailId = 25, OrderId = 15, ProductId = 1, Quantity = 2, UnitPrice = 18000m, LineTotal = 36000m },
                new OrderDetail { OrderDetailId = 26, OrderId = 15, ProductId = 15, Quantity = 3, UnitPrice = 10000m, LineTotal = 30000m }
            );
        }
    }
}
