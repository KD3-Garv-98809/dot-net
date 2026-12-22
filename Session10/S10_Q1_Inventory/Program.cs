class Program
{
    static void Main()
    {
        foreach (var p in Data.Products)
            Console.WriteLine($"{p.Name}, {p.Category}, Rs.{p.Price}, stock {p.Stock}");
        var low = Data.Products.Where(p => p.Stock < 6);
        Console.WriteLine("Low stock: " + string.Join(", ", low.Select(p => p.Name)));
    }
}
