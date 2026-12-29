using System;

class Patient
{
    public int PatientId { get; set; }
    public string Name { get; set; }

    private int age;

    public int Age
    {
        get { return age; }
        set
        {
            if (value >= 0 && value <= 120)
            {
                age = value;
            }
            else
            {
                Console.WriteLine("Invalid Age!");
            }
        }
    }

    public int NumberOfDays { get; set; }
    public double ChargePerDay { get; set; }

    // Parameterless constructor
    public Patient()
    {
        PatientId = 0;
        Name = "";
        Age = 0;
        NumberOfDays = 0;
        ChargePerDay = 0;
    }

    // Parameterized constructor
    public Patient(int id, string name, int age, int days, double charge)
    {
        PatientId = id;
        Name = name;
        Age = age;
        NumberOfDays = days;
        ChargePerDay = charge;
    }

    public double CalculateBill()
    {
        return NumberOfDays * ChargePerDay;
    }

    public void DisplayDetails()
    {
        Console.WriteLine("Patient ID: " + PatientId);
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Number of Days: " + NumberOfDays);
        Console.WriteLine("Charge Per Day: " + ChargePerDay);
        Console.WriteLine("Total Bill: " + CalculateBill());
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        Patient p1 = new Patient(101, "Rahul", 25, 5, 2000);
        Patient p2 = new Patient(102, "Priya", 30, 3, 1500);
        Patient p3 = new Patient(103, "Arjun", 45, 7, 2500);

        p1.DisplayDetails();
        p2.DisplayDetails();
        p3.DisplayDetails();
    }
}