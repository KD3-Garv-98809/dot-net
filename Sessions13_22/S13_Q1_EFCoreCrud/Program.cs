using Microsoft.EntityFrameworkCore;

using var db = new FoodDb();
db.Database.EnsureCreated();

// Create
var item = new FoodItem { Name = "Dosa", Price = 80 };
db.FoodItems.Add(item);
db.Orders.Add(new Order { CustomerName = "Amit", FoodItem = item, Quantity = 2 });
db.SaveChanges();

// Read
foreach (var o in db.Orders.Include(o => o.FoodItem))
    Console.WriteLine($"{o.CustomerName}: {o.FoodItem!.Name} x {o.Quantity}");

// Update
item.Price = 90;
db.SaveChanges();
Console.WriteLine("New price: " + item.Price);

// Delete (its orders are deleted too)
db.FoodItems.Remove(item);
db.SaveChanges();
Console.WriteLine("Items left: " + db.FoodItems.Count());
