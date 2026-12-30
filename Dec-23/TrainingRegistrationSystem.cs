
using System;
using System.Collections.Generic;

class Program
{
    static Dictionary<string, HashSet<string>> courses =
        new Dictionary<string, HashSet<string>>();

    static void Main(string[] args)
    {
        courses["C#"] = new HashSet<string>
        {
            "Rahul", "Priya", "Amit"
        };

        courses["Angular"] = new HashSet<string>
        {
            "Priya", "Sneha", "Rahul"
        };

        courses["SQL"] = new HashSet<string>
        {
            "Amit", "Kiran", "Sneha"
        };

        DisplayCourses();

        RegisterParticipant("C#", "Kiran");

        RegisterParticipant("C#", "Rahul");

        RemoveParticipant("Angular", "Sneha");

        DisplayUniqueParticipants();

        DisplayCommonCSharpAngular();

        DisplayParticipantsAllCourses();

        DisplayCourseWiseCount();

        DisplayTotalUniqueParticipants();
    }

    static void DisplayCourses()
    {
        Console.WriteLine("\nCourse Details:");

        foreach (var course in courses)
        {
            Console.WriteLine("\nCourse: " + course.Key);

            foreach (string name in course.Value)
            {
                Console.WriteLine(name);
            }
        }
    }

    static void RegisterParticipant(string course, string name)
    {
        if (!courses.ContainsKey(course))
        {
            Console.WriteLine("\nCourse not found.");
            return;
        }

        bool added = courses[course].Add(name);

        if (added)
        {
            Console.WriteLine("\nParticipant registered successfully.");
        }
        else
        {
            Console.WriteLine("\nParticipant already registered.");
        }
    }

    static void RemoveParticipant(string course, string name)
    {
        if (!courses.ContainsKey(course))
        {
            Console.WriteLine("\nCourse not found.");
            return;
        }

        bool removed = courses[course].Remove(name);

        if (removed)
        {
            Console.WriteLine("\nParticipant removed successfully.");
        }
        else
        {
            Console.WriteLine("\nParticipant not found.");
        }
    }

    static void DisplayUniqueParticipants()
    {
        HashSet<string> unique = new HashSet<string>();

        foreach (var course in courses)
        {
            foreach (string name in course.Value)
            {
                unique.Add(name);
            }
        }

        Console.WriteLine("\nAll Unique Participants:");

        foreach (string name in unique)
        {
            Console.WriteLine(name);
        }
    }

    static void DisplayCommonCSharpAngular()
    {
        if (!courses.ContainsKey("C#") ||
            !courses.ContainsKey("Angular"))
        {
            Console.WriteLine("\nCourse not found.");
            return;
        }

        Console.WriteLine("\nParticipants attending both C# and Angular:");

        bool found = false;

        foreach (string name in courses["C#"])
        {
            if (courses["Angular"].Contains(name))
            {
                Console.WriteLine(name);
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("No common participants.");
        }
    }

    static void DisplayParticipantsAllCourses()
    {
        if (!courses.ContainsKey("C#") ||
            !courses.ContainsKey("Angular") ||
            !courses.ContainsKey("SQL"))
        {
            Console.WriteLine("\nRequired courses not found.");
            return;
        }

        Console.WriteLine("\nParticipants attending all three courses:");

        bool found = false;

        foreach (string name in courses["C#"])
        {
            if (courses["Angular"].Contains(name) &&
                courses["SQL"].Contains(name))
            {
                Console.WriteLine(name);
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("No common participants.");
        }
    }

    static void DisplayCourseWiseCount()
    {
        Console.WriteLine("\nCourse-wise Participant Count:");

        foreach (var course in courses)
        {
            Console.WriteLine(course.Key + ": " + course.Value.Count);
        }
    }

    static void DisplayTotalUniqueParticipants()
    {
        HashSet<string> unique = new HashSet<string>();

        foreach (var course in courses)
        {
            foreach (string name in course.Value)
            {
                unique.Add(name);
            }
        }

        Console.WriteLine("\nTotal Unique Participants: " + unique.Count);
    }
}
