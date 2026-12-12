using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    // DbContext đại diện cho phiên làm việc với cơ sở dữ liệu SQL Server - Tiệm Rau củ quả sạch Mộc Garden
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        // Khai báo các bảng dữ liệu ánh xạ từ Model
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }

        // Cấu hình dữ liệu mồi ban đầu (Data Seeding)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Giá trị mặc định ở mức cơ sở dữ liệu cho bảng Customers
            modelBuilder.Entity<Customer>().Property(c => c.RewardPoints).HasDefaultValue(0);
            modelBuilder.Entity<Customer>().Property(c => c.MembershipRank).HasDefaultValue("Chuẩn");

            // 6 nhóm hàng của tiệm rau củ quả sạch Mộc Garden
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Rau ăn lá", Description = "Cải xanh, xà lách, rau muống, cải ngọt trồng hữu cơ" },
                new Category { CategoryId = 2, CategoryName = "Củ & Rễ", Description = "Cà rốt, khoai tây, củ dền, khoai lang" },
                new Category { CategoryId = 3, CategoryName = "Quả & Cà", Description = "Cà chua, dưa leo, bí đỏ, ớt chuông" },
                new Category { CategoryId = 4, CategoryName = "Trái cây sạch", Description = "Cam, ổi, chuối, bơ theo mùa" },
                new Category { CategoryId = 5, CategoryName = "Nấm & Đậu", Description = "Nấm rơm, nấm hương, đậu hũ, giá đỗ" },
                new Category { CategoryId = 6, CategoryName = "Rau thơm & Gia vị", Description = "Hành lá, ngò rí, gừng, sả, ớt" }
            );

            // 18 sản phẩm mẫu (giá bán VNĐ, đơn vị tính: kg hoặc bó/hộp theo ghi chú trong tên)
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8936001000011", ProductName = "Cải xanh hữu cơ (bó 500g)", Price = 18000, StockQuantity = 40, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "8936001000028", ProductName = "Xà lách lô lô xanh (500g)", Price = 25000, StockQuantity = 30, CategoryId = 1 },
                new Product { ProductId = 3, Barcode = "8936001000035", ProductName = "Rau muống sạch (bó 400g)", Price = 12000, StockQuantity = 50, CategoryId = 1 },
                new Product { ProductId = 4, Barcode = "8936001000042", ProductName = "Cà rốt Đà Lạt (kg)", Price = 28000, StockQuantity = 60, CategoryId = 2 },
                new Product { ProductId = 5, Barcode = "8936001000059", ProductName = "Khoai tây Đà Lạt (kg)", Price = 32000, StockQuantity = 70, CategoryId = 2 },
                new Product { ProductId = 6, Barcode = "8936001000066", ProductName = "Củ dền đỏ (kg)", Price = 35000, StockQuantity = 25, CategoryId = 2 },
                new Product { ProductId = 7, Barcode = "8936001000073", ProductName = "Cà chua bi (hộp 500g)", Price = 45000, StockQuantity = 35, CategoryId = 3 },
                new Product { ProductId = 8, Barcode = "8936001000080", ProductName = "Dưa leo baby (kg)", Price = 30000, StockQuantity = 45, CategoryId = 3 },
                new Product { ProductId = 9, Barcode = "8936001000097", ProductName = "Bí đỏ hồ lô (kg)", Price = 22000, StockQuantity = 20, CategoryId = 3 },
                new Product { ProductId = 10, Barcode = "8936001000103", ProductName = "Cam sành (kg)", Price = 38000, StockQuantity = 55, CategoryId = 4 },
                new Product { ProductId = 11, Barcode = "8936001000110", ProductName = "Ổi lê Đài Loan (kg)", Price = 42000, StockQuantity = 30, CategoryId = 4 },
                new Product { ProductId = 12, Barcode = "8936001000127", ProductName = "Bơ sáp (kg)", Price = 65000, StockQuantity = 18, CategoryId = 4 },
                new Product { ProductId = 13, Barcode = "8936001000134", ProductName = "Nấm rơm tươi (hộp 300g)", Price = 38000, StockQuantity = 22, CategoryId = 5 },
                new Product { ProductId = 14, Barcode = "8936001000141", ProductName = "Đậu hũ non (hộp)", Price = 8000, StockQuantity = 80, CategoryId = 5 },
                new Product { ProductId = 15, Barcode = "8936001000158", ProductName = "Giá đỗ sạch (500g)", Price = 10000, StockQuantity = 40, CategoryId = 5 },
                new Product { ProductId = 16, Barcode = "8936001000165", ProductName = "Hành lá (bó 100g)", Price = 6000, StockQuantity = 90, CategoryId = 6 },
                new Product { ProductId = 17, Barcode = "8936001000172", ProductName = "Sả cây (bó 200g)", Price = 7000, StockQuantity = 60, CategoryId = 6 },
                new Product { ProductId = 18, Barcode = "8936001000189", ProductName = "Gừng tươi (500g)", Price = 20000, StockQuantity = 35, CategoryId = 6 }
            );

            // Khách hàng thân thiết của tiệm (3 khách đầu giữ đúng hạng và điểm trong đề Buổi 3)
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "12 Nguyễn Trãi, Phường Chợ Lớn, TP.HCM", MembershipRank = "Vàng", RewardPoints = 150 },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "45 Lê Văn Sỹ, Phường Nhiêu Lộc, TP.HCM", MembershipRank = "Bạc", RewardPoints = 50 },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "78 Cách Mạng Tháng 8, Phường Bàn Cờ, TP.HCM", MembershipRank = "Chuẩn", RewardPoints = 10 },
                new Customer { CustomerId = 4, CustomerName = "Phạm Thu Hà", PhoneNumber = "0932211443", Address = "9 Phan Xích Long, Phường Phú Nhuận, TP.HCM", MembershipRank = "Vàng", RewardPoints = 320 },
                new Customer { CustomerId = 5, CustomerName = "Võ Minh Khôi", PhoneNumber = "0977665544", Address = "23 Xô Viết Nghệ Tĩnh, Phường Bình Thạnh, TP.HCM", MembershipRank = "Bạc", RewardPoints = 85 },
                new Customer { CustomerId = 6, CustomerName = "Đặng Ngọc Lan", PhoneNumber = "0966778899", Address = "6 Hoàng Hoa Thám, Phường Tân Sơn Nhất, TP.HCM", MembershipRank = "Chuẩn", RewardPoints = 20 }
            );
        }
    }
}

