/*
//Employee.cs
using ConsoleApp1;

class Program
{
    public static void Main(string[] args)
    {
        //Employee.cs
        Employee emp1 = new Employee();
        emp1.Salary = 70000;
        Console.WriteLine(emp1.Salary);
        emp1.Salary = -20000;
        Console.WriteLine(emp1.Salary);

        //Encapsulation.cs
        Encapsulation library = new Encapsulation();
        Console.WriteLine(library.AvailableBooks);
        library.AddBooks(10);
        Console.WriteLine(library.AvailableBooks);
        library.BorrowBooks(20);
        Console.WriteLine(library.AvailableBooks);
        library.AddBooks(100);
        Console.WriteLine(library.AvailableBooks);

        //Inheritance.cs
        Developer dev = new Developer();
        dev.Id = 101;
        dev.Name = "Rahul";
        dev.Salary = 60000;
        dev.ProgrammingLanguage = "C#";
        dev.DisplayDetails();
        dev.WriteCode();
        Console.WriteLine();
        Manager mgr = new Manager();
        mgr.Id = 102;
        mgr.Name = "Priya";
        mgr.Salary = 90000;
        mgr.TeamSize = 10;
        mgr.DisplayDetails();
        mgr.ManageTeam();

        Developer1 dev1 = new Developer1("Raksh");
        Console.WriteLine(dev1.Name);

        //Polymorphism.cs
        //Overloading
        Calculator calc = new Calculator();
        Console.WriteLine(calc.Add(10, 20));
        Console.WriteLine(calc.Add(10, 20,30));
        Console.WriteLine(calc.Add(10.5, 20.5));

        //Overriding
        Employee emp1 = new Developer();
        Employee emp2 = new Manager();
        Employee emp3 = new Tester();
        emp1.Work();
        emp2.Work();
        emp3.Work();

        //Abstraction
        Report report1 = new PdfReport();
        report1.Title = "Employee Report";
        report1.DisplayTitle();
        report1.Generate();

        Report report2 = new ExcelReport();
        report2.Title = "Attendance Report";
        report2.DisplayTitle();
        report2.Generate();

        Report report3 = new CsvReport();
        report3.Title = "Inventory Report";
        report3.DisplayTitle();
        report3.Generate();


    }
}
*/

//INTERFACES
interface INotification
{
    void Send(string message);
}
class EmailNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine($"Email sent:{message}");
    }
}
class SmsNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine($"SMS sent:{message}");
    }
}
class WhatsappNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine($"Whatsapp sent:{message}");
    }
}

class Program
{
    public static void Main(string[] args)
    {
        INotification notification;

        notification = new EmailNotification();
        notification.Send("Welcome to the application");

        notification = new SmsNotification();
        notification.Send("Welcome to the application");

        notification = new WhatsappNotification();
        notification.Send("Welcome to the application");
    }
}