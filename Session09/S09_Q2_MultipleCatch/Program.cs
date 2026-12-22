class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Enter a number: ");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine("100 / n = " + 100 / n);
        }
        catch (FormatException) { Console.WriteLine("That is not a number"); }
        catch (DivideByZeroException) { Console.WriteLine("Cannot divide by zero"); }
        catch (Exception ex) { Console.WriteLine("Other error: " + ex.Message); }  // keep last
        finally { Console.WriteLine("Finished"); }
    }
}
