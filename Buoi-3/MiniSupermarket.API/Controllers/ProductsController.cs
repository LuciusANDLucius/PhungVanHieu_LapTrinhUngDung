using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // GET /api/products: Lấy toàn bộ sản phẩm
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _context.Products
                .AsNoTracking()
                .ToListAsync();
            return Ok(products);
        }

        // Bài tập 1 (Phụ lục): GET /api/products/with-category (Eager Loading .Include + .AsNoTracking + .Select)
        [HttpGet("with-category")]
        public async Task<IActionResult> GetWithCategory()
        {
            var result = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    IsLowStock = p.StockQuantity <= 20,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
                })
                .ToListAsync();

            return Ok(result);
        }

        // Bài tập 2 (Phụ lục): GET /api/products/low-stock (Cảnh báo hàng sắp hết: tồn kho <= 20)
        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStock()
        {
            var lowStock = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .Where(p => p.StockQuantity <= 20)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    IsLowStock = true,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
                })
                .ToListAsync();

            return Ok(lowStock);
        }

        // GET /api/products/{id}: Chi tiết 1 sản phẩm kèm tên nhóm hàng
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .Where(p => p.ProductId == id)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    IsLowStock = p.StockQuantity <= 20,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
                })
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm!" });
            }
            return Ok(product);
        }
    }
}
