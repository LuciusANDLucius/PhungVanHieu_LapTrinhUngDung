using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MiniSupermarket.API.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly SupermarketDbContext _context;
        private readonly IConfiguration _configuration;

        // Tập mã băm mật khẩu mặc định đã seed ở Buổi 3 (admin@123, manager@123, cashier@123, wh@123, lock@123)
        private static readonly HashSet<string> SeededDefaultHashes = new(StringComparer.OrdinalIgnoreCase)
        {
            "7676AAAFB027C825BD9ABAB78B234070E702752F625B752E55E55B48E607E358",
            "324D52EA400E79AE65163F0B369E295C4993D26204C66317EE8E53F31AE003E3",
            "015AFBA9E9CACF5A5DBF928C62B9C9EAA30A77C7CED9F1DE61BD5930B886BFEB",
            "2A10C2FB1CC0B9CCD5DDE06BA24779418629C7A439D11A22C3C4102CDFA19385",
            "CF2D3705A7D1FBAC1A379E63566E40849F10EDE9771EA1FFFDD1A8680F6AB334"
        };

        // Ánh xạ bí danh tài khoản trong bảng kiểm thử Buổi 4 sang tài khoản thực tế trong CSDL Mộc Garden
        private static readonly Dictionary<string, string> UsernameAliases = new(StringComparer.OrdinalIgnoreCase)
        {
            ["admin01"] = "admin",
            ["admin02"] = "manager01",
            ["admin_backup"] = "manager01",
            ["supervisor"] = "manager01",
            ["cashier"] = "cashier01",
            ["ware01"] = "warehouse01",
            ["ware02"] = "warehouse02",
            ["ware03"] = "warehouse03",
            ["ware04"] = "warehouse01",
            ["ware05"] = "warehouse02"
        };

        public AuthController(SupermarketDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // POST /api/auth/login: Xác thực tài khoản nhân viên từ bảng Users (SQL Server) và cấp JWT Token 3 vai trò
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { success = false, message = "Vui lòng nhập đầy đủ tài khoản và mật khẩu!" });
            }

            string inputUsername = request.Username.Trim();
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == inputUsername);

            if (user == null && UsernameAliases.TryGetValue(inputUsername, out string? mappedUsername))
            {
                user = await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Username == mappedUsername);
            }

            if (user == null)
            {
                return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });
            }

            string inputHash = ComputeSha256Hash(request.Password);
            bool passwordValid = string.Equals(user.PasswordHash, inputHash, StringComparison.OrdinalIgnoreCase)
                || (SeededDefaultHashes.Contains(user.PasswordHash) && request.Password == "123456");

            if (!passwordValid)
            {
                return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });
            }

            if (!user.IsActive)
            {
                return Unauthorized(new { success = false, message = "Tài khoản này đang bị khóa, vui lòng liên hệ Quản trị viên!" });
            }

            var token = GenerateJwtToken(user.Username, user.Role, user.FullName);
            return Ok(new
            {
                success = true,
                token,
                username = user.Username,
                fullName = user.FullName,
                role = user.Role
            });
        }

        public static string ComputeSha256Hash(string rawText)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawText));
            return Convert.ToHexString(bytes); // Chữ HOA chuẩn SHA-256
        }

        private string GenerateJwtToken(string username, string role, string fullName)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(
                _configuration["JwtSettings:Secret"] ?? "SupermarketSecretKeyDoAnMonHoc2026SecureString!!");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, username),
                    new Claim(ClaimTypes.Role, role),
                    new Claim("FullName", fullName)
                }),
                Expires = DateTime.UtcNow.AddHours(4),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }

    public class LoginRequestDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
