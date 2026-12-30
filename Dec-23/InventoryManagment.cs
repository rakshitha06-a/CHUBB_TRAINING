
using System;
using System.Collections.Generic;

class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }
}

class Program
{
    static List<Product> products = new List<Product>();

    static void Main(string[] args)
    {
        products.Add(new Product { Id = 101, Name = "Laptop", Price = 55000, Quantity = 10 });
        products.Add(new Product { Id = 102, Name = "Mouse", Price = 800, Quantity = 25 });
        products.Add(new Product { Id = 103, Name = "Keyboard", Price = 1500, Quantity = 15 });
        products.Add(new Product { Id = 104, Name = "Monitor", Price = 12000, Quantity = 3 });
        products.Add(new Product { Id = 105, Name = "Webcam", Price = 3000, Quantity = 2 });

        DisplayProducts();

        AddProduct(new Product { Id = 106, Name = "Printer", Price = 9000, Quantity = 5 });

        SearchProduct(102);

        UpdateQuantity(103, 20);

        RemoveProduct(105);

        DisplayLowStockProducts();

        CalculateInventoryValue();

        DisplayMostExpensiveProduct();
    }

    static void DisplayProducts()
    {
        Console.WriteLine("\nAll Products:");

        foreach (Product p in products)
        {
            Console.WriteLine(p.Id + " " + p.Name + " " + p.Price + " " + p.Quantity);
        }
    }

    static void AddProduct(Product p)
    {
        foreach (Product item in products)
        {
            if (item.Id == p.Id)
            {
                Console.WriteLine("\nProduct ID already exists!");
                return;
            }
        }

        products.Add(p);
        Console.WriteLine("\nProduct added successfully.");
    }

    static void SearchProduct(int id)
    {
        foreach (Product p in products)
        {
            if (p.Id == id)
            {
                Console.WriteLine("\nProduct Found: " + p.Name);
                return;
            }
        }

        Console.WriteLine("\nProduct not found.");
    }

    static void UpdateQuantity(int id, int quantity)
    {
        foreach (Product p in products)
        {
            if (p.Id == id)
            {
                p.Quantity = quantity;
                Console.WriteLine("\nQuantity updated successfully.");
                return;
            }
        }

        Console.WriteLine("\nProduct not found.");
    }

    static void RemoveProduct(int id)
    {
        foreach (Product p in products)
        {
            if (p.Id == id)
            {
                products.Remove(p);
                Console.WriteLine("\nProduct removed successfully.");
                return;
            }
        }

        Console.WriteLine("\nProduct not found.");
    }

    static void DisplayLowStockProducts()
    {
        Console.WriteLine("\nProducts with Quantity Below 5:");

        foreach (Product p in products)
        {
            if (p.Quantity < 5)
            {
                Console.WriteLine(p.Name + " - " + p.Quantity);
            }
        }
    }

    static void CalculateInventoryValue()
    {
        double total = 0;

        foreach (Product p in products)
        {
            total = total + (p.Price * p.Quantity);
        }

        Console.WriteLine("\nTotal Inventory Value: " + total);
    }

    static void DisplayMostExpensiveProduct()
    {
        if (products.Count == 0)
        {
            Console.WriteLine("\nNo products available.");
            return;
        }

        Product expensive = products[0];

        foreach (Product p in products)
        {
            if (p.Price > expensive.Price)
            {
                expensive = p;
            }
        }

        Console.WriteLine("\nMost Expensive Product: " + expensive.Name);
        Console.WriteLine("Price: " + expensive.Price);
    }
}
