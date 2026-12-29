
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Dictionary<string, List<string>> departments =
            new Dictionary<string, List<string>>()
        {
            {"IT", new List<string>() {"Rahul", "Priya", "Arjun"}},
            {"HR", new List<string>() {"Sneha", "Kiran"}},
            {"Finance", new List<string>() {"Amit", "Neha"}}
        };

        // 1. Add a new employee to IT
        departments["IT"].Add("Vikram");

        // 2. Remove Kiran from HR
        departments["HR"].Remove("Kiran");

        // 3. Create Marketing department
        departments.Add("Marketing", new List<string>()
        {
            "Ravi", "Pooja"
        });

        // 4. Display only IT employees
        Console.WriteLine("IT Employees:");

        foreach (string employee in departments["IT"])
        {
            Console.WriteLine(employee);
        }

        // 5. Display each department and employee count
        Console.WriteLine("\nDepartment Employee Count:");

        foreach (KeyValuePair<string, List<string>> department in departments)
        {
            Console.WriteLine(department.Key + " : " + department.Value.Count);
        }

        // 6. Display all departments and employees
        Console.WriteLine("\nAll Department Details:");

        foreach (KeyValuePair<string, List<string>> department in departments)
        {
            Console.WriteLine("\n" + department.Key);

            foreach (string employee in department.Value)
            {
                Console.WriteLine(employee);
            }
        }
    }
}
