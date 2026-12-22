class Program
{
    static void Main()
    {
        Console.WriteLine("Count: " + Data.Products.Count());
        Console.WriteLine("Total stock value: " + Data.Products.Sum(p => p.Price * p.Stock));
        Console.WriteLine("Average price: " + Data.Products.Average(p => p.Price));
        Console.WriteLine("Max price: " + Data.Products.Max(p => p.Price));
        Console.WriteLine("Min price: " + Data.Products.Min(p => p.Price));
    }
}
