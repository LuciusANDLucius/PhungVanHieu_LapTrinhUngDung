# PhungVanHieu_LapTrinhUngDung — MiniSupermarket System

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





