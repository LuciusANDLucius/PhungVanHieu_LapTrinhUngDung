using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")] // Yêu cầu đăng nhập bằng quyền Admin hoặc Cashier
    public class CustomersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public CustomersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. GET /api/customers: Lấy toàn bộ danh sách khách hàng từ SQL Server
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Customers.AsNoTracking().ToListAsync();
            return Ok(list);
        }

        // 2. GET /api/customers/{id}: Lấy chi tiết khách hàng theo mã định danh
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng!" });
            }
            return Ok(customer);
        }

        // 3. GET /api/customers/search?keyword=...: Tìm theo tên hoặc số điện thoại
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return await GetAll();
            }

            var results = await _context.Customers
                .AsNoTracking()
                .Where(c => c.CustomerName.Contains(keyword) || c.PhoneNumber.Contains(keyword))
                .ToListAsync();
            return Ok(results);
        }

        // 3b. GET /api/customers/by-phone/{phone}: Tra cứu nhanh khách hàng thân thiết theo SĐT tại quầy POS
        [HttpGet("by-phone/{phone}")]
        public async Task<IActionResult> GetByPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return BadRequest(new { message = "Vui lòng nhập số điện thoại!" });
            }

            var customer = await _context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.PhoneNumber == phone.Trim());

            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng thành viên với SĐT này!" });
            }

            return Ok(customer);
        }

        // 4. POST /api/customers: Thêm mới khách hàng (Data Annotations tự kiểm tra ModelState)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Customer customer)
        {
            if (await _context.Customers.AnyAsync(c => c.PhoneNumber == customer.PhoneNumber))
            {
                return Conflict(new { message = "Số điện thoại khách hàng đã tồn tại!" });
            }

            customer.CustomerId = 0; // Để SQL Server tự sinh Identity
            if (string.IsNullOrWhiteSpace(customer.MembershipRank))
            {
                customer.MembershipRank = "Chuẩn";
            }

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = customer.CustomerId }, customer);
        }

        // 5. PUT /api/customers/{id}: Cập nhật thông tin và hạng thẻ
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Customer updated)
        {
            var existing = await _context.Customers.FindAsync(id);
            if (existing == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần cập nhật!" });
            }

            if (await _context.Customers.AnyAsync(c => c.PhoneNumber == updated.PhoneNumber && c.CustomerId != id))
            {
                return Conflict(new { message = "Số điện thoại đã thuộc về khách hàng khác!" });
            }

            existing.CustomerName = updated.CustomerName;
            existing.PhoneNumber = updated.PhoneNumber;
            existing.Address = updated.Address;
            existing.RewardPoints = updated.RewardPoints;
            if (!string.IsNullOrWhiteSpace(updated.MembershipRank))
            {
                existing.MembershipRank = updated.MembershipRank;
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 6. DELETE /api/customers/{id}: Chỉ tài khoản có Role = Admin mới được xóa
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
            }

            if (await _context.Orders.AnyAsync(o => o.CustomerId == id))
            {
                return Conflict(new { message = "Không thể xóa khách hàng đã phát sinh hóa đơn!" });
            }

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
