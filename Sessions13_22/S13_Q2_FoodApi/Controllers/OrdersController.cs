using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly FoodDb db;
    public OrdersController(FoodDb db) { this.db = db; }

    [HttpGet]
    public async Task<List<Order>> GetAll() => await db.Orders.Include(o => o.FoodItem).ToListAsync();

    [HttpPost]
    public async Task<ActionResult<Order>> Create(Order order)
    {
        var item = await db.FoodItems.FindAsync(order.FoodItemId);
        if (item == null || order.Quantity <= 0 || order.CustomerName == "")
            return BadRequest("Invalid order");
        order.FoodItem = item;
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        return order;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await db.Orders.FindAsync(id);
        if (order == null) return NotFound();
        db.Orders.Remove(order);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
