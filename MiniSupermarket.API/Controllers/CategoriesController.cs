using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Bắt buộc phải có Token hợp lệ mới gọi được các API trong Controller này
    public class CategoriesController : ControllerBase
    {
        private static readonly List<Category> _categories = new()
        {
            new Category { CategoryId = 1, CategoryName = "Đồ uống", Description = "Nước giải khát, nước suối, trà đóng chai" },
            new Category { CategoryId = 2, CategoryName = "Bánh kẹo", Description = "Bánh quy, snack, kẹo các loại" },
            new Category { CategoryId = 3, CategoryName = "Gia vị", Description = "Nước mắm, dầu ăn, hạt nêm, đường" },
            new Category { CategoryId = 4, CategoryName = "Sữa & Chế phẩm", Description = "Sữa tươi, sữa chua, phô mai" },
            new Category { CategoryId = 5, CategoryName = "Rau củ quả", Description = "Rau xanh, củ, trái cây tươi" },
            new Category { CategoryId = 6, CategoryName = "Thịt & Hải sản", Description = "Thịt heo, bò, gà, cá, tôm đông lạnh" },
            new Category { CategoryId = 7, CategoryName = "Đồ gia dụng", Description = "Chén bát, khăn giấy, nước rửa chén, bột giặt" },
            new Category { CategoryId = 8, CategoryName = "Mì & Thực phẩm khô", Description = "Mì gói, bún, phở, gạo, đồ hộp" }
        };

        // 1. Lấy toàn bộ danh sách nhóm hàng
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_categories);
        }

        // 2. Lấy chi tiết nhóm hàng theo Id
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var category = _categories.FirstOrDefault(c => c.CategoryId == id);
            if (category == null)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng!" });
            }
            return Ok(category);
        }

        // 3. Tìm kiếm nhóm hàng theo từ khóa
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return Ok(_categories);
            }

            var results = _categories
                .Where(c => c.CategoryName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                         || (!string.IsNullOrEmpty(c.Description) && c.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            return Ok(results);
        }

        // 4. Thêm mới nhóm hàng (Chỉ Admin)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create([FromBody] Category category)
        {
            int nextId = _categories.Count > 0 ? _categories.Max(c => c.CategoryId) + 1 : 1;
            category.CategoryId = nextId;
            _categories.Add(category);

            return CreatedAtAction(nameof(GetById), new { id = category.CategoryId }, category);
        }

        // 5. Cập nhật nhóm hàng (Chỉ Admin)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Update(int id, [FromBody] Category updatedCategory)
        {
            var existing = _categories.FirstOrDefault(c => c.CategoryId == id);
            if (existing == null)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần cập nhật!" });
            }

            existing.CategoryName = updatedCategory.CategoryName;
            existing.Description = updatedCategory.Description;

            return Ok(existing);
        }

        // 6. Xóa nhóm hàng (Chỉ Admin được xóa, Cashier bị chặn với mã 403)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var existing = _categories.FirstOrDefault(c => c.CategoryId == id);
            if (existing == null)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa!" });
            }

            _categories.Remove(existing);
            return NoContent();
        }

        // 7. Kiểm tra quyền Admin (Chỉ tài khoản có Role = Admin mới được gọi)
        [HttpGet("admin-dashboard")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAdminDashboard()
        {
            return Ok(new { message = "Chào mừng Admin! Bạn có toàn quyền quản trị hệ thống siêu thị mini." });
        }

        // 8. Kiểm tra quyền chung cho nhân viên (Cả Admin và Cashier đều gọi được)
        [HttpGet("staff-pos")]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult GetStaffPos()
        {
            return Ok(new { message = "Màn hình POS Thu ngân sẵn sàng phục vụ bán hàng." });
        }
    }
}
