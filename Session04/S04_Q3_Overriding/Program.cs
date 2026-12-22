class Animal
{
    public virtual void Sound() { Console.WriteLine("Some sound"); }
}
class Dog : Animal
{
    public override void Sound() { Console.WriteLine("Bark"); }
}
class Cat : Animal
{
    public override void Sound() { Console.WriteLine("Meow"); }
}

class Program
{
    static void Main()
    {
        Animal[] animals = { new Animal(), new Dog(), new Cat() };
        foreach (Animal a in animals) a.Sound();
    }
}
