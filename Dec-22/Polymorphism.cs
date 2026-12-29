//Method Overloading
class Calculator
{
    public int Add(int a,int b)
    {
        return a + b;
    }
    public int Add(int a, int b,int c)
    {
        return a + b + c;
    }
    public double Add(double a, double b)
    {
        return a + b;
    }

}

//Overriding
class Employee
{
    public virtual void Work()
    {
        Console.WriteLine("Employee is working");
    }
    class Developer : Employee
    {
        public override void Work()
        {
            Console.WriteLine("Developer is writing code");
        }
    }
    class Manager : Employee
    {
        public override void Work()
        {
            Console.WriteLine("Manager is managing the team");
        }
    }
    class Tester : Employee
    {
        public override void Work()
        {
            Console.WriteLine("Manager is managing the team");
        }
    }
}