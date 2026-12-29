using System;

class Inventory
{
    public int ItemId { get; set; }
    public string ItemName { get; set; }

    private int availableQuantity;

    public int AvailableQuantity
    {
        get { return availableQuantity; }
    }

    public Inventory(int id, string name, int quantity)
    {
        ItemId = id;
        ItemName = name;
        availableQuantity = quantity >= 0 ? quantity : 0;
    }

    public void AddStock(int quantity)
    {
        if (quantity > 0)
        {
            availableQuantity += quantity;
            Console.WriteLine("Stock added successfully.");
        }
        else
        {
            Console.WriteLine("Invalid quantity!");
        }
    }

    public void RemoveStock(int quantity)
    {
        if (quantity <= 0)
        {
            Console.WriteLine("Quantity must be positive.");
        }
        else if (quantity > availableQuantity)
        {
            Console.WriteLine("Insufficient stock!");
        }
        else
        {
            availableQuantity -= quantity;
            Console.WriteLine("Stock removed successfully.");
        }
    }

    public void DisplayStock()
    {
        Console.WriteLine("Item ID: " + ItemId);
        Console.WriteLine("Item Name: " + ItemName);
        Console.WriteLine("Available Quantity: " + AvailableQuantity);
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        Inventory item = new Inventory(101, "Laptop", 50);

        item.DisplayStock();

        // Valid operations
        item.AddStock(20);
        item.RemoveStock(10);

        // Invalid operations
        item.AddStock(-5);
        item.RemoveStock(100);
        item.RemoveStock(0);

        item.DisplayStock();
    }
}