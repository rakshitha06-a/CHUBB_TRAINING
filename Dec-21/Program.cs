using ConsoleApp1;
public class Program
{
    public static void Main()//entry point of the app
    {
        //Employee.cs
        Employee emp =new Employee();//app root

        emp.ID = 1;
        emp.Name = "Raksh";
        emp.Department = "AIML";
        emp.Salary = 70000;
        emp.DisplayDetails();

        //Calculator.cs
        Calculator calculator = new Calculator();
        calculator.a = 10;
        calculator.b = 20;
        calculator.DisplayDetails();

        //StudentMnaagement.cs
        StudentManagement s1 = new StudentManagement();
        s1.StudentId = 101;
        s1.Name = "Rahul";
        s1.Marks1 = 85;
        s1.Marks2 = 90;
        s1.Marks3 = 95;

        StudentManagement s2 = new StudentManagement();
        s2.StudentId = 102;
        s2.Name = "Priya";
        s2.Marks1 = 80;
        s2.Marks2 = 75;
        s2.Marks3 = 90;
        Console.WriteLine("Student 1 Details:");
        s1.DisplayDetails();
        Console.WriteLine("\nStudent 2 Details:");
        s2.DisplayDetails();

        //Rectangle.cs
        Rectangle r1 = new Rectangle();
        r1.Length = 10;
        r1.Width = 5;
        Rectangle r2 = new Rectangle();
        r2.Length = 8;
        r2.Width = 4;
        Console.WriteLine("Rectangle 1 Details:");
        r1.DisplayDetails();
        Console.WriteLine("\nRectangle 2 Details:");
        r2.DisplayDetails();

        //VechicleManagement.cs
        VechicleManagement v1 = new VechicleManagement();
        v1.RegistrationNumber = "TS09AB1234";
        v1.Brand = "Hyundai";
        v1.Model = "Creta";
        v1.Speed = 40;

        VechicleManagement v2 = new VechicleManagement();
        v2.RegistrationNumber = "TS10CD5678";
        v2.Brand = "Honda";
        v2.Model = "City";
        v2.Speed = 60;
        Console.WriteLine("Vehicle 1 Details:");
        v1.DisplayDetails();
        v1.Accelerate(30);
        v1.Brake(20);
        Console.WriteLine("\nVehicle 2 Details:");
        v2.DisplayDetails();
        v2.Accelerate(40);
        v2.Brake(120);

        Console.WriteLine("\nFinal Vehicle Details:");
        v1.DisplayDetails();
        v2.DisplayDetails();

        //LibararyManagement.cs
        LibraryManagement b1 = new LibraryManagement();
        b1.BookId = 101;
        b1.Title = "Wings of Fire";
        b1.Author = "APJ Abdul Kalam";
        b1.IsAvailable = true;

        LibraryManagement b2 = new LibraryManagement();
        b2.BookId = 102;
        b2.Title = "The Alchemist";
        b2.Author = "Paulo Coelho";
        b2.IsAvailable = true;

        LibraryManagement b3 = new LibraryManagement();
        b3.BookId = 103;
        b3.Title = "Harry Potter";
        b3.Author = "J.K. Rowling";
        b3.IsAvailable = true;

        Console.WriteLine("Initial Book Details:");
        b1.DisplayDetails();
        b2.DisplayDetails();
        b3.DisplayDetails();
        Console.WriteLine("\nBorrowing Books:");
        b1.BorrowBook();
        b2.BorrowBook();
        b1.BorrowBook();
        Console.WriteLine("\nReturning Book:");
        b1.ReturnBook();
        Console.WriteLine("\nFinal Book Details:");
        b1.DisplayDetails();
        b2.DisplayDetails();
        b3.DisplayDetails();

        //Hotel.cs
        Hotel h1 = new Hotel();
        h1.RoomNumber = 101;
        h1.RoomType = "Deluxe";
        h1.PricePerNight = 2000;
        h1.IsOccupied = false;

        Hotel h2 = new Hotel();
        h2.RoomNumber = 102;
        h2.RoomType = "Suite";
        h2.PricePerNight = 4000;
        h2.IsOccupied = false;

        Console.WriteLine("Room 1 Details:");
        h1.DisplayDetails();
        Console.WriteLine("\nRoom 2 Details:");
        h2.DisplayDetails();
        Console.WriteLine("\nCheck-In Operations:");
        h1.CheckIn();
        h2.CheckIn();
        Console.WriteLine("\nBill Calculation:");
        Console.WriteLine($"Room 101 Bill: {h1.CalculateBill(3)}");
        Console.WriteLine($"Room 102 Bill: {h2.CalculateBill(2)}");
        Console.WriteLine("\nCheck-Out Operations:");
        h1.CheckOut();
        h2.CheckOut();
        Console.WriteLine("\nFinal Room Details:");
        h1.DisplayDetails();
        h2.DisplayDetails();
    }

}
}

   
