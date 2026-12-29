
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<string> students = new List<string>()
        {
            "Rahul", "Priya", "Arjun", "Sneha", "Kiran"
        };

        // 1. Add two new students
        students.Add("Vikram");
        students.Add("Amit");

        // 2. Insert a student at index 2
        students.Insert(2, "Neha");

        // 3. Remove Arjun
        students.Remove("Arjun");

        // 4. Replace Priya with Anjali
        int index = students.IndexOf("Priya");
        if (index != -1)
        {
            students[index] = "Anjali";
        }

        // 5. Check whether Sneha exists
        Console.WriteLine("Sneha exists: " + students.Contains("Sneha"));

        // 6. Sort alphabetically
        students.Sort();

        // 7. Display all students
        Console.WriteLine("\nStudent Names:");

        foreach (string student in students)
        {
            Console.WriteLine(student);
        }

        // Display total count
        Console.WriteLine("Total Students: " + students.Count);
    }
}
