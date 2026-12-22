interface IObserver { void Update(string news); }

class Subscriber : IObserver
{
    string name;
    public Subscriber(string name) { this.name = name; }
    public void Update(string news) { Console.WriteLine(name + " got: " + news); }
}

class Channel
{
    List<IObserver> observers = new List<IObserver>();
    public void Attach(IObserver o) { observers.Add(o); }
    public void Detach(IObserver o) { observers.Remove(o); }
    public void Notify(string news)
    {
        foreach (var o in observers) o.Update(news);
    }
}

class Program
{
    static void Main()
    {
        var channel = new Channel();
        var a = new Subscriber("Amit");
        var b = new Subscriber("Neha");
        channel.Attach(a);
        channel.Attach(b);
        channel.Notify("Video 1");
        channel.Detach(a);
        channel.Notify("Video 2");
    }
}
