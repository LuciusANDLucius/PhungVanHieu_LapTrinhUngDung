using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")] // Yêu cầu đăng nhập bằng quyền Admin hoặc Cashier
    public class CustomersController : ControllerBase
    {
        private static readonly List<Customer> _customers = new()
        {
            new Customer
            {
                CustomerId = 1,
                CustomerName = "Nguyễn Văn An",
                PhoneNumber = "0901234567",
                Address = "123 Lê Lợi, Phường Bến Thành, TP.HCM",
                RewardPoints = 150,
                MembershipRank = "Bạc"
            },
            new Customer
            {
                CustomerId = 2,
                CustomerName = "Trần Thị Bình",
                PhoneNumber = "0912345678",
                Address = "45 Nguyễn Huệ, Phường Sài Gòn, TP.HCM",
                RewardPoints = 520,
                MembershipRank = "Vàng"
            },
            new Customer
            {
                CustomerId = 3,
                CustomerName = "Lê Hoàng Cường",
                PhoneNumber = "0987654321",
                Address = "78 Cách Mạng Tháng 8, Phường Bàn Cờ, TP.HCM",
                RewardPoints = 40,
                MembershipRank = "Chuẩn"
            },
            new Customer { CustomerId = 4, CustomerName = "Phạm Thị Dung", PhoneNumber = "0903456789", Address = "12 Hai Bà Trưng, Phường Tân Định, TP.HCM", RewardPoints = 800, MembershipRank = "Vàng" },
            new Customer { CustomerId = 5, CustomerName = "Võ Minh Em", PhoneNumber = "0934567890", Address = "90 Lý Thường Kiệt, Phường Diên Hồng, TP.HCM", RewardPoints = 230, MembershipRank = "Bạc" },
            new Customer { CustomerId = 6, CustomerName = "Đặng Quốc Phong", PhoneNumber = "0945678901", Address = "34 Trần Hưng Đạo, Phường Chợ Lớn, TP.HCM", RewardPoints = 15, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 7, CustomerName = "Hoàng Thu Giang", PhoneNumber = "0976789012", Address = "56 Võ Văn Tần, Phường Xuân Hòa, TP.HCM", RewardPoints = 610, MembershipRank = "Vàng" },
            new Customer { CustomerId = 8, CustomerName = "Bùi Anh Hào", PhoneNumber = "0967890123", Address = "21 Phan Xích Long, Phường Phú Nhuận, TP.HCM", RewardPoints = 120, MembershipRank = "Bạc" },
            new Customer { CustomerId = 9, CustomerName = "Ngô Thanh Hà", PhoneNumber = "0988901234", Address = "8 Nguyễn Trãi, Phường Chợ Lớn, TP.HCM", RewardPoints = 70, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 10, CustomerName = "Lý Gia Khang", PhoneNumber = "0919012345", Address = "150 Điện Biên Phủ, Phường Gia Định, TP.HCM", RewardPoints = 540, MembershipRank = "Vàng" }
        };

        // 1. Lấy toàn bộ danh sách khách hàng
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_customers);
        }

        // 2. Lấy chi tiết khách hàng theo Id
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng!" });
            }
            return Ok(customer);
        }

        // 3. Tìm kiếm khách hàng theo tên hoặc số điện thoại
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return Ok(_customers);
            }

            var results = _customers
                .Where(c => c.CustomerName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                         || c.PhoneNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(results);
        }

        // 4. Thêm mới khách hàng (Data Annotations tự động kiểm tra ModelState)
        [HttpPost]
        public IActionResult Create([FromBody] Customer customer)
        {
            int nextId = _customers.Count > 0 ? _customers.Max(c => c.CustomerId) + 1 : 1;
            customer.CustomerId = nextId;
            customer.MembershipRank = CalculateRank(customer.RewardPoints);
            _customers.Add(customer);

            return CreatedAtAction(nameof(GetById), new { id = customer.CustomerId }, customer);
        }

        // 5. Cập nhật thông tin khách hàng
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Customer updatedCustomer)
        {
            var existing = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (existing == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần cập nhật!" });
            }

            existing.CustomerName = updatedCustomer.CustomerName;
            existing.PhoneNumber = updatedCustomer.PhoneNumber;
            existing.Address = updatedCustomer.Address;
            existing.RewardPoints = updatedCustomer.RewardPoints;
            existing.MembershipRank = string.IsNullOrWhiteSpace(updatedCustomer.MembershipRank)
                ? CalculateRank(updatedCustomer.RewardPoints)
                : updatedCustomer.MembershipRank;

            return Ok(existing);
        }

        // 6. DELETE: Chỉ tài khoản có Role = Admin mới được phép xóa khách hàng
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
            }

            _customers.Remove(customer);
            return NoContent();
        }

        private static string CalculateRank(int rewardPoints)
        {
            if (rewardPoints >= 500) return "Vàng";
            if (rewardPoints >= 100) return "Bạc";
            return "Chuẩn";
        }
    }
}

