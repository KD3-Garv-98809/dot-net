delegate void NewsHandler(string news);

class Channel
{
    public event NewsHandler NewsPublished;
    public void Publish(string news) { NewsPublished?.Invoke(news); }
}

class Program
{
    static void Amit(string news) { Console.WriteLine("Amit got: " + news); }
    static void Neha(string news) { Console.WriteLine("Neha got: " + news); }

    static void Main()
    {
        var channel = new Channel();
        channel.NewsPublished += Amit;    // subscribe
        channel.NewsPublished += Neha;
        channel.Publish("Video 1");
        channel.NewsPublished -= Amit;    // unsubscribe
        channel.Publish("Video 2");
    }
}
