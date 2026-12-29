abstract class Report
{
    public string Title { get; set; } = "";
    public abstract void Generate();
    public void DisplayTitle()
    {
        Console.WriteLine($"Report:{Title}");
    }
}
class PdfReport : Report
{
    public override void Generate()
    {
        Console.WriteLine("Generating PDF report");
    }
}
class ExcelReport : Report
{
    public override void Generate()
    {
        Console.WriteLine("Generating Excel Report");
    }
}

class CsvReport : Report
{
    public override void Generate()
    {
        Console.WriteLine("Generating CSV Report");
    }
}