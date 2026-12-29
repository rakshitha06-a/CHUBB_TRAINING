using System;

class Vehicle
{
    public string VehicleNumber { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }

    public Vehicle(string number, string brand, string model)
    {
        VehicleNumber = number;
        Brand = brand;
        Model = model;
    }

    public virtual void Start()
    {
        Console.WriteLine("Vehicle started.");
    }
}

// Derived class Car
class Car : Vehicle
{
    public int NumberOfDoors { get; set; }

    public Car(string number, string brand, string model, int doors)
        : base(number, brand, model)
    {
        NumberOfDoors = doors;
    }

    public override void Start()
    {
        Console.WriteLine("Car engine started.");
    }
}

// Derived class Bike
class Bike : Vehicle
{
    public int EngineCapacity { get; set; }

    public Bike(string number, string brand, string model, int capacity)
        : base(number, brand, model)
    {
        EngineCapacity = capacity;
    }

    public override void Start()
    {
        Console.WriteLine("Bike engine started.");
    }
}

// Derived class Bus
class Bus : Vehicle
{
    public int SeatingCapacity { get; set; }

    public Bus(string number, string brand, string model, int seats)
        : base(number, brand, model)
    {
        SeatingCapacity = seats;
    }

    public override void Start()
    {
        Console.WriteLine("Bus engine started.");
    }
}

class Program
{
    static void Main()
    {
        Vehicle[] vehicles =
        {
            new Car("TS09AB1234", "Toyota", "Innova", 4),
            new Bike("TS09CD5678", "Honda", "Shine", 125),
            new Bus("TS09EF9012", "Volvo", "Sleeper", 50)
        };

        foreach (Vehicle v in vehicles)
        {
            Console.WriteLine(v.VehicleNumber);
            Console.WriteLine(v.Brand);
            Console.WriteLine(v.Model);

            v.Start();

            Console.WriteLine();
        }
    }
}