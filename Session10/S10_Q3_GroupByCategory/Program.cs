class Program
{
    static void Main()
    {
        foreach (var group in Data.Products.GroupBy(p => p.Category))
        {
            Console.WriteLine(group.Key);
            foreach (var p in group) Console.WriteLine("  " + p.Name);
        }
    }
}
