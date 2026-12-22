class FileLogger
{
    string path;
    public FileLogger(string path) { this.path = path; }

    public void Info(string message) { Write("INFO", message); }
    public void Error(string message) { Write("ERROR", message); }

    void Write(string level, string message)
    {
        File.AppendAllText(path, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}{Environment.NewLine}");
    }
}

class Program
{
    static void Main()
    {
        var log = new FileLogger("app.log");
        log.Info("Program started");
        log.Error("Sample error");
        Console.WriteLine(File.ReadAllText("app.log"));
    }
}
