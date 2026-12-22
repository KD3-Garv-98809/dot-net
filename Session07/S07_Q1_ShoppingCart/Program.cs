class Product
{
    public int Id;
    public string Name;
    public decimal Price;
}

class Program
{
    static void Main()
    {
        // Dictionary: find a product quickly by id
        var products = new Dictionary<int, Product>
        {
            { 1, new Product { Id = 1, Name = "Pen", Price = 10 } },
            { 2, new Product { Id = 2, Name = "Book", Price = 50 } }
        };
        // product id -> quantity
        var cart = new Dictionary<int, int>();

        while (true)
        {
            Console.WriteLine("\n1.Add  2.Remove  3.View  4.Exit");
            string choice = Console.ReadLine();
            if (choice == "4" || choice == null) break;

            if (choice == "1" || choice == "2")
            {
                foreach (var p in products.Values)
                    Console.WriteLine($"{p.Id}. {p.Name} Rs.{p.Price}");
                Console.Write("Product id: ");
                if (!int.TryParse(Console.ReadLine(), out int id) || !products.ContainsKey(id))
                {
                    Console.WriteLine("Invalid id");
                    continue;
                }
                if (choice == "1") cart[id] = cart.GetValueOrDefault(id) + 1;
                else cart.Remove(id);
            }
            else if (choice == "3")
            {
                decimal total = 0;
                foreach (var item in cart)
                {
                    Product p = products[item.Key];
                    Console.WriteLine($"{p.Name} x {item.Value}");
                    total += p.Price * item.Value;
                }
                Console.WriteLine("Total: Rs." + total);
            }
        }
    }
}
