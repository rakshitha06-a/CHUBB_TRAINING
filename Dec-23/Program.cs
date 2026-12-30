
using System;
using System.Collections.Generic;

class Program
{
    public static void Main(string[] args)
    {
        // Create HashSet
        HashSet<int> numbers = new HashSet<int>()
        {
            10, 20, 30, 40, 50
        };

        // 1. Add elements
        numbers.Add(60);

        // 2. Add duplicate - returns false
        Console.WriteLine(numbers.Add(20));

        // 3. Remove
        numbers.Remove(30);

        // 4. Search
        Console.WriteLine(numbers.Contains(40));

        // 5. Count
        Console.WriteLine(numbers.Count);

        // 6. Display all elements
        foreach (int n in numbers)
        {
            Console.WriteLine(n);
        }

        // 7. Union
        HashSet<int> other = new HashSet<int>()
        {
            40, 50, 60, 70
        };

        numbers.UnionWith(other);

        Console.WriteLine("Union: " + string.Join(", ", numbers));

        // 8. Intersection
        HashSet<int> intersection = new HashSet<int>(numbers);
        intersection.IntersectWith(other);

        Console.WriteLine("Intersection: " + string.Join(", ", intersection));

        // 9. Difference
        HashSet<int> difference = new HashSet<int>(numbers);
        difference.ExceptWith(other);

        Console.WriteLine("Difference: " + string.Join(", ", difference));

        // 10. Check subset
        Console.WriteLine(numbers.IsSubsetOf(other));

        // 11. Check superset
        Console.WriteLine(numbers.IsSupersetOf(other));

        // 12. Clear
        numbers.Clear();

        Console.WriteLine("Count after Clear: " + numbers.Count);
    }
}
