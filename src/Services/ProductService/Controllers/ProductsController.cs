using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Models;

namespace ProductService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductDbContext _context;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(ProductDbContext context, ILogger<ProductsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: api/products
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        _logger.LogInformation("Getting all products from ProductService");
        
        // Add custom header to identify which service handled the request
        Response.Headers["X-Service-Name"] = "ProductService";
        Response.Headers["X-Service-Port"] = "5010";
        
        return await _context.Products.ToListAsync();
    }

    // GET: api/products/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetProduct(int id)
    {
        _logger.LogInformation("Getting product {Id} from ProductService", id);
        
        Response.Headers["X-Service-Name"] = "ProductService";
        Response.Headers["X-Service-Port"] = "5010";
        
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            return NotFound(new { message = $"Product with ID {id} not found" });
        }

        return product;
    }

    // POST: api/products
    [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct(Product product)
    {
        _logger.LogInformation("Creating new product: {Name}", product.Name);
        
        Response.Headers["X-Service-Name"] = "ProductService";
        Response.Headers["X-Service-Port"] = "5010";
        
        product.CreatedAt = DateTime.UtcNow;
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    }

    // PUT: api/products/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, Product product)
    {
        _logger.LogInformation("Updating product {Id}", id);
        
        Response.Headers["X-Service-Name"] = "ProductService";
        Response.Headers["X-Service-Port"] = "5010";
        
        if (id != product.Id)
        {
            return BadRequest(new { message = "ID mismatch" });
        }

        var existingProduct = await _context.Products.FindAsync(id);
        if (existingProduct == null)
        {
            return NotFound(new { message = $"Product with ID {id} not found" });
        }

        existingProduct.Name = product.Name;
        existingProduct.Description = product.Description;
        existingProduct.Price = product.Price;
        existingProduct.StockQuantity = product.StockQuantity;
        existingProduct.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(existingProduct);
    }

    // DELETE: api/products/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        _logger.LogInformation("Deleting product {Id}", id);
        
        Response.Headers["X-Service-Name"] = "ProductService";
        Response.Headers["X-Service-Port"] = "5010";
        
        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound(new { message = $"Product with ID {id} not found" });
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // GET: api/products/health
    [HttpGet("health")]
    public IActionResult Health()
    {
        Response.Headers["X-Service-Name"] = "ProductService";
        Response.Headers["X-Service-Port"] = "5010";
        
        return Ok(new { 
            service = "ProductService", 
            status = "healthy", 
            timestamp = DateTime.UtcNow,
            port = 5010
        });
    }
}
