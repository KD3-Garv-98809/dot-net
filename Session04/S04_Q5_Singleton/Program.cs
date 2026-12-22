sealed class Logger
{
    private static Logger instance;
    private static readonly object key = new object();

    private Logger() { }

    public static Logger Instance
    {
        get
        {
            lock (key)
            {
                if (instance == null) instance = new Logger();
                return instance;
            }
        }
    }

    public void Log(string message) { Console.WriteLine("LOG: " + message); }
}

class Program
{
    static void Main()
    {
        Logger a = Logger.Instance;
        Logger b = Logger.Instance;
        a.Log("Hello");
        Console.WriteLine("Same object: " + (a == b));
    }
}
