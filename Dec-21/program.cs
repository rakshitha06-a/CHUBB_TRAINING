using ConsoleApp1;
/*public class Program
{
    public static void Main()
    {

        employee emp=new employee();
        emp.ID = 6667;
        emp.Name = "Raksh";
        emp.Department = "IT";
        emp.Salary = 70000;

        emp.DisplayDetails();
    }
}*/


/*public class Program
{
    public static void Main()
    {
        Calculator calc = new Calculator();

        Console.WriteLine("Addition: " + calc.Add(20, 10));
        Console.WriteLine("Subtraction: " + calc.Sub(20, 10));
        Console.WriteLine("Multiplication: " + calc.Mul(20, 10));
        Console.WriteLine("Division: " + calc.Div(20, 10));
    }
}*/


/*
public class Program
{
    public static void Main()
    {
        Student s1 = new Student();
        s1.StudentId = 101;
        s1.Name = "Raksh";
        s1.Marks1 = 80;
        s1.Marks2 = 90;
        s1.Marks3 = 85;

        Student s2 = new Student();
        s2.StudentId = 102;
        s2.Name = "Ravi";
        s2.Marks1 = 75;
        s2.Marks2 = 80;
        s2.Marks3 = 90;

        s1.DisplayDetails();
        Console.WriteLine();

        s2.DisplayDetails();
    }
}*/

/*
public class Program
{
    public static void Main()
    {
        Rectangle r1 = new Rectangle();
        r1.Length = 10;
        r1.Width = 5;

        Rectangle r2 = new Rectangle();
        r2.Length = 20;
        r2.Width = 8;

        r1.DisplayDetails();
        Console.WriteLine();

        r2.DisplayDetails();
    }
}
*/

/*
public class Program
{
    public static void Main()
    {
        Vechicle v1 = new Vechicle();
        v1.RegistrationNumber="TS09AB1234";
        v1.Brand="Hyundai";
        v1.Model="Creta";
        v1.Speed=40;

        Vechicle v2=new Vechicle();
        v2.RegistrationNumber="TS10CD5678";
        v2.Brand="Tata";
        v2.Model="Nexon";
        v2.Speed = 60;

        v1.Accelerate(20);
        v1.Brake(10);

        v2.Accelerate(30);
        v2.Brake(15);

        v1.DisplayDetails();
        Console.WriteLine();

        v2.DisplayDetails();
    }
}*/


/*
public class Program
{
    public static void Main()
    {
        Library b1 = new Library();
        b1.BookId = 101;
        b1.Title = "Java Programming";
        b1.Author = "James";
        b1.IsAvailable = true;

        Library b2 = new Library();
        b2.BookId = 102;
        b2.Title = "Python Basics";
        b2.Author = "John";
        b2.IsAvailable = true;

        Library b3 = new Library();
        b3.BookId = 103;
        b3.Title = "C# Programming";
        b3.Author = "Robert";
        b3.IsAvailable = true;

        b1.BorrowBook();
        b2.BorrowBook();
        b1.ReturnBook();
        b3.BorrowBook();

        Console.WriteLine("\nBook Details:");

        b1.DisplayDetails();
        Console.WriteLine();

        b2.DisplayDetails();
        Console.WriteLine();

        b3.DisplayDetails();
    }
}*/

public class Program
{
    public static void Main()
    {
        HotelRoom h1 = new HotelRoom();
        h1.RoomNumber = 101;
        h1.RoomType = "Deluxe";
        h1.PricePerNight = 2000;
        h1.IsOccupied = false;

        HotelRoom h2 = new HotelRoom();
        h2.RoomNumber = 102;
        h2.RoomType = "Luxury";
        h2.PricePerNight = 3500;
        h2.IsOccupied = false;

        h1.CheckIn();
        Console.WriteLine("Bill: " + h1.CalculateBill(3));

        h2.CheckIn();
        Console.WriteLine("Bill: " + h2.CalculateBill(2));

        Console.WriteLine("\nRoom 1 Details:");
        h1.DisplayDetails();

        Console.WriteLine("\nRoom 2 Details:");
        h2.DisplayDetails();

        h1.CheckOut();
        h2.CheckOut();
    }
}