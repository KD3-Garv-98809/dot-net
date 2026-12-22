class FileResource : IDisposable
{
    StreamWriter writer = new StreamWriter("data.txt");
    bool disposed;

    public void Write(string text)
    {
        if (disposed) throw new ObjectDisposedException(nameof(FileResource));
        writer.WriteLine(text);
    }

    public void Dispose()
    {
        if (disposed) return;
        writer.Dispose();
        disposed = true;
        Console.WriteLine("Resource disposed");
    }
}

class Program
{
    static void Main()
    {
        using (var resource = new FileResource())
        {
            resource.Write("Hello");
        }   // Dispose() is called here automatically

        Console.WriteLine(File.ReadAllText("data.txt"));
    }
}
