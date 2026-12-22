using System.Text.Json;

class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
}

class Program
{
    static void Main()
    {
        var student = new Student { Name = "Amit", Age = 21 };

        string json = JsonSerializer.Serialize(student);
        File.WriteAllText("student.json", json);
        Console.WriteLine(json);

        var copy = JsonSerializer.Deserialize<Student>(File.ReadAllText("student.json"));
        Console.WriteLine(copy.Name + " " + copy.Age);
    }
}
