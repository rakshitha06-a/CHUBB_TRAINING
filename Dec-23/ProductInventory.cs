using System;
using System.Collections.Generic;
using System.Linq;

class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }
}

class Program
{
    static void Main()
    {
        List<Product> products = new List<Product>()
        {
            new Product { Id=101, Name="Laptop", Category="Electronics", Price=55000, Quantity=10 },
            new Product { Id=102, Name="Mouse", Category="Accessories", Price=800, Quantity=20 },
            new Product { Id=103, Name="Keyboard", Category="Accessories", Price=1500, Quantity=15 },
            new Product { Id=104, Name="Monitor", Category="Electronics", Price=12000, Quantity=5 },
            new Product { Id=105, Name="Webcam", Category="Accessories", Price=3000, Quantity=3 },
            new Product { Id=106, Name="Tablet", Category="Electronics", Price=25000, Quantity=8 }
        };

        Console.WriteLine("1. Products above 5000:");
        foreach (var p in products.Where(p => p.Price > 5000))
            Console.WriteLine(p.Name);

        Console.WriteLine("\n2. Product Names:");
        foreach (var name in products.Select(p => p.Name))
            Console.WriteLine(name);

        Console.WriteLine("\n3. Sort by Price Descending:");
        foreach (var p in products.OrderByDescending(p => p.Price))
            Console.WriteLine(p.Name + " " + p.Price);

        Console.WriteLine("\n4. Three Most Expensive:");
        foreach (var p in products.OrderByDescending(p => p.Price).Take(3))
            Console.WriteLine(p.Name);

        Console.WriteLine("\n5. Group by Category:");
        var groups = products.GroupBy(p => p.Category);

        foreach (var group in groups)
        {
            Console.WriteLine(group.Key);
            foreach (var p in group)
                Console.WriteLine(p.Name);
        }

        Console.WriteLine("\n6. Average Price:");
        Console.WriteLine(products.Average(p => p.Price));

        Console.WriteLine("\n7. Total Inventory Value:");
        Console.WriteLine(products.Sum(p => p.Price * p.Quantity));

        Console.WriteLine("\n8. Quantity Below 5:");
        foreach (var p in products.Where(p => p.Quantity < 5))
            Console.WriteLine(p.Name);
    }
}