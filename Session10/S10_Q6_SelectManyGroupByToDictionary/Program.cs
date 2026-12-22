class Program
{
    static void Main()
    {
        var tags = Data.Products.SelectMany(p => p.Tags).Distinct();
        Console.WriteLine("All tags: " + string.Join(", ", tags));
        
        var counts = Data.Products.GroupBy(p => p.Category)
                                  .ToDictionary(g => g.Key, g => g.Count());
        foreach (var item in counts) Console.WriteLine(item.Key + ": " + item.Value);
    }
}
