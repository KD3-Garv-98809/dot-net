class Student
{
    public string Name;
    public int Marks;
}
class NameComparer : IComparer<Student>
{
    public int Compare(Student a, Student b) { return string.Compare(a.Name, b.Name); }
}
class MarksComparer : IComparer<Student>
{
    public int Compare(Student a, Student b) { return a.Marks.CompareTo(b.Marks); }
}

class Program
{
    static void SortAndPrint(List<Student> list, IComparer<Student> comparer)
    {
        list.Sort(comparer);
        foreach (var s in list) Console.WriteLine(s.Name + " " + s.Marks);
        Console.WriteLine();
    }

    static void Main()
    {
        var students = new List<Student>
        {
            new Student { Name = "Raj", Marks = 60 },
            new Student { Name = "Amit", Marks = 70 },
            new Student { Name = "Neha", Marks = 90 }
        };
        SortAndPrint(students, new NameComparer());
        SortAndPrint(students, new MarksComparer());
    }
}
