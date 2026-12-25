/*
 * Ho ten sinh vien: Phung Van Hieu
 * Ma sinh vien: 2414110192
 * Mo ta: Auth & Master Data API (5 vai tro, Danh muc, San pham PLU, Ho so Chung nhan & Upload anh chung tu)
 */
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MocGarden.API.Data;
using MocGarden.API.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MocGarden.API.Controllers
{
    [Route("api")]
    [ApiController]
    public class AuthAndMasterController : ControllerBase
    {
        private readonly MocGardenDbContext _db;
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _env;

        public AuthAndMasterController(MocGardenDbContext db, IConfiguration config, IWebHostEnvironment env)
        {
            _db = db;
            _config = config;
            _env = env;
        }

        // POST /api/auth/login: Xac thuc 5 vai tro (Admin, FarmStaff, QC, Warehouse, Cashier)
        [HttpPost("auth/login")]
        public async Task<IActionResult> Login([FromBody] EnterpriseLoginDto req)
        {
            if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
            {
                return BadRequest(new { success = false, message = "Vui lòng nhập đầy đủ tài khoản và mật khẩu!" });
            }

            string uname = req.Username.Trim();
            var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username == uname);
            if (user == null)
            {
                return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });
            }

            string hash = MocGardenDbContext.ComputeSha256(req.Password);
            if (!string.Equals(user.PasswordHash, hash, StringComparison.OrdinalIgnoreCase))
            {
                return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });
            }

            if (!user.IsActive)
            {
                return Unauthorized(new { success = false, message = "Tài khoản đã bị khóa!" });
            }

            string secret = _config["JwtSettings:Secret"] ?? "MocGardenEnterpriseDigitalStampAndJwtSecretKey2026!!";
            var tokenHandler = new JwtSecurityTokenHandler();
            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role),
                    new Claim("FullName", user.FullName)
                }),
                Expires = DateTime.UtcNow.AddHours(6),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            string jwt = tokenHandler.WriteToken(tokenHandler.CreateToken(descriptor));
            return Ok(new
            {
                success = true,
                token = jwt,
                userId = user.UserId,
                username = user.Username,
                fullName = user.FullName,
                role = user.Role
            });
        }

        // DANH MUC NHOM HANG
        [HttpGet("master/categories")]
        [Authorize]
        public async Task<IActionResult> GetCategories() =>
            Ok(await _db.Categories.AsNoTracking().OrderBy(c => c.CategoryId).ToListAsync());

        // DANH MUC SAN PHAM (PREPACKED / BULKBYWEIGHT / PLU / VUNG NHIET DO)
        [HttpGet("master/products")]
        [Authorize]
        public async Task<IActionResult> GetProducts()
        {
            var list = await _db.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .OrderBy(p => p.ProductId)
                .Select(p => new
                {
                    p.ProductId,
                    p.SkuBarcode,
                    p.ProductName,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : "",
                    p.SaleMode,
                    p.UnitName,
                    p.Price,
                    p.DefaultSourceType,
                    p.RequiredTempZone,
                    p.PluCode
                })
                .ToListAsync();
            return Ok(list);
        }

        [HttpPost("master/products")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateProduct([FromBody] Product dto)
        {
            if (string.IsNullOrWhiteSpace(dto.SkuBarcode) || string.IsNullOrWhiteSpace(dto.ProductName))
            {
                return BadRequest(new { message = "Mã SKU/Barcode và Tên sản phẩm không được để trống!" });
            }

            if (await _db.Products.AnyAsync(p => p.SkuBarcode == dto.SkuBarcode.Trim()))
            {
                return Conflict(new { message = "Mã SKU/Barcode đã tồn tại!" });
            }

            dto.ProductId = 0;
            dto.SkuBarcode = dto.SkuBarcode.Trim();
            dto.ProductName = dto.ProductName.Trim();
            _db.Products.Add(dto);
            await _db.SaveChangesAsync();
            return Ok(dto);
        }

        // HO SO CHUNG NHAN (VIETGAP / GLOBALG.A.P. / USDA ORGANIC)
        [HttpGet("master/certificates")]
        [Authorize]
        public async Task<IActionResult> GetCertificates()
        {
            var certs = await _db.Certificates
                .AsNoTracking()
                .OrderBy(c => c.CertificateId)
                .ToListAsync();
            return Ok(certs);
        }

        [HttpPost("master/certificates")]
        [Authorize(Roles = "Admin,QC")]
        public async Task<IActionResult> CreateCertificate([FromBody] Certificate cert)
        {
            if (string.IsNullOrWhiteSpace(cert.CertificateNo) || string.IsNullOrWhiteSpace(cert.HolderName))
            {
                return BadRequest(new { message = "Số giấy chứng nhận và Tên đơn vị sở hữu không được để trống!" });
            }

            if (await _db.Certificates.AnyAsync(c => c.CertificateNo == cert.CertificateNo.Trim()))
            {
                return Conflict(new { message = "Số giấy chứng nhận đã tồn tại trong hệ thống!" });
            }

            cert.CertificateId = 0;
            cert.CertificateNo = cert.CertificateNo.Trim();
            _db.Certificates.Add(cert);
            await _db.SaveChangesAsync();
            return Ok(cert);
        }

        [HttpPut("master/certificates/{id:int}/status")]
        [Authorize(Roles = "Admin,QC")]
        public async Task<IActionResult> UpdateCertificateStatus(int id, [FromBody] UpdateCertStatusDto dto)
        {
            var cert = await _db.Certificates.FindAsync(id);
            if (cert == null) return NotFound(new { message = "Không tìm thấy hồ sơ chứng nhận!" });

            cert.Status = dto.Status;
            if (!string.IsNullOrWhiteSpace(dto.CertificateImageUrl))
            {
                cert.CertificateImageUrl = dto.CertificateImageUrl.Trim();
            }
            await _db.SaveChangesAsync();
            return Ok(new { message = $"Đã cập nhật trạng thái giấy chứng nhận '{cert.CertificateNo}' thành '{cert.Status}'!", cert });
        }

        // UPLOAD ANH CHUP CHUNG TU GOC (VIETGAP / KIEM DICH THUC VAT / HAI QUAN)
        [HttpPost("master/upload-certificate-image")]
        [Authorize(Roles = "Admin,QC,Warehouse,FarmStaff")]
        public async Task<IActionResult> UploadCertificateImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "Vui lòng chọn tệp hình ảnh chứng từ!" });
            }

            string ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var allowed = new HashSet<string> { ".jpg", ".jpeg", ".png", ".webp", ".svg" };
            if (!allowed.Contains(ext))
            {
                return BadRequest(new { message = "Chỉ chấp nhận ảnh chứng từ định dạng .jpg, .png, .webp hoặc .svg!" });
            }

            string webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
            string uploadDir = Path.Combine(webRoot, "uploads", "certificates");
            Directory.CreateDirectory(uploadDir);

            string fileName = $"cert-{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString()[..6]}{ext}";
            string fullPath = Path.Combine(uploadDir, fileName);

            await using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            string relativeUrl = $"/uploads/certificates/{fileName}";
            return Ok(new { success = true, imageUrl = relativeUrl, fileName });
        }

        // QUAN TRI NHAN SU 5 VAI TRO (CHI ADMIN)
        [HttpGet("master/users")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUsers() =>
            Ok(await _db.Users.AsNoTracking().OrderBy(u => u.UserId).Select(u => new
            {
                u.UserId,
                u.Username,
                u.FullName,
                u.Role,
                u.IsActive
            }).ToListAsync());

        [HttpPost("master/users")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateUser([FromBody] CreateEnterpriseUserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest(new { message = "Tên đăng nhập và mật khẩu là bắt buộc!" });
            }

            string uname = dto.Username.Trim();
            if (await _db.Users.AnyAsync(u => u.Username == uname))
            {
                return Conflict(new { message = "Tên đăng nhập đã tồn tại!" });
            }

            var validRoles = new[] { "Admin", "FarmStaff", "QC", "Warehouse", "Cashier" };
            string role = validRoles.FirstOrDefault(r => string.Equals(r, dto.Role, StringComparison.OrdinalIgnoreCase)) ?? "Cashier";

            var user = new User
            {
                Username = uname,
                PasswordHash = MocGardenDbContext.ComputeSha256(dto.Password.Trim()),
                FullName = string.IsNullOrWhiteSpace(dto.FullName) ? uname : dto.FullName.Trim(),
                Role = role,
                IsActive = true
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return Ok(new { user.UserId, user.Username, user.FullName, user.Role, user.IsActive });
        }

        [HttpPut("master/users/{id:int}/toggle-lock")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ToggleUserLock(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return NotFound(new { message = "Không tìm thấy tài khoản!" });

            if (string.Equals(user.Username, User.Identity?.Name, StringComparison.OrdinalIgnoreCase) && user.IsActive)
            {
                return BadRequest(new { message = "Không thể tự khóa tài khoản đang đăng nhập!" });
            }

            user.IsActive = !user.IsActive;
            await _db.SaveChangesAsync();
            return Ok(new { message = $"Đã {(user.IsActive ? "mở khóa" : "khóa")} tài khoản {user.Username}!", user.IsActive });
        }

        // KHACH HANG THAN THIET
        [HttpGet("master/customers")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> GetCustomers() =>
            Ok(await _db.Customers.AsNoTracking().OrderBy(c => c.CustomerId).ToListAsync());

        [HttpGet("master/customers/by-phone/{phone}")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> GetCustomerByPhone(string phone)
        {
            var cust = await _db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.PhoneNumber == phone.Trim());
            if (cust == null) return NotFound(new { message = "Không tìm thấy khách hàng thành viên!" });
            return Ok(cust);
        }
    }

    public class EnterpriseLoginDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class UpdateCertStatusDto
    {
        public string Status { get; set; } = "Active";
        public string? CertificateImageUrl { get; set; }
    }

    public class CreateEnterpriseUserDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Cashier";
    }
}
