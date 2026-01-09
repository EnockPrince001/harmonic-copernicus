using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Models;

namespace OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderDbContext _context;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(OrderDbContext context, ILogger<OrdersController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: api/orders
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
    {
        _logger.LogInformation("Getting all orders from OrderService");
        
        Response.Headers["X-Service-Name"] = "OrderService";
        Response.Headers["X-Service-Port"] = "5011";
        
        return await _context.Orders.Include(o => o.Items).ToListAsync();
    }

    // GET: api/orders/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> GetOrder(int id)
    {
        _logger.LogInformation("Getting order {Id} from OrderService", id);
        
        Response.Headers["X-Service-Name"] = "OrderService";
        Response.Headers["X-Service-Port"] = "5011";
        
        var order = await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
        {
            return NotFound(new { message = $"Order with ID {id} not found" });
        }

        return order;
    }

    // POST: api/orders
    [HttpPost]
    public async Task<ActionResult<Order>> CreateOrder(Order order)
    {
        _logger.LogInformation("Creating new order for customer: {CustomerName}", order.CustomerName);
        
        Response.Headers["X-Service-Name"] = "OrderService";
        Response.Headers["X-Service-Port"] = "5011";
        
        order.CreatedAt = DateTime.UtcNow;
        order.Status = "Pending";
        order.TotalAmount = order.Items.Sum(i => i.Quantity * i.UnitPrice);
        
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
    }

    // PUT: api/orders/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOrder(int id, Order order)
    {
        _logger.LogInformation("Updating order {Id}", id);
        
        Response.Headers["X-Service-Name"] = "OrderService";
        Response.Headers["X-Service-Port"] = "5011";
        
        if (id != order.Id)
        {
            return BadRequest(new { message = "ID mismatch" });
        }

        var existingOrder = await _context.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        if (existingOrder == null)
        {
            return NotFound(new { message = $"Order with ID {id} not found" });
        }

        existingOrder.CustomerName = order.CustomerName;
        existingOrder.CustomerEmail = order.CustomerEmail;
        existingOrder.Status = order.Status;
        existingOrder.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(existingOrder);
    }

    // PATCH: api/orders/5/status
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateStatusRequest request)
    {
        _logger.LogInformation("Updating status for order {Id} to {Status}", id, request.Status);
        
        Response.Headers["X-Service-Name"] = "OrderService";
        Response.Headers["X-Service-Port"] = "5011";

        var order = await _context.Orders.FindAsync(id);
        if (order == null)
        {
            return NotFound(new { message = $"Order with ID {id} not found" });
        }

        order.Status = request.Status;
        order.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Ok(order);
    }

    // DELETE: api/orders/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        _logger.LogInformation("Deleting order {Id}", id);
        
        Response.Headers["X-Service-Name"] = "OrderService";
        Response.Headers["X-Service-Port"] = "5011";
        
        var order = await _context.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        if (order == null)
        {
            return NotFound(new { message = $"Order with ID {id} not found" });
        }

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // GET: api/orders/health
    [HttpGet("health")]
    public IActionResult Health()
    {
        Response.Headers["X-Service-Name"] = "OrderService";
        Response.Headers["X-Service-Port"] = "5011";
        
        return Ok(new { 
            service = "OrderService", 
            status = "healthy", 
            timestamp = DateTime.UtcNow,
            port = 5011
        });
    }
}

public record UpdateStatusRequest(string Status);
