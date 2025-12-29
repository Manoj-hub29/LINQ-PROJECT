using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public int Marks { get; set; }
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>()
        {
            new Student { Id = 1, Name = "Ali", Age = 18, Marks = 85 },
            new Student { Id = 2, Name = "Sara", Age = 19, Marks = 72 },
            new Student { Id = 3, Name = "John", Age = 18, Marks = 90 },
            new Student { Id = 4, Name = "Ayesha", Age = 20, Marks = 60 }
        };

        var topStudents = students.Where(s => s.Marks > 75);

        foreach (var s in topStudents)
        {
            Console.WriteLine(s.Name);
        }
    }
}
