class Parent
{
    public void Show() { Console.WriteLine("Parent Show"); }
}
class Child : Parent
{
    public new void Show() { Console.WriteLine("Child Show"); }
}

class Program
{
    static void Main()
    {
        Child c = new Child();
        c.Show();          // Child Show

        Parent p = c;
        p.Show();          // Parent Show (hidden, not overridden)
    }
}
