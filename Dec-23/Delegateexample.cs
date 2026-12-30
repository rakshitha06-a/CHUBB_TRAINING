
using System;

class Program
{
    // Declare delegate
    public delegate double DeliveryCharge(double distance);

    // Standard delivery calculation
    public static double StandardDelivery(double distance)
    {
        return distance * 10;
    }

    // Express delivery calculation
    public static double ExpressDelivery(double distance)
    {
        return distance * 20;
    }

    // Process delivery using delegate
    public static void ProcessDelivery(double distance, DeliveryCharge calculate)
    {
        double charge = calculate(distance);

        Console.WriteLine("Delivery charge: " + charge);
    }

    public static void Main(string[] args)
    {
        ProcessDelivery(15, StandardDelivery);

        ProcessDelivery(15, ExpressDelivery);
    }
}
