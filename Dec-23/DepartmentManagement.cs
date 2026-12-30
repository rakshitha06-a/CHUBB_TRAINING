
using System;
using System.Collections.Generic;

class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Designation { get; set; }
}

class Program
{
    static Dictionary<string, List<Employee>> departments =
        new Dictionary<string, List<Employee>>();

    static void Main(string[] args)
    {
        departments["IT"] = new List<Employee>
        {
            new Employee { Id = 101, Name = "Rahul", Designation = "Developer" },
            new Employee { Id = 102, Name = "Priya", Designation = "Tester" },
            new Employee { Id = 103, Name = "Arjun", Designation = "Analyst" }
        };

        departments["HR"] = new List<Employee>
        {
            new Employee { Id = 104, Name = "Sneha", Designation = "HR Executive" },
            new Employee { Id = 105, Name = "Kiran", Designation = "Manager" }
        };

        departments["Operations"] = new List<Employee>
        {
            new Employee { Id = 106, Name = "Amit", Designation = "Executive" },
            new Employee { Id = 107, Name = "Neha", Designation = "Coordinator" }
        };

        DisplayDepartments();

        AddDepartment("Finance");

        AddEmployee("IT", new Employee
        {
            Id = 108,
            Name = "Ravi",
            Designation = "Developer"
        });

        SearchEmployee(102);

        TransferEmployee(101, "IT", "HR");

        DisplayEmployeeCount();

        DisplayHighestEmployeeDepartment();

        DisplayTotalEmployees();
    }

    static void DisplayDepartments()
    {
        Console.WriteLine("\nDepartment Details:");

        foreach (var dept in departments)
        {
            Console.WriteLine("\nDepartment: " + dept.Key);

            foreach (Employee e in dept.Value)
            {
                Console.WriteLine(e.Id + " " + e.Name + " " + e.Designation);
            }
        }
    }

    static bool EmployeeExists(int id)
    {
        foreach (var dept in departments)
        {
            foreach (Employee e in dept.Value)
            {
                if (e.Id == id)
                {
                    return true;
                }
            }
        }

        return false;
    }

    static void AddDepartment(string name)
    {
        if (departments.ContainsKey(name))
        {
            Console.WriteLine("\nDepartment already exists.");
            return;
        }

        departments.Add(name, new List<Employee>());

        Console.WriteLine("\nDepartment added successfully.");
    }

    static void AddEmployee(string department, Employee employee)
    {
        if (!departments.ContainsKey(department))
        {
            Console.WriteLine("\nDepartment not found.");
            return;
        }

        if (EmployeeExists(employee.Id))
        {
            Console.WriteLine("\nEmployee ID already exists.");
            return;
        }

        departments[department].Add(employee);

        Console.WriteLine("\nEmployee added successfully.");
    }

    static void SearchEmployee(int id)
    {
        foreach (var dept in departments)
        {
            foreach (Employee e in dept.Value)
            {
                if (e.Id == id)
                {
                    Console.WriteLine("\nEmployee Found:");
                    Console.WriteLine(e.Name);
                    Console.WriteLine("Department: " + dept.Key);
                    Console.WriteLine("Designation: " + e.Designation);
                    return;
                }
            }
        }

        Console.WriteLine("\nEmployee not found.");
    }

    static void TransferEmployee(int id, string from, string to)
    {
        if (!departments.ContainsKey(from) ||
            !departments.ContainsKey(to))
        {
            Console.WriteLine("\nInvalid department.");
            return;
        }

        Employee found = null;

        foreach (Employee e in departments[from])
        {
            if (e.Id == id)
            {
                found = e;
                break;
            }
        }

        if (found == null)
        {
            Console.WriteLine("\nEmployee not found in source department.");
            return;
        }

        if (from == to)
        {
            Console.WriteLine("\nEmployee is already in this department.");
            return;
        }

        departments[from].Remove(found);
        departments[to].Add(found);

        Console.WriteLine("\nEmployee transferred successfully.");
    }

    static void DisplayEmployeeCount()
    {
        Console.WriteLine("\nDepartment-wise Employee Count:");

        foreach (var dept in departments)
        {
            Console.WriteLine(dept.Key + ": " + dept.Value.Count);
        }
    }

    static void DisplayHighestEmployeeDepartment()
    {
        if (departments.Count == 0)
        {
            Console.WriteLine("\nNo departments available.");
            return;
        }

        string highestDepartment = "";
        int highestCount = -1;

        foreach (var dept in departments)
        {
            if (dept.Value.Count > highestCount)
            {
                highestCount = dept.Value.Count;
                highestDepartment = dept.Key;
            }
        }

        Console.WriteLine("\nHighest Employee Department: " + highestDepartment);
        Console.WriteLine("Employee Count: " + highestCount);
    }

    static void DisplayTotalEmployees()
    {
        int total = 0;

        foreach (var dept in departments)
        {
            total = total + dept.Value.Count;
        }

        Console.WriteLine("\nTotal Employees: " + total);
    }
}
