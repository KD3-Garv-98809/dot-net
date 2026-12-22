using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class FoodItemsController : ControllerBase
{
    private readonly FoodDb db;
    public FoodItemsController(FoodDb db) { this.db = db; }

    [HttpGet]
    public async Task<List<FoodItem>> GetAll() => await db.FoodItems.ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<FoodItem>> Get(int id)
    {
        var item = await db.FoodItems.FindAsync(id);
        if (item == null) return NotFound();
        return item;
    }

    [HttpPost]
    public async Task<ActionResult<FoodItem>> Create(FoodItem item)
    {
        if (item.Name == "" || item.Price <= 0) return BadRequest("Name and price are required");
        db.FoodItems.Add(item);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, FoodItem input)
    {
        var item = await db.FoodItems.FindAsync(id);
        if (item == null) return NotFound();
        if (input.Name == "" || input.Price <= 0) return BadRequest("Name and price are required");
        item.Name = input.Name;
        item.Price = input.Price;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.FoodItems.FindAsync(id);
        if (item == null) return NotFound();
        db.FoodItems.Remove(item);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
