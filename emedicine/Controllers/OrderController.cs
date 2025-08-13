
using emedicine.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmediciMart.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        #region Fields
        private readonly EmedicineContext _context;
        #endregion

        #region Constructor
        public OrdersController(EmedicineContext context)
        {
            _context = context;
        }
        #endregion

        #region Get All
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            return await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Medicine)
                .ToListAsync();
        }
        #endregion

        #region Get By Id
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Medicine)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            return order;
        }
        #endregion

        #region Post
        [HttpPost]
        public async Task<ActionResult<Order>> PostOrder(CreateOrderDto dto)
        {
            var order = new Order
            {
                UserId = dto.UserId,
                OrderNo = dto.OrderNo,
                OrderTotal = dto.OrderTotal,
                OrderStatus = dto.OrderStatus,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
        }
        #endregion


        #region Put
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrder(int id, UpdateOrderDto dto)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            order.OrderNo = dto.OrderNo;
            order.OrderTotal = dto.OrderTotal;
            order.OrderStatus = dto.OrderStatus;
            order.UpdatedAt = DateTime.UtcNow;

            _context.Orders.Update(order);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        #endregion


        #region Delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        #endregion
    }
}
