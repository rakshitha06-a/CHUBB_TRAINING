using System;

delegate double DeliveryCharge(double distance);

class Program
{
    static double Standard(double distance)
    {
        return distance * 10;
    }

    static double Express(double distance)
    {
        return distance * 20;
    }

    static double Premium(double distance)
    {
        return distance * 30;
    }

    static double CalculateDelivery(double distance, DeliveryCharge charge)
    {
        return charge(distance);
    }

    static void Main()
    {
        double distance = 25;

        Console.WriteLine("Standard: " +
            CalculateDelivery(distance, Standard));

        Console.WriteLine("Express: " +
            CalculateDelivery(distance, Express));

        Console.WriteLine("Premium: " +
            CalculateDelivery(distance, Premium));

        Console.WriteLine("\nUsing Lambda Expressions:");

        Console.WriteLine("Standard: " +
            CalculateDelivery(distance, d => d * 10));

        Console.WriteLine("Express: " +
            CalculateDelivery(distance, d => d * 20));

        Console.WriteLine("Premium: " +
            CalculateDelivery(distance, d => d * 30));
    }
}