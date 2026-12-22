class Program
{
    static void Main()
    {
        var result = Data.Products.Where(p => p.Price > 2000);
        foreach (var p in result) Console.WriteLine(p.Name + " " + p.Price);
    }
}
