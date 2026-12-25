using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // POST /api/orders/checkout: Thanh toán giỏ hàng POS trên EF Core (Buổi 4)
        [HttpPost("checkout")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Checkout([FromBody] EfOrderCheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Giỏ hàng đang trống!" });
            }

            string cashier = string.IsNullOrWhiteSpace(request.CashierUsername)
                ? (User.Identity?.Name ?? "cashier01")
                : request.CashierUsername.Trim();

            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                // Xác định khách hàng theo SĐT hoặc mã khách hàng (mặc định CustomerId = 15 là khách lẻ/vãng lai)
                Customer? customer = null;
                if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
                {
                    string phone = request.CustomerPhone.Trim();
                    customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phone);
                }

                if (customer == null && request.CustomerId > 0)
                {
                    customer = await _context.Customers.FindAsync(request.CustomerId);
                }

                customer ??= await _context.Customers.FindAsync(15)
                          ?? await _context.Customers.OrderBy(c => c.CustomerId).FirstOrDefaultAsync();

                if (customer == null)
                {
                    return BadRequest(new { message = "Chưa có dữ liệu khách hàng mặc định trong CSDL!" });
                }

                decimal finalAmount = 0m;
                int totalItems = 0;
                var orderDetails = new List<OrderDetail>();

                foreach (var item in request.Items)
                {
                    if (item.Quantity <= 0)
                    {
                        throw new InvalidOperationException("Số lượng sản phẩm phải lớn hơn 0!");
                    }

                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null)
                    {
                        throw new InvalidOperationException($"Không tìm thấy sản phẩm mã ID = {item.ProductId}!");
                    }

                    if (product.StockQuantity < item.Quantity)
                    {
                        throw new InvalidOperationException(
                            $"Sản phẩm '{product.ProductName}' không đủ tồn kho (Tồn: {product.StockQuantity}, Mua: {item.Quantity})!");
                    }

                    decimal unitPrice = item.UnitPrice > 0 ? item.UnitPrice : product.Price;
                    decimal lineTotal = unitPrice * item.Quantity;

                    product.StockQuantity -= item.Quantity;
                    finalAmount += lineTotal;
                    totalItems += item.Quantity;

                    orderDetails.Add(new OrderDetail
                    {
                        ProductId = product.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = unitPrice,
                        LineTotal = lineTotal
                    });
                }

                int rewardPoints = (int)(finalAmount / 10000m);
                string orderCode = $"HD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}";

                var order = new Order
                {
                    OrderCode = orderCode,
                    CreatedDate = DateTime.Now,
                    CustomerId = customer.CustomerId,
                    CashierUsername = cashier,
                    TotalItems = totalItems,
                    FinalAmount = finalAmount,
                    RewardPoints = rewardPoints,
                    OrderDetails = orderDetails
                };

                _context.Orders.Add(order);
                if (rewardPoints > 0)
                {
                    customer.RewardPoints += rewardPoints;
                }

                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                return Ok(new
                {
                    success = true,
                    message = "Thanh toán hóa đơn Mộc Garden thành công!",
                    orderId = order.OrderId,
                    orderCode = order.OrderCode,
                    totalItems,
                    finalAmount,
                    rewardPointsAdded = rewardPoints,
                    customerName = customer.CustomerName
                });
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // GET /api/orders/quick-report?date=2026-12-01&allDates=false: Báo cáo doanh thu nhanh (Chỉ Admin)
        [HttpGet("quick-report")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetQuickReport([FromQuery] DateTime? date, [FromQuery] bool allDates = false)
        {
            var ordersQuery = _context.Orders
                .Include(o => o.Customer)
                .AsNoTracking()
                .AsQueryable();

            if (!allDates && date.HasValue)
            {
                DateTime start = date.Value.Date;
                DateTime end = start.AddDays(1);
                ordersQuery = ordersQuery.Where(o => o.CreatedDate >= start && o.CreatedDate < end);
            }

            var orders = await ordersQuery
                .OrderByDescending(o => o.CreatedDate)
                .ToListAsync();

            var orderIds = orders.Select(o => o.OrderId).ToList();

            string bestSeller = "Chưa có giao dịch";
            if (orderIds.Count > 0)
            {
                var topProduct = await _context.OrderDetails
                    .Include(od => od.Product)
                    .AsNoTracking()
                    .Where(od => orderIds.Contains(od.OrderId))
                    .GroupBy(od => new
                    {
                        od.ProductId,
                        ProductName = od.Product != null ? od.Product.ProductName : "Sản phẩm #" + od.ProductId
                    })
                    .Select(g => new
                    {
                        g.Key.ProductName,
                        TotalQty = g.Sum(x => x.Quantity)
                    })
                    .OrderByDescending(x => x.TotalQty)
                    .FirstOrDefaultAsync();

                if (topProduct != null)
                {
                    bestSeller = $"{topProduct.ProductName} ({topProduct.TotalQty} sản phẩm)";
                }
            }

            var orderRows = orders.Select(o => new
            {
                o.OrderId,
                o.OrderCode,
                CreatedDate = o.CreatedDate.ToString("dd/MM/yyyy HH:mm"),
                o.CashierUsername,
                CustomerName = o.Customer != null ? o.Customer.CustomerName : $"KH #{o.CustomerId}",
                o.TotalItems,
                o.FinalAmount,
                o.RewardPoints
            }).ToList();

            return Ok(new
            {
                totalOrders = orders.Count,
                totalRevenue = orders.Sum(o => o.FinalAmount),
                bestSeller,
                orders = orderRows
            });
        }
    }

    public class EfOrderCheckoutItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class EfOrderCheckoutRequestDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public string? CustomerPhone { get; set; }
        public List<EfOrderCheckoutItemDto> Items { get; set; } = new();
    }
}
