//Breaking OCP Principle
/*
class ReportService
{
    public void Generate(string reportType)
    {
        if (reportType == "PDF")
        {
            Console.WriteLine("Generating PDF Report");
        }
        else if(reportType == "Excel")
        {
            Console.WriteLine("Generating Excel report");
        }
        else if (reportType == "CSV")
        {
            Console.WriteLine("Generating CSV report");
        }
    }
}
*/

interface IReport
{
    void Generate();
}
class PdfReport : IReport
{
    public void Generate()
    {
        Console.WriteLine("Generatting PDF report");
    }
}
class ExcelReport : IReport
{
    public void Generate()
    {
        Console.WriteLine("Generatting Excel report");
    }
}
class CsvReport : IReport
{
    public void Generate()
    {
        Console.WriteLine("Generatting CSV report");
    }
}