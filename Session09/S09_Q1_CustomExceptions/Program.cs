class AppException : Exception
{
    public AppException(string message) : base(message) { }
}
class PaymentException : AppException
{
    public PaymentException(string message) : base(message) { }
}
class InventoryException : AppException
{
    public InventoryException(string message) : base(message) { }
}
class ValidationException : AppException
{
    public ValidationException(string message) : base(message) { }
}

class Program
{
    static void Order(int quantity, decimal money)
    {
        if (quantity <= 0) throw new ValidationException("Quantity must be positive");
        if (quantity > 5) throw new InventoryException("Not enough stock");
        if (money < quantity * 100) throw new PaymentException("Not enough money");
        Console.WriteLine("Order placed");
    }

    static void Try(int quantity, decimal money)
    {
        try { Order(quantity, money); }
        catch (AppException ex) { Console.WriteLine(ex.GetType().Name + ": " + ex.Message); }
    }

    static void Main()
    {
        Try(0, 500);
        Try(10, 5000);
        Try(3, 100);
        Try(2, 500);
    }
}
