using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; }
    public int CourseId { get; set; }
}

class Course
{
    public int CourseId { get; set; }
    public string CourseName { get; set; }
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>()
        {
            new Student { StudentId=101, Name="Rahul", CourseId=1 },
            new Student { StudentId=102, Name="Priya", CourseId=2 },
            new Student { StudentId=103, Name="Amit", CourseId=1 },
            new Student { StudentId=104, Name="Sneha", CourseId=3 },
            new Student { StudentId=105, Name="Kiran", CourseId=5 }
        };

        List<Course> courses = new List<Course>()
        {
            new Course { CourseId=1, CourseName="C#" },
            new Course { CourseId=2, CourseName="Angular" },
            new Course { CourseId=3, CourseName="SQL" },
            new Course { CourseId=4, CourseName="Python" }
        };

        // 1. Inner Join

        Console.WriteLine("Inner Join:");

        var innerJoin = from s in students
                        join c in courses
                        on s.CourseId equals c.CourseId
                        select new { s.Name, c.CourseName };

        foreach (var item in innerJoin)
            Console.WriteLine(item.Name + " - " + item.CourseName);

        // 2. Left Join

        Console.WriteLine("\nLeft Join:");

        var leftJoin = from s in students
                       join c in courses
                       on s.CourseId equals c.CourseId
                       into studentCourses
                       from c in studentCourses.DefaultIfEmpty()
                       select new
                       {
                           s.Name,
                           CourseName = c == null
                           ? "Not Assigned"
                           : c.CourseName
                       };

        foreach (var item in leftJoin)
            Console.WriteLine(item.Name + " - " + item.CourseName);

        // 3. Display students without matching courses

        Console.WriteLine("\nStudents without courses:");

        foreach (var item in leftJoin.Where(x => x.CourseName == "Not Assigned"))
            Console.WriteLine(item.Name);

        // 4. Group by CourseId

        Console.WriteLine("\nGroup by CourseId:");

        var grouped = students.GroupBy(s => s.CourseId);

        foreach (var group in grouped)
        {
            Console.WriteLine("Course ID: " + group.Key +
                              " Count: " + group.Count());
        }
    }
}