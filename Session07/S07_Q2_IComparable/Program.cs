class Student : IComparable<Student>
{
    public string Name;
    public int Marks;
    public int CompareTo(Student other) { return Marks.CompareTo(other.Marks); }
}

class Program
{
    static void SortAndPrint<T>(List<T> list, Func<T, string> text) where T : IComparable<T>
    {
        list.Sort();
        foreach (T item in list) Console.WriteLine(text(item));
    }

    static void Main()
    {
        var students = new List<Student>
        {
            new Student { Name = "Amit", Marks = 70 },
            new Student { Name = "Neha", Marks = 90 },
            new Student { Name = "Raj", Marks = 60 }
        };
        SortAndPrint(students, s => s.Name + " " + s.Marks);
    }
}
