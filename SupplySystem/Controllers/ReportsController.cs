using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace SupplySystem.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly SupplySystemAPI.Data.SupplyDbContext _context;

        public ReportsController(SupplySystemAPI.Data.SupplyDbContext context)
        {
            _context = context;
        }

        // 1. Объемы заказов по товарам на текущий месяц
        [HttpGet("order-volumes")]
        public async Task<ActionResult> GetOrderVolumes()
        {
            var currentMonth = DateTime.Now.Date.AddDays(1 - DateTime.Now.Day);
            var nextMonth = currentMonth.AddMonths(1);

            var volumes = await _context.OrderItems
                .Include(oi => oi.Product)
                .Include(oi => oi.Order)
                .Where(oi => oi.Order.Month >= currentMonth && oi.Order.Month < nextMonth)
                .GroupBy(oi => oi.Product.Name)
                .Select(g => new
                {
                    Product = g.Key,
                    TotalOrdered = g.Sum(oi => oi.Quantity),
                    Unit = g.First().Product.Unit
                })
                .ToListAsync();

            return Ok(volumes);
        }

        // 3. Остатки товаров на складе
        [HttpGet("stock")]
        public async Task<ActionResult> GetStock()
        {
            var stock = await _context.Products
                .Select(p => new
                {
                    p.Name,
                    p.CurrentStock,
                    p.Unit,
                    Status = p.CurrentStock <= p.MinStock ? "Требуется пополнение" : "Норма"
                })
                .ToListAsync();

            return Ok(stock);
        }

        // 6. Товары для срочной допоставки
        [HttpGet("urgent-supply")]
        public async Task<ActionResult> GetUrgentSupply()
        {
            var currentMonth = DateTime.Now.Date.AddDays(1 - DateTime.Now.Day);
            var nextMonth = currentMonth.AddMonths(1);

            var urgentItems = await _context.OrderItems
                .Include(oi => oi.Product)
                .Include(oi => oi.Order)
                .Where(oi => oi.Order.Month >= currentMonth &&
                            oi.Order.Month < nextMonth &&
                            oi.Order.Status == "Подтвержден")
                .GroupBy(oi => new { oi.ProductId, oi.Product.Name, oi.Product.Unit })
                .Select(g => new
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.Name,
                    TotalOrdered = g.Sum(oi => oi.Quantity),
                    CurrentStock = g.First().Product.CurrentStock,
                    Deficit = g.Sum(oi => oi.Quantity) - g.First().Product.CurrentStock,
                    Unit = g.Key.Unit
                })
                .Where(x => x.Deficit > 0)
                .ToListAsync();

            return Ok(urgentItems);
        }

        // 10. Невостребованные товары
        [HttpGet("unpopular-products")]
        public async Task<ActionResult> GetUnpopularProducts()
        {
            var currentMonth = DateTime.Now.Date.AddDays(1 - DateTime.Now.Day);
            var nextMonth = currentMonth.AddMonths(1);

            var unpopular = await _context.Products
                .Where(p => !_context.OrderItems
                    .Any(oi => oi.ProductId == p.Id &&
                               oi.Order.Month >= currentMonth &&
                               oi.Order.Month < nextMonth))
                .Select(p => new { p.Name, p.CurrentStock, p.Unit })
                .ToListAsync();

            return Ok(unpopular);
        }
    }
}