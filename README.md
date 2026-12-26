# PhungVanHieu_LapTrinhUngDung — Thiết kế và Lập trình Phần mềm Quản lý Kho hàng và Bán hàng đa tầng: Tiệm Rau củ quả sạch Mộc Garden

- **Sinh viên thực hiện**: **Phùng Văn Hiếu** — **MSSV**: `2124110192` — **Lớp**: `CCQ2411E`

Đồ án môn học **Lập trình ứng dụng** — Hệ thống quản lý kho hàng và bán hàng đa tầng cho **Tiệm Rau củ quả sạch Mộc Garden**, gồm Backend Web API (`MiniSupermarket.API` / `MocGarden.API`), Client Windows Forms và Cổng Mobile Web Truy xuất QR.

## Cấu trúc Repository theo từng buổi thực hành

- `Buoi-2/`: Mã nguồn Buổi 2 (Xác thực JWT Bearer, phân quyền Role-based, kiểm tra dữ liệu Data Annotations).
- `Buoi-3/`: Mã nguồn Buổi 3 (Tích hợp SQL Server & EF Core Code-First, đủ 6 bảng 3NF, Data Seeding ≥ 15 dòng/bảng chủ đề Mộc Garden).
- `Buoi-4/`: Mã nguồn Buổi 4 (Kiến trúc giao diện Single-Form Shell `FormMainShell`, nhúng động 6 Form con, phân quyền RBAC 3 vai trò `Admin` / `Cashier` / `Warehouse` & bảo vệ hai lớp Defense-in-Depth).
- `Buoi-5/`: Mã nguồn Buổi 5 chuẩn bài giảng (ADO.NET nâng cao Connected/Disconnected Mode, bộ 3 Stored Procedures báo cáo doanh thu & Top sản phẩm, giao dịch POS thanh toán & hủy đơn hoàn kho chuẩn ACID với `SqlTransaction`, kèm 2 project Console thực hành Tiết 1 & Tiết 4).
- `DoAn-MocGarden/`: Đồ án mở rộng 3 mảnh ghép (Backend API + WinForms 5 vai trò in Tem QR/Barcode + Mobile Web Truy xuất QR `/trace`), tích hợp đầy đủ ADO.NET Connected/Disconnected `DataTable`, 3 Stored Procedures và `SqlTransaction` Thanh toán/Hủy đơn của Buổi 5.

## Các chức năng đã hoàn thành (Buổi 1 & Buổi 2)

### 1. Bảo mật & Phân quyền JWT (Backend - `MiniSupermarket.API`)
- **`AuthController` (`POST /api/auth/login`)**:
  - Xác thực tài khoản mẫu (`admin` / `123456` với vai trò `Admin`; `cashier` / `123456` với vai trò `Cashier`).
  - Sinh JWT Token ký bằng thuật toán `HS256` (thời hạn 2 giờ), lưu `ClaimTypes.Name` và `ClaimTypes.Role`.
- **Cấu hình `Program.cs`**:
  - Tích hợp `Microsoft.AspNetCore.Authentication.JwtBearer` và `Swashbuckle.AspNetCore` (Swagger UI).
  - Thứ tự Middleware chuẩn: `UseAuthentication()` trước `UseAuthorization()`.
- **`CategoriesController` (`/api/categories`)**:
  - Bảo vệ toàn bộ controller bằng `[Authorize]`.
  - `GET`, `GET /{id}`, `GET /search`: `Admin` và `Cashier` đều xem được. `POST`, `PUT /{id}`, `DELETE /{id}`: chỉ `Admin` (`Cashier` nhận `403`).
  - Phân quyền endpoint: `GET /api/categories/admin-dashboard` (`[Authorize(Roles = "Admin")]`) và `GET /api/categories/staff-pos` (`[Authorize(Roles = "Admin,Cashier")]`).
- **`CustomersController` (`/api/customers`) & Model `Customer.cs`**:
  - Kiểm tra dữ liệu đầu vào tự động bằng Data Annotations (`[Required]`, `[StringLength]`, `[RegularExpression(@"^0\d{9}$")]`, `[Range(0, 1000000)]`), trả về `400 BadRequest` khi sai định dạng.
  - Phân quyền: `[Authorize(Roles = "Admin,Cashier")]` cho Xem/Tìm kiếm/Thêm/Sửa và `[Authorize(Roles = "Admin")]` cho thao tác Xóa (`DELETE /api/customers/{id}`).

### 2. Giao diện & Phiên làm việc (Client - `MiniSupermarket.WinForms`)
- **`SessionManager` & `ApiClientService` (`SessionManager.cs`)**:
  - Lưu trữ `JwtToken` và `CurrentRole` dùng chung toàn ứng dụng.
  - Cung cấp `LoginAsync`, `GetDataWithTokenAsync` và `CreateAuthenticatedClient()` để đính kèm `Authorization: Bearer <token>` vào mọi request.
- **`FormLogin` (`FormLogin.cs`)**:
  - Màn hình khởi chạy đầu tiên (`Program.cs`), xác thực qua `/api/auth/login`, lưu token vào `SessionManager` và mở màn hình quản lý chính.
- **`FormCategoryManagement` (`FormCategoryManagement.cs`)**:
  - Quản lý nhóm hàng (Thêm, Sửa, Xóa, Tìm kiếm) sử dụng `HttpClient` gắn Bearer Token, có nút chuyển sang màn hình Quản lý Khách hàng.
- **`FormCustomerManagement` (`FormCustomerManagement.cs`)**:
  - Quản lý khách hàng thân thiết (Thêm, Sửa, Xóa, Tìm kiếm) gắn Bearer Token.
  - Phân quyền giao diện: tự động khóa nút Xóa (`Xóa (Chỉ Admin)`) khi đăng nhập với quyền `Cashier` và hiển thị vai trò hiện tại trên tiêu đề Form.

## Tài khoản kiểm thử

| Tài khoản | Mật khẩu | Vai trò (`Role`) | Quyền hạn |
| :--- | :--- | :--- | :--- |
| `admin` | `123456` | `Admin` | Toàn quyền (bao gồm Xóa khách hàng & truy cập `admin-dashboard`) |
| `cashier` | `123456` | `Cashier` | Xem, Thêm, Sửa, Tìm kiếm (không được Xóa khách hàng) |

## Hướng dẫn chạy

1. Khởi chạy Backend:
   ```powershell
   dotnet run --project Buoi-2/MiniSupermarket.API/MiniSupermarket.API.csproj --launch-profile http
   ```
   - API lắng nghe tại `http://localhost:5238` (Swagger UI: `http://localhost:5238/swagger`). WinForms gọi API qua địa chỉ này nên cần chạy API trước.
2. Khởi chạy WinForms Client (trong cửa sổ khác hoặc chạy Multiple Startup Projects trong Visual Studio):
   ```powershell
   dotnet run --project Buoi-2/MiniSupermarket.WinForms/MiniSupermarket.WinForms.csproj
   ```

## Kiểm thử API bằng Swagger UI

1. Mở trình duyệt tại `https://localhost:7002/swagger` (hoặc `http://localhost:5238/swagger`; Visual Studio sẽ tự động mở khi chạy API).
2. Gọi endpoint `POST /api/auth/login` với dữ liệu mẫu `{"username":"admin","password":"123456"}` và sao chép chuỗi `token` trả về.
3. Nhấn nút **Authorize** ở góc trên bên phải, dán chuỗi token vừa sao chép vào ô nhập (không cần gõ tiền tố `Bearer`) rồi nhấn **Authorize** -> **Close**.
4. Thực hiện kiểm thử các endpoint được bảo vệ như `/api/categories` và `/api/customers`.

## Buổi 3: Tích hợp SQL Server & Entity Framework Core Code-First (`Buoi-3/`)

Thay toàn bộ dữ liệu lưu tạm trên RAM (Buổi 1, 2) bằng cơ sở dữ liệu **SQL Server** `PhungVanHieuMocGardenDb`. Dữ liệu được lưu vĩnh viễn, tắt API hoặc WinForms rồi mở lại vẫn còn.

### Nội dung đã làm
- **Gói NuGet**: `Microsoft.EntityFrameworkCore.SqlServer`, `.Tools`, `.Design` (8.0.11).
- **6 Entities chuẩn 3NF** (`Models/`):
  - `User` (`Users`): tài khoản nhân viên (`Admin`, `Cashier`, `Warehouse`), `PasswordHash` dạng SHA-256, `IsActive`.
  - `Category` (`Categories`): nhóm hàng hóa, quan hệ 1-N với `Product`.
  - `Product` (`Products`): mã vạch, tên, giá `decimal(18,2)`, tồn kho, thuộc tính cảnh báo `IsLowStock` (`StockQuantity <= 20`), khóa ngoại `CategoryId`.
  - `Customer` (`Customers`): thông tin khách hàng, `PhoneNumber` (`varchar(15)`), địa chỉ hành chính 2 cấp (phường mới TP.HCM, không cấp quận), điểm tích lũy mặc định `0`, hạng thẻ (`Chuẩn`, `Bạc`, `Vàng`, `Bạch Kim`).
  - `Order` (`Orders`): mã hóa đơn, ngày lập, `CustomerId`, `CashierUsername`, `TotalItems`, `FinalAmount`, `RewardPoints`.
  - `OrderDetail` (`OrderDetails`): chi tiết mặt hàng theo hóa đơn (`OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`).
- **`SupermarketDbContext`** (`Data/`):
  - 6 `DbSet<T>` kèm 5 **Unique Index** (`Users.Username`, `Categories.CategoryName`, `Products.Barcode`, `Customers.PhoneNumber`, `Orders.OrderCode`).
  - **Data Seeding toàn diện** theo chủ đề **Tiệm Rau củ quả sạch Mộc Garden**: `15 Users`, `15 Categories`, `20 Products` (có 6 mặt hàng tồn kho ≤ 20 để kiểm thử `IsLowStock`), `15 Customers`, `15 Orders`, `26 OrderDetails` (khớp chính xác tổng số lượng, thành tiền và điểm thưởng cho cả 15 hóa đơn).
- **Connection String** trong `appsettings.json` (có `MultipleActiveResultSets=true;TrustServerCertificate=True`) và đăng ký `AddDbContext<SupermarketDbContext>(UseSqlServer(...))` trong `Program.cs`.
- **Migrations** (`Migrations/`): `InitialCreateDatabase`, `AddCustomersTable`, và `InitFullDatabaseWithSeedData` (bổ sung đủ 6 bảng, Unique Index và dữ liệu mẫu đầy đủ).
- **Controllers EF Core (`async/await`, LINQ)**:
  - `CategoriesController` & `CustomersController`: truy vấn SQL Server bất đồng bộ, giữ phân quyền JWT (Cashier chỉ xem nhóm hàng; Cashier thêm/sửa được khách hàng; chỉ Admin xóa) và trả `409 Conflict` khi trùng khóa duy nhất hoặc xóa bản ghi đang có khóa ngoại liên kết.
  - `ProductsController`: `GET /api/products`, `GET /api/products/with-category` (Eager Loading `.Include(p => p.Category).AsNoTracking().Select(...)`), `GET /api/products/low-stock`, `GET /api/products/{id}`.
- **WinForms `FormCustomerManagement`**: bổ sung `txtCustomerId` (chỉ đọc), `cboMembershipRank` (đủ 4 hạng `Chuẩn`, `Bạc`, `Vàng`, `Bạch Kim`), nút `btnLoad`; dữ liệu đọc ghi trực tiếp qua API xuống SQL Server.

### Cách chạy
1. Cài SQL Server (hoặc SQL Express / LocalDB) và kiểm tra `ConnectionStrings:DefaultConnection` trong `Buoi-3/MiniSupermarket.API/appsettings.json`.
   - Windows Authentication (mặc định): `Server=localhost;Database=PhungVanHieuMocGardenDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;`
   - Dùng tài khoản `sa`: `Server=.;Database=PhungVanHieuMocGardenDb;User Id=sa;Password=123456;MultipleActiveResultSets=true;TrustServerCertificate=True`
   - SQL Express: đổi `Server=.` thành `Server=.\SQLEXPRESS`.
2. Tạo cơ sở dữ liệu và nạp đủ 6 bảng cùng dữ liệu mẫu bằng một trong hai cách:
   - Package Manager Console (Visual Studio, Default project = `MiniSupermarket.API`): `Update-Database`
   - Hoặc dòng lệnh:
     ```powershell
     dotnet tool install --global dotnet-ef --version 8.0.11
     cd Buoi-3
     dotnet ef database update --project MiniSupermarket.API
     ```
   - Hoặc chạy file script `Buoi-3/Database/MocGardenDb.sql` trong SSMS (đã sinh từ đủ 3 migration).
3. Chạy API và WinForms như Buổi 2 nhưng đổi đường dẫn thành `Buoi-3/...`:
   ```powershell
   dotnet run --project Buoi-3/MiniSupermarket.API/MiniSupermarket.API.csproj --launch-profile http
   dotnet run --project Buoi-3/MiniSupermarket.WinForms/MiniSupermarket.WinForms.csproj
   ```



---

## Buổi 4: Thiết kế Kiến trúc Giao diện WinForms Shell & Điều hướng Phân quyền RBAC (`Buoi-4/`)

Chuyển đổi toàn bộ các Form rời rạc thành kiến trúc **Single-Form Shell (`FormMainShell`)** gồm thanh điều hướng bên trái (`panelSidebar`), thanh tiêu đề trạng thái người dùng (`panelTopHeader`) và vùng làm việc nhúng động (`panelMainContent`), tích hợp phân quyền **RBAC 3 vai trò (`Admin`, `Cashier`, `Warehouse`)** và bảo vệ phân quyền hai lớp (**Defense-in-Depth**).

### 1. Kiến trúc `FormMainShell` & Danh sách các Form con nhúng động
- **`FormMainShell.cs`**: Khung điều khiển trung tâm kích thước chuẩn HD (`1280x720`), sử dụng kỹ thuật nhúng động `childForm.TopLevel = false`, `FormBorderStyle = None`, `Dock = DockStyle.Fill`, tự động giải phóng Form cũ trước khi nạp Form mới và đồng bộ hiệu ứng nút đang chọn (`HighlightActiveButton`).
- **Danh sách 6 Form con nghiệp vụ nhúng động**:
  1. `FormPOS.cs`: Quầy bán hàng & thu ngân POS (quét mã vạch Barcode + phím `Enter`, chọn nhanh sản phẩm, tra cứu khách hàng thân thiết theo SĐT để tích điểm, tính tiền thừa trực tiếp, phím tắt **`F9`** thanh toán).
  2. `FormCategoryManagement.cs`: Quản lý 15 nhóm hàng rau củ quả sạch Mộc Garden.
  3. `FormProductManagement.cs`: Quản lý kho hàng & sản phẩm (tìm theo mã vạch/tên, lọc theo nhóm hàng, lọc nhanh cảnh báo hàng sắp hết `StockQuantity <= 20` tô màu nổi bật, Thêm/Sửa/Xóa).
  4. `FormCustomerManagement.cs`: Quản lý khách hàng thành viên & hạng thẻ (`Chuẩn`, `Bạc`, `Vàng`, `Bạch Kim`).
  5. `FormQuickReport.cs` *(Bài tập mở rộng)*: Báo cáo doanh thu nhanh với 3 thẻ KPI nổi bật (**Tổng số hóa đơn**, **Tổng doanh thu**, **Mặt hàng bán chạy nhất**) kèm bảo vệ phân quyền hai lớp cấp Action.
  6. `FormUserManagement.cs`: Quản trị tài khoản nhân viên (tạo tài khoản băm mật khẩu SHA-256, đặt lại mật khẩu, khóa/mở khóa tài khoản `IsActive`).

### 2. Bảng tổng kết phân quyền 3 vai trò (RBAC)

| Vai trò (`Role`) | Tài khoản kiểm thử (Mật khẩu: `123456`) | Màn hình mặc định | Các Form được phép mở | Quyền hạn bị chặn tuyệt đối |
| :--- | :--- | :--- | :--- | :--- |
| **`Admin`** | `admin` (hoặc `admin01`, `manager01`) | `FormCategoryManagement` | Toàn bộ 6 Form (`POS`, `Danh mục`, `Sản phẩm`, `Khách hàng`, `Báo cáo`, `Tài khoản`) | Không bị chặn (Toàn quyền hệ thống) |
| **`Cashier`** | `cashier01` .. `cashier09` | `FormPOS` | `FormPOS`, `FormCustomerManagement` | Quản lý kho/danh mục, sửa giá sản phẩm, xem báo cáo doanh thu, quản trị tài khoản |
| **`Warehouse`** | `warehouse01` .. `warehouse03` (hoặc `ware01`) | `FormProductManagement` | `FormProductManagement`, `FormCategoryManagement` | Bán hàng POS, quản lý khách hàng, xem báo cáo tài chính, quản trị tài khoản |

> *Ghi chú*: `AuthController` xác thực trực tiếp trên bảng `Users` trong SQL Server (`PhungVanHieuMocGardenDb`), hỗ trợ đồng thời mật khẩu kiểm thử `123456` và mật khẩu băm SHA-256 của Buổi 3 (`admin@123`, `manager@123`, `cashier@123`, `wh@123`), đồng thời chặn đăng nhập nếu tài khoản bị khóa (`staff_lock`, `IsActive = false`).

### 3. Cách chạy Buổi 4
```powershell
dotnet run --project Buoi-4/MiniSupermarket.API/MiniSupermarket.API.csproj --launch-profile http
dotnet run --project Buoi-4/MiniSupermarket.WinForms/MiniSupermarket.WinForms.csproj
```

---

## Buổi 5: ADO.NET Nâng cao, Stored Procedure & Giao dịch POS Checkout chuẩn ACID (`Buoi-5/`)

Hoàn thiện tầng truy xuất dữ liệu hiệu năng cao bằng **ADO.NET thuần (`Microsoft.Data.SqlClient`)**, tối ưu báo cáo ca bán bằng **Stored Procedure**, và bảo vệ toàn vẹn chuỗi giao dịch thanh toán/hủy đơn đa bảng bằng **`SqlTransaction` (ACID)** cho **Tiệm Rau củ quả sạch Mộc Garden**.

### 1. Cấu trúc Solution `Buoi-5/MiniSupermarket.slnx`
- **`Buoi-5/ThucHanhAdoNet_Tiet1`**: Ứng dụng Console thực hành 3 bài tập nền tảng Tiết 1:
  - Bài 1: Đếm tổng số mặt hàng rau củ quả bằng `ExecuteScalar()`.
  - Bài 2: Cập nhật tồn kho an toàn chống SQL Injection bằng `ExecuteNonQuery()` và `SqlParameter`.
  - Bài 3: Đọc duyệt danh sách 20 sản phẩm Mộc Garden tốc độ cao bằng `SqlDataReader`.
- **`Buoi-5/ThucHanhTransaction_Tiet4`**: Ứng dụng Console mô phỏng trừ kho đa bước và kiểm chứng cơ chế tự động hoàn tác `transaction.Rollback()` khi mặt hàng thứ 2 vượt quá tồn kho thực tế.
- **`Buoi-5/Database/Buoi5_StoredProcedures.sql`** (đã tích hợp sẵn vào cuối `MocGardenDb.sql` và tự động đồng bộ qua `StoredProcedureInitializer.cs`):
  - `sp_GetRevenueByCashier`: Thống kê tổng đơn, tổng doanh thu và điểm thưởng phát hành theo từng thu ngân.
  - `sp_GetRevenueByDateRange` *(Bài tập 3.1)*: Thống kê doanh thu ca bán theo khoảng ngày `@FromDate` - `@ToDate`.
  - `sp_GetTop5SellingProducts` *(Bài tập 3.2)*: Thống kê Top 5 mặt hàng rau củ quả Mộc Garden bán chạy nhất.
- **`Buoi-5/MiniSupermarket.API`**:
  - **`AdoProductController` (`/api/ado-products`)**:
    - `GET /api/ado-products/barcode/{barcode}`: Tra cứu mã vạch siêu tốc (Connected Mode - `SqlDataReader` + `@Barcode`), ví dụ `8936001000011` (*Cải xanh hữu cơ*).
    - `GET /api/ado-products/disconnected-cache`: Nạp danh sách lưu đệm trên RAM (Disconnected Mode - `DataTable` & `SqlDataAdapter.Fill()`).
    - `GET /api/ado-products/filter-stock?minStock=20` *(Bài tập 2.1)*: Cảnh báo mặt hàng sắp hết tồn kho bằng `SqlDataReader`.
    - `GET /api/ado-products/count-by-category` *(Bài tập 2.2)*: Đếm số lượng sản phẩm theo nhóm danh mục bằng `DataTable`.
  - **`ReportsController` (`/api/reports`)**:
    - `GET /api/reports/revenue-by-cashier`: Gọi `sp_GetRevenueByCashier` (`CommandType.StoredProcedure` + xử lý an toàn `DBNull.Value`).
    - `GET /api/reports/revenue-by-date-range`: Gọi `sp_GetRevenueByDateRange`.
    - `GET /api/reports/top5-selling-products`: Gọi `sp_GetTop5SellingProducts`.
  - **`CheckoutController` (`/api/checkout`)**:
    - `POST /api/checkout`: Giao dịch thanh toán POS khép kín 4 bước bọc trong `SqlTransaction` (**1.** Tạo `Orders` lấy `OUTPUT INSERTED.OrderId` -> **2.** Kiểm tra tồn kho & lưu `OrderDetails` -> **3.** Khấu trừ `Products.StockQuantity` -> **4.** Cộng `Customers.RewardPoints` theo quy tắc `1 điểm / 10.000đ`). Tự động `Rollback()` sạch sẽ và trả `400 BadRequest` nếu bất kỳ món hàng nào vượt tồn kho thực tế.
    - `DELETE /api/checkout/cancel/{orderId}` *(Bài tập mở rộng Tiết 5)*: Hủy đơn hàng bán lẻ, hoàn trả tồn kho cho từng mặt hàng, khấu trừ điểm thưởng đã cộng và xóa chi tiết/hóa đơn trong cùng một `SqlTransaction`.
- **`Buoi-5/MiniSupermarket.WinForms`**:
  - `FormPOS` kết nối trực tiếp `GET /api/ado-products/barcode/{barcode}`, nạp bộ đệm `disconnected-cache`, thanh toán qua `POST /api/checkout` (cho phép sửa trực tiếp cột `SL` trên lưới giỏ hàng để kiểm chứng kịch bản mua vượt kho `999` kích hoạt `Rollback()`), và tích hợp nút **Hủy đơn & Hoàn kho** (`DELETE /api/checkout/cancel/{orderId}`).
  - `FormQuickReport` kết nối trực tiếp bộ 3 Stored Procedures của `ReportsController`, hiển thị song song bảng Doanh thu theo Thu ngân và Top 5 Rau củ quả bán chạy nhất.

### 2. Cách chạy & Kiểm thử Buổi 5
1. Tạo CSDL `PhungVanHieuMocGardenDb` và các Stored Procedures:
   - Khi khởi chạy `Buoi-5/MiniSupermarket.API`, hệ thống **tự động chạy `Migrate()` tạo CSDL 6 bảng + nạp dữ liệu mẫu Mộc Garden (`>= 15` dòng/bảng) và tự động tạo đủ 3 Stored Procedures** nếu SQL Server đang hoạt động.
   - Hoặc chạy trực tiếp `Buoi-5/Database/MocGardenDb.sql` (đã tích hợp sẵn lệnh `CREATE DATABASE`, dữ liệu mẫu và cả 3 Stored Procedures; hoặc chạy riêng `Buoi-5/Database/Buoi5_StoredProcedures.sql` trên SSMS).
2. Khởi chạy Backend API và WinForms Client Buổi 5:
   ```powershell
   dotnet run --project Buoi-5/MiniSupermarket.API/MiniSupermarket.API.csproj --launch-profile http
   dotnet run --project Buoi-5/MiniSupermarket.WinForms/MiniSupermarket.WinForms.csproj
   ```
3. Chạy 2 bài thực hành Console (Tiết 1 & Tiết 4):
   ```powershell
   dotnet run --project Buoi-5/ThucHanhAdoNet_Tiet1/ThucHanhAdoNet_Tiet1.csproj -- --all
   dotnet run --project Buoi-5/ThucHanhTransaction_Tiet4/ThucHanhTransaction_Tiet4.csproj
   ```


---

## Đồ án Mở rộng Hoàn chỉnh (`DoAn-MocGarden/`): Hệ thống Quản lý Kho hàng Đa tầng FEFO, Kiểm soát 3 Nguồn hàng, Dấu mộc số QC & Truy xuất QR Chống giả

- **Sinh viên thực hiện**: **Phùng Văn Hiếu** — **MSSV**: `2124110192`
- **Đề tài**: *Thiết kế và Lập trình Phần mềm Quản lý Kho hàng và Bán hàng đa tầng — Tiệm Rau củ quả sạch Mộc Garden*
- **CSDL trung tâm**: `PhungVanHieuMocGardenEnterpriseDb` (10 bảng chuẩn 3NF, lưu tập trung qua REST API, không kết nối cục bộ từ WinForms).

### 1. Kiến trúc 3 Mảnh Ghép Đồng Bộ
1. **Backend API trung tâm (`DoAn-MocGarden/MocGarden.API`)**:
   - Xử lý toàn bộ kiểm soát pháp lý 3 nguồn hàng, phân quyền 5 vai trò chống gian lận, ký số `HMAC-SHA256` ("Dấu mộc số" QC), điều phối kho đa tầng theo nguyên tắc **FEFO**, quản lý tem Serial chống sao chép và giao dịch POS đa bảng (Thanh toán `POST /api/pos/checkout` & Hủy đơn hoàn kệ Tầng 1 + mở khóa Tem Serial `DELETE /api/pos/cancel/{orderId}`) bọc trong **`SqlTransaction` (ACID)**.
   - Tích hợp đầy đủ các chuẩn kỹ thuật **Buổi 5**: `AdoProductController` (`/api/ado-products/barcode/{barcode}` với `SqlDataReader`, `/api/ado-products/disconnected-cache` & `count-by-category` với `DataTable` + `SqlDataAdapter`, `/api/ado-products/filter-stock`) và bộ 3 **Stored Procedures** (`sp_GetRevenueByCashier`, `sp_GetRevenueByDateRange`, `sp_GetTop5SellingProducts` qua `/api/reports/...` & `Enterprise_StoredProcedures.sql`).
2. **Ứng dụng Nội bộ Đa vai trò (`DoAn-MocGarden/MocGarden.WinForms`)**:
   - Kiến trúc Single-Form Shell phục vụ nhân sự nội bộ (Trang trại, QC, Thủ kho đa tầng, Thu ngân, Admin), tích hợp thư viện **`QRCoder`** và bộ dựng **Barcode 1D Code-128B chuẩn ISO/IEC 15417** để in tem nhãn màu 3 nguồn gốc + hỗ trợ súng quét mã vạch HID và giả lập cân điện tử tại quầy POS.
3. **Trang Web Truy xuất Nguồn gốc cho Khách hàng (`Mobile Web` tại `/trace` & `/trace/{code}`)**:
   - Tích hợp trực tiếp trên Backend (`http://<IP-LAN>:5250/trace/{ma-tem-hoac-lo}`) để người tiêu dùng dùng camera điện thoại thường quét mã QR trên khay rau/bảng kệ: xem hành trình lô hàng đa tầng, chữ ký Dấu mộc số QC, ảnh chụp giấy chứng nhận gốc (VietGAP, Kiểm dịch thực vật), nút **Copy mã chứng nhận** kèm **Link dẫn thẳng tới cổng tra cứu độc lập (TQC, Vinacontrol, Quacert, GlobalG.A.P.)**, và cảnh báo chống làm giả tem / cảnh báo lô thu hồi.

### 2. Kiểm soát Khóa Tự Động 3 Nguồn Hàng Đầu Vào

| Phân loại Nguồn (`SourceType`) | Hồ sơ / Bằng chứng bắt buộc | Quy tắc Khóa Tự Động trên Backend API | Nhận diện Bao bì / Tem nhãn |
| :--- | :--- | :--- | :--- |
| **1. Tự trồng chuẩn VietGAP** (`SelfGrown_VietGAP`) | Chứng nhận VietGAP Mộc Garden + Nhật ký canh tác (`PlotCode`, giống, phân/thuốc, ngày phun) + Lệnh thu hoạch | **Khóa thu hoạch** nếu `Ngày cắt < Ngày phun gần nhất + Số ngày cách ly` (demo sẵn trên `LUONG-C05-CACHLY`) hoặc giấy phép VietGAP hết hạn | Khung tem **Xanh Lá Mộc** (`#168048`) + Huy hiệu `VIETGAP` |
| **2. Thu mua nội địa truy xuất** (`Domestic_Partner`) | Số Hợp đồng NCC + Bản chụp chứng nhận VietGAP đối tác + Mã số vùng trồng | **Khóa nhập kho** nếu giấy chứng nhận hết hạn (`VietGAP-QC-EXPIRED-2024-99`), bị đình chỉ (`Suspended`), hoặc sản phẩm nằm ngoài phạm vi cấp phép trên giấy | Khung tem **Xanh Dương Truy Xuất** (`#1E64B4`) + Huy hiệu `VIETGAP` |
| **3. Nhập khẩu chính ngạch** (`Imported_Official`) | Quốc gia xuất xứ + Chứng nhận `GlobalG.A.P.` / `USDA Organic` + Tờ khai hải quan + Giấy kiểm dịch thực vật | **Khóa nhập kho** nếu thiếu số Giấy kiểm dịch thực vật (`PhytosanitaryNo`) hoặc xếp sai vùng nhiệt độ (bắt buộc vào **Kho lạnh sâu 0–4°C**, không được vào Kho mát thường) | Khung tem **Tím Vàng Kim** (`#6C3483`) + Mã **PLU** (đầu số `9` = Organic, VD `93616`) |

### 3. Tách Bạch 5 Vai Trò & Quy trình "Dấu Mộc Số" QC Chống Gian Lận

Tất cả tài khoản mẫu trong `DoAn-MocGarden` dùng mật khẩu kiểm thử **`123456`**:

| Vai trò (`Role`) | Tài khoản mẫu | Phạm vi nghiệp vụ & Chốt chặn chống gian lận |
| :--- | :--- | :--- |
| **`FarmStaff`** | `farm01`, `farm02` | Ghi nhật ký canh tác tại luống và tạo lệnh thu hoạch nháp (`Pending_QC`). Không có quyền tự duyệt hay in tem. |
| **`QC`** *(Người giữ dấu mộc)* | `qc01`, `qc02` | Đối chiếu **4 tiêu chí thực tế** (hạn dùng, phạm vi sản phẩm, diện tích vùng trồng, tổ chức cấp TQC/Vinacontrol/Quacert/GlobalG.A.P.) và bấm **Đóng Dấu mộc số (`Approved`)** sinh mã `DigitalStampHash` (`MGSIG-...`). **Chỉ duy nhất `QC` được ký (chặn cả `Admin` ký thay)**. |
| **`Warehouse`** | `warehouse01`, `warehouse02` | Lập phiếu nhập đối tác/nhập khẩu vào **Tầng 2** (Kho mát 5–12°C / Kho lạnh sâu 0–4°C), xuất hàng xuống **Tầng 1 theo nguyên tắc FEFO** (hết hạn trước xuất trước), sinh/in **Tem QR + Barcode 1D** (chỉ mở khi lô đã có Dấu mộc số QC), và xuất hủy hao hụt / thu hồi (`StockDisposal`). |
| **`Cashier`** | `cashier01`, `cashier02` | Bán hàng kép tại Quầy POS Tầng 1: quét từng tem Serial cho hàng đóng gói sẵn (`PrePacked`, 1 tem = 1 khay) hoặc quét mã lô/PLU kết hợp **Cân điện tử (`kg`, `decimal(18,3)`)** cho hàng bán cân (`BulkByWeight`). Không được sửa lô hay hạn dùng. |
| **`Admin`** | `admin` | Quản trị hồ sơ chứng nhận (upload ảnh chứng từ gốc `.jpg`/`.png`/`.svg`), danh mục sản phẩm PLU, nhân sự 5 vai trò và xem Dashboard báo cáo đa tầng (chế độ giám sát chỉ đọc trên các khâu vận hành). |

### 4. Cách Chạy & Kịch Bản Bảo Vệ Đồ Án (`DoAn-MocGarden/`)

1. **Khởi tạo CSDL** `PhungVanHieuMocGardenEnterpriseDb`:
   - Khi khởi chạy `MocGarden.API`, hệ thống sẽ **tự động tạo CSDL, nạp sẵn toàn bộ dữ liệu mẫu + 4 bản chụp chứng nhận gốc và đồng bộ 3 Stored Procedures Buổi 5** nếu SQL Server đang chạy; hoặc bạn có thể chạy trực tiếp file script `DoAn-MocGarden/Database/MocGardenEnterpriseDb.sql` (kèm `DoAn-MocGarden/Database/Enterprise_StoredProcedures.sql`) trên SSMS.
2. **Chạy Backend API + Cổng Mobile Web QR (cổng `5250`)**:
   ```powershell
   dotnet run --project DoAn-MocGarden/MocGarden.API/MocGarden.API.csproj --launch-profile http
   ```
   - Swagger UI: `http://localhost:5250/swagger`
   - **Cổng Mobile Web Truy xuất QR**: `http://localhost:5250/trace` (hoặc quét bằng điện thoại cùng mạng Wi-Fi qua `http://<IP-LAN-May-Tinh>:5250/trace/MG-VG01-0003`).
3. **Chạy Ứng dụng WinForms Đa vai trò**:
   ```powershell
   dotnet run --project DoAn-MocGarden/MocGarden.WinForms/MocGarden.WinForms.csproj
   ```
   - Trên màn hình Đăng nhập đã tích hợp sẵn **5 nút chọn nhanh vai trò** (`farm01`, `qc01`, `warehouse01`, `cashier01`, `admin`) để chuyển vai diễn tập trọn vẹn luồng khép kín trong 1 phút.
