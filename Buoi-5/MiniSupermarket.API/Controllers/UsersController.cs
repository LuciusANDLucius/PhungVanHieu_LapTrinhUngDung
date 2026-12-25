using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        private static readonly HashSet<string> ValidRoles = new(StringComparer.OrdinalIgnoreCase)
        {
            "Admin", "Cashier", "Warehouse"
        };

        public UsersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. GET /api/users: Danh sách toàn bộ tài khoản nhân viên
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users
                .AsNoTracking()
                .OrderBy(u => u.UserId)
                .Select(u => new
                {
                    Id = u.UserId,
                    u.UserId,
                    u.Username,
                    u.FullName,
                    u.Role,
                    u.IsActive
                })
                .ToListAsync();

            return Ok(users);
        }

        // 2. POST /api/users: Tạo tài khoản nhân viên mới (Admin / Cashier / Warehouse)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest(new { message = "Tên đăng nhập và mật khẩu không được để trống!" });
            }

            string username = dto.Username.Trim();
            if (await _context.Users.AnyAsync(u => u.Username == username))
            {
                return Conflict(new { message = $"Tên đăng nhập '{username}' đã tồn tại!" });
            }

            string normalizedRole = NormalizeRole(dto.Role);
            var user = new User
            {
                Username = username,
                PasswordHash = AuthController.ComputeSha256Hash(dto.Password.Trim()),
                FullName = string.IsNullOrWhiteSpace(dto.FullName) ? username : dto.FullName.Trim(),
                Role = normalizedRole,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Id = user.UserId,
                user.UserId,
                user.Username,
                user.FullName,
                user.Role,
                user.IsActive
            });
        }

        // 3. PUT /api/users/{id}/reset-password: Đặt lại mật khẩu nhân viên (mặc định 123456)
        [HttpPut("{id:int}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordDto? dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản nhân viên!" });
            }

            string newPass = string.IsNullOrWhiteSpace(dto?.NewPassword) ? "123456" : dto!.NewPassword.Trim();
            user.PasswordHash = AuthController.ComputeSha256Hash(newPass);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Đã đặt lại mật khẩu cho tài khoản '{user.Username}' thành công!" });
        }

        // 4. PUT /api/users/{id}/toggle-lock: Khóa / Mở khóa tài khoản nhân viên
        [HttpPut("{id:int}/toggle-lock")]
        public async Task<IActionResult> ToggleLock(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản nhân viên!" });
            }

            string? currentUsername = User.Identity?.Name;
            if (!string.IsNullOrEmpty(currentUsername) &&
                string.Equals(user.Username, currentUsername, StringComparison.OrdinalIgnoreCase) &&
                user.IsActive)
            {
                return BadRequest(new { message = "Không thể tự khóa tài khoản Quản trị viên đang đăng nhập!" });
            }

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();

            string stateText = user.IsActive ? "mở khóa" : "khóa";
            return Ok(new
            {
                message = $"Đã {stateText} tài khoản '{user.Username}'!",
                user.UserId,
                user.Username,
                user.IsActive
            });
        }

        private static string NormalizeRole(string? role)
        {
            if (string.IsNullOrWhiteSpace(role)) return "Cashier";
            foreach (var r in ValidRoles)
            {
                if (string.Equals(r, role.Trim(), StringComparison.OrdinalIgnoreCase))
                    return r;
            }
            return "Cashier";
        }
    }

    public class CreateUserDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Cashier";
    }

    public class ResetPasswordDto
    {
        public string? NewPassword { get; set; }
    }
}
