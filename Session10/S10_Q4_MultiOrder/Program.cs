class Program
{
    static void Main()
    {
        var result = Data.Products.OrderBy(p => p.Category).ThenByDescending(p => p.Price);
        foreach (var p in result) Console.WriteLine($"{p.Category} {p.Name} {p.Price}");
    }
}
