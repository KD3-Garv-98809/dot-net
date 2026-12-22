using Microsoft.EntityFrameworkCore;

public class FoodDb : DbContext
{
    public FoodDb(DbContextOptions<FoodDb> options) : base(options) { }
    public DbSet<FoodItem> FoodItems => Set<FoodItem>();
    public DbSet<Order> Orders => Set<Order>();
}
