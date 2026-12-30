using System;

class TemperatureSensor
{
    public int Temperature { get; set; }

    public event Action<int> TemperatureExceeded;

    public void UpdateTemperature(int temp)
    {
        Temperature = temp;

        Console.WriteLine("\nTemperature: " + Temperature);

        if (Temperature > 40)
        {
            TemperatureExceeded?.Invoke(Temperature);
        }
    }
}

class Program
{
    static void SendAlert(int temp)
    {
        Console.WriteLine("ALERT! Temperature exceeded 40°C: " + temp);
    }

    static void LogTemperature(int temp)
    {
        Console.WriteLine("Log: High temperature recorded: " + temp);
    }

    static void Main()
    {
        TemperatureSensor sensor = new TemperatureSensor();

        sensor.TemperatureExceeded += SendAlert;
        sensor.TemperatureExceeded += LogTemperature;

        sensor.UpdateTemperature(30);
        sensor.UpdateTemperature(38);
        sensor.UpdateTemperature(42);
        sensor.UpdateTemperature(45);

        Console.WriteLine("\nUnsubscribing SendAlert...");

        sensor.TemperatureExceeded -= SendAlert;

        sensor.UpdateTemperature(50);
    }
}