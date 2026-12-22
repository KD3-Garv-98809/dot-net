class Program
{
    static void Main()
    {
        var list = new List<string> { "A", "B", "A" };
        Console.WriteLine("List: " + string.Join(",", list));

        var ages = new Dictionary<string, int> { { "Amit", 21 }, { "Neha", 22 } };
        Console.WriteLine("Dictionary: Amit is " + ages["Amit"]);

        var queue = new Queue<string>();
        queue.Enqueue("first");
        queue.Enqueue("second");
        Console.WriteLine("Queue (FIFO): " + queue.Dequeue());

        var stack = new Stack<string>();
        stack.Push("first");
        stack.Push("second");
        Console.WriteLine("Stack (LIFO): " + stack.Pop());

        var set = new HashSet<string>(list);   // removes duplicates
        Console.WriteLine("HashSet: " + string.Join(",", set));
    }
}
