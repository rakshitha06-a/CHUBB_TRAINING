
using System;

class OrderService
{
    // Declare delegate
    public delegate void OrderHandler(string orderId);

    // Declare event
    public event OrderHandler? OrderPlaced;

    // Place order method
    public void PlaceOrder(string orderId)
    {
        Console.WriteLine("Order placed: " + orderId);

        OrderPlaced?.Invoke(orderId);
    }
}

class Program
{
    // Email notification method
    public static void SendEmail(string orderId)
    {
        Console.WriteLine("Email sent for: " + orderId);
    }

    // SMS notification method
    public static void SendSMS(string orderId)
    {
        Console.WriteLine("SMS sent for: " + orderId);
    }
    public static void NotifyWarehouse(string orderId)
    {
        Console.WriteLine("Warehouse Notified: " + orderId);
    }
    public static void Main(string[] args)
    {
        OrderService service = new OrderService();

        // Subscribe methods to event
        service.OrderPlaced += SendEmail;
        service.OrderPlaced += SendSMS;
        service.OrderPlaced += NotifyWarehouse;
        // Place order

        service.PlaceOrder("ORD101");
        service.OrderPlaced -= SendSMS;
        Console.WriteLine();
        service.PlaceOrder("ORD102");
    }
}
