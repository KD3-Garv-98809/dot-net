abstract class Beverage
{
    public void Prepare()   // template method: fixed order of steps
    {
        BoilWater();
        AddMain();
        Pour();
    }
    void BoilWater() { Console.WriteLine("Boiling water"); }
    void Pour() { Console.WriteLine("Pouring into cup"); }
    protected abstract void AddMain();
}
class Tea : Beverage
{
    protected override void AddMain() { Console.WriteLine("Adding tea leaves"); }
}
class Coffee : Beverage
{
    protected override void AddMain() { Console.WriteLine("Adding coffee powder"); }
}

class Program
{
    static void Main()
    {
        new Tea().Prepare();
        new Coffee().Prepare();
    }
}
