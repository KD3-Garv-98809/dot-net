class Product
{
    public string Name;
    public string Category;
    public decimal Price;
    public int Stock;
    public string[] Tags;
}

static class Data
{
    public static List<Product> Products = new List<Product>
    {
        new Product { Name = "Laptop", Category = "Electronics", Price = 50000, Stock = 5, Tags = new[] { "work", "portable" } },
        new Product { Name = "Mouse", Category = "Electronics", Price = 500, Stock = 40, Tags = new[] { "work" } },
        new Product { Name = "Chair", Category = "Furniture", Price = 3000, Stock = 10, Tags = new[] { "home", "work" } },
        new Product { Name = "Table", Category = "Furniture", Price = 7000, Stock = 4, Tags = new[] { "home" } }
    };
}
