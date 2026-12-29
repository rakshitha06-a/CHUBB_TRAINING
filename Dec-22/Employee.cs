class Employee
{
    private decimal salary;
    public decimal Salary
    {
        get
        {
            return salary;
        }
        set
        {
            if (value >= 0)
            {
                salary = value;
            }
            else
            {
                Console.WriteLine("Invalid salary");//Backened code //Angular UI -- Validation Salary should
            }
        }
    }
}




namespace ConsoleApp1
{
    class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public double Salary { get; set; }

        public void DisplayDetails()
        {
            Console.WriteLine("ID: " + Id);
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Salary: " + Salary);
        }
    }
}
