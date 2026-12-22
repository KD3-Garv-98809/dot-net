class Student
{
    public string Name;
    public Student(string name) { Name = name; }
    public void Show() { Console.WriteLine("Student: " + Name); }
}

class Program
{
    static void Main()
    {
        Student s = new Student("Asha");   // object creation -> newobj
        s.Show();                          // method call -> callvirt

        try                                // .try
        {
            throw new Exception("Test");   // newobj + throw
        }
        catch (Exception ex)               // catch
        {
            Console.WriteLine(ex.Message); // callvirt + call
        }
        finally                            // finally ... endfinally
        {
            Console.WriteLine("Done");
        }
    }
}
