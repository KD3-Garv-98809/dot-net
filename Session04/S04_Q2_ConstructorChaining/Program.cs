class Person
{
    public string Name;
    public Person(string name) { Name = name; }
}

class Employee : Person
{
    public int Salary;

    public Employee(string name) : this(name, 30000) { }   // this()

    public Employee(string name, int salary) : base(name)  // base()
    {
        Salary = salary;
    }
}

class Program
{
    static void Main()
    {
        Employee e = new Employee("Ravi");
        Console.WriteLine(e.Name + " " + e.Salary);
    }
}
