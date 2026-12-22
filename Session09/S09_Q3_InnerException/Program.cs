class Program
{
    static void ReadConfig()
    {
        try { File.ReadAllText("missing.txt"); }
        catch (FileNotFoundException ex)
        {
            throw new ApplicationException("Could not load config", ex);
        }
    }

    static void Main()
    {
        try { ReadConfig(); }
        catch (ApplicationException ex)
        {
            Console.WriteLine("Outer: " + ex.Message);
            Console.WriteLine("Inner: " + ex.InnerException.Message);
        }
    }
}
