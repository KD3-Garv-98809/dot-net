[AttributeUsage(AttributeTargets.Class)]
class TableAttribute : Attribute
{
    public string Name;
    public TableAttribute(string name) { Name = name; }
}
[AttributeUsage(AttributeTargets.Property)]
class ColumnAttribute : Attribute
{
    public string Name;
    public bool IsKey;
    public ColumnAttribute(string name) { Name = name; }
}

[Table("Students")]
class Student
{
    [Column("student_id", IsKey = true)] public int Id { get; set; }
    [Column("full_name")] public string Name { get; set; }
    [Column("age")] public int Age { get; set; }
}

class Program
{
    static void Main()
    {
        Type type = typeof(Student);
        string table = ((TableAttribute)Attribute.GetCustomAttribute(type, typeof(TableAttribute))).Name;

        var columns = new List<string>();
        string key = "";
        foreach (var prop in type.GetProperties())
        {
            var col = (ColumnAttribute)Attribute.GetCustomAttribute(prop, typeof(ColumnAttribute));
            if (col == null) continue;
            columns.Add(col.Name);
            if (col.IsKey) key = col.Name;
        }
        var others = columns.Where(c => c != key).ToList();

        // @name are parameters: values are never joined into the SQL text
        Console.WriteLine($"SELECT {string.Join(", ", columns)} FROM {table};");
        Console.WriteLine($"INSERT INTO {table} ({string.Join(", ", columns)}) VALUES ({string.Join(", ", columns.Select(c => "@" + c))});");
        Console.WriteLine($"UPDATE {table} SET {string.Join(", ", others.Select(c => c + " = @" + c))} WHERE {key} = @{key};");
        Console.WriteLine($"DELETE FROM {table} WHERE {key} = @{key};");
    }
}
