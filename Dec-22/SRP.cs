//Breaking SRP Principle
/*
class SRP
{
    public void CalculateSalary()
    {
        Console.WriteLine("Calculating salary");
    }
    public void SaveToDatabase()
    {
        Console.WriteLine("Saving employee to database");
    }
    public void SendEmail()
    {
        Console.WriteLine("Sending Email");
    }



}
*/

class SalaryService
{
    public void CalculateSalary()
    {
        Console.WriteLine("Calculationg salary");
    }
}
class EmployeeRepository
{
    public void Save()
    {
        Console.WriteLine("Saving employee to database");
        //update,delete data
        //execute a stored procedure
        //execute a function
    }
}
class EmailService
{
    public void SendEmail()
    {
        Console.WriteLine("Sending Email");
    }
    //Draft email
    //get email approval
}