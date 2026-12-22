class Counter
{
    static int total;

    static Counter()   // runs only once, before first use
    {
        Console.WriteLine("Static constructor");
        total = 0;
    }

    public Counter()   // runs for every object
    {
        total++;
        Console.WriteLine("Instance constructor, objects = " + total);
    }
}

class Program
{
    static void Main()
    {
        new Counter();
        new Counter();
    }
}
