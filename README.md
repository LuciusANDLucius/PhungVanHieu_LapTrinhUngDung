# PhungVanHieu_LapTrinhUngDung — Quản lý Kho hàng và Bán hàng đa tầng: Tiệm Rau củ quả sạch Mộc Garden

Đồ án môn học **Lập trình ứng dụng** — Hệ thống quản lý siêu thị mini gồm Backend Web API (`MiniSupermarket.API`) và Client Windows Forms (`MiniSupermarket.WinForms`).

## Cấu trúc Solution

- `Buoi-2/`: Toàn bộ mã nguồn Buổi 2 (JWT, phân quyền, validation).
- `Buoi-2/MiniSupermarket.slnx`: Solution tổng hợp.
- `Buoi-2/MiniSupermarket.API`: ASP.NET Core Web API (.NET 8.0) bảo mật bằng JWT Bearer Authentication & Role-based Authorization.
- `Buoi-2/MiniSupermarket.WinForms`: Ứng dụng Windows Forms (.NET 8.0) kết nối REST API với `HttpClient` đính kèm Bearer Token.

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
- **Entities** (`Models/`): `Category` (bảng `Categories`), `Product` (bảng `Products`, khóa ngoại `CategoryId` quan hệ 1-N với `Category`), `Customer` (bảng `Customers`: `CustomerId` IDENTITY, `CustomerName` NVARCHAR(100), `PhoneNumber` VARCHAR(15), `Address` NVARCHAR(200) null, `RewardPoints` mặc định 0, `MembershipRank` NVARCHAR(50) mặc định `'Chuẩn'`).
- **`SupermarketDbContext`** (`Data/`): 3 `DbSet` và Data Seeding theo chủ đề **Tiệm Rau củ quả sạch Mộc Garden**: 6 nhóm hàng (Rau ăn lá, Củ & Rễ, Quả & Cà, Trái cây sạch, Nấm & Đậu, Rau thơm & Gia vị), 18 sản phẩm (mã vạch, giá VNĐ, tồn kho) và 6 khách hàng thân thiết (3 khách đầu giữ đúng đề: Nguyễn Văn A - Vàng - 150 điểm, Trần Thị B - Bạc - 50 điểm, Lê Văn C - Chuẩn - 10 điểm).
- **Connection String** trong `appsettings.json` và đăng ký `AddDbContext<SupermarketDbContext>(UseSqlServer(...))` trong `Program.cs`.
- **Migrations** (`Migrations/`): `InitialCreateDatabase` (Categories, Products cùng dữ liệu mẫu) và `AddCustomersTable` (Customers cùng khách hàng mẫu).
- **`CategoriesController`, `CustomersController`** viết lại bằng EF Core + `async/await` + LINQ (`ToListAsync`, `FindAsync`, `SaveChangesAsync`, `AsNoTracking`). Vẫn giữ phân quyền JWT: Cashier chỉ xem nhóm hàng; Cashier thêm, sửa được khách hàng; chỉ Admin được xóa khách hàng.
- **WinForms `FormCustomerManagement`**: bổ sung `txtCustomerId` (chỉ đọc), `cboMembershipRank`, nút `btnLoad`; dữ liệu đọc ghi trực tiếp qua API xuống SQL Server.

### Cách chạy
1. Cài SQL Server (hoặc SQL Express) và kiểm tra `ConnectionStrings:DefaultConnection` trong `Buoi-3/MiniSupermarket.API/appsettings.json`.
   - Windows Authentication (mặc định): `Server=localhost;Database=PhungVanHieuMocGardenDb;Trusted_Connection=True;TrustServerCertificate=True;`
   - Dùng tài khoản `sa`: `Server=.;Database=PhungVanHieuMocGardenDb;User Id=sa;Password=123456;MultipleActiveResultSets=true;TrustServerCertificate=True`
   - SQL Express: đổi `Server=.` thành `Server=.\SQLEXPRESS`.
2. Tạo cơ sở dữ liệu và bảng bằng một trong hai cách:
   - Package Manager Console (Visual Studio, Default project = `MiniSupermarket.API`): `Update-Database`
   - Hoặc dòng lệnh:
     ```powershell
     dotnet tool install --global dotnet-ef --version 8.0.11
     cd Buoi-3
     dotnet ef database update --project MiniSupermarket.API
     ```
   - Hoặc chạy file script `Buoi-3/Database/MocGardenDb.sql` trong SSMS (đã sinh từ 2 migration).
3. Chạy API và WinForms như Buổi 2 nhưng đổi đường dẫn thành `Buoi-3/...`:
   ```powershell
   dotnet run --project Buoi-3/MiniSupermarket.API/MiniSupermarket.API.csproj --launch-profile http
   dotnet run --project Buoi-3/MiniSupermarket.WinForms/MiniSupermarket.WinForms.csproj
   ```

