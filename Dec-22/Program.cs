/*class Program
{
    public static void Main(string[] args)
    {
        Employee emp1= new Employee
        {
            Id = 101,
            Name = "Raksh"
        };
        Employee emp2= new Employee
        {
            Id = 101,
            Name = "Raksh"
        };
        Console.WriteLine(emp1 == emp2);
    }
}
*/

//Employee.cs
/*
class Program
{
    public static void Main(string[] args)
    {
        Employee emp1 = new Employee(101, "Raksh");
        Employee emp2 = new Employee(101, "Raksh");
        Console.WriteLine(emp1 == emp2);
    }
}


//Engine.cs
class Program
{
    public static void Main(string[] args)
    {
        Car car=new Car();
        car.StartCar();
        car.StopCar();
    }
}
*/

//OCP.cs
using ConsoleApp4;
class Program
{
    public static void Main(string[] args)
    {
        ReportService service = new ReportService();

        service.GenerateReport(new PdfReport());
        service.GenerateReport(new ExcelReport());
        service.GenerateReport(new CsvReport());
    }
}