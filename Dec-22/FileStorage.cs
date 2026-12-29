using System;

interface IFileStorage
{
    void Save(string fileName);

    void Delete(string fileName);
}

// Local File Storage
class LocalFileStorage : IFileStorage
{
    public void Save(string fileName)
    {
        Console.WriteLine(fileName + " saved in Local Storage.");
    }

    public void Delete(string fileName)
    {
        Console.WriteLine(fileName + " deleted from Local Storage.");
    }
}

// Azure File Storage
class AzureFileStorage : IFileStorage
{
    public void Save(string fileName)
    {
        Console.WriteLine(fileName + " saved in Azure Storage.");
    }

    public void Delete(string fileName)
    {
        Console.WriteLine(fileName + " deleted from Azure Storage.");
    }
}

// AWS File Storage
class AwsFileStorage : IFileStorage
{
    public void Save(string fileName)
    {
        Console.WriteLine(fileName + " saved in AWS Storage.");
    }

    public void Delete(string fileName)
    {
        Console.WriteLine(fileName + " deleted from AWS Storage.");
    }
}

// File Manager
class FileManager
{
    // Upload single file
    public void Upload(IFileStorage storage, string fileName)
    {
        storage.Save(fileName);
    }

    // Upload multiple files
    public void Upload(IFileStorage storage, string[] fileNames)
    {
        foreach (string file in fileNames)
        {
            storage.Save(file);
        }
    }
}

class Program
{
    static void Main()
    {
        FileManager manager = new FileManager();

        IFileStorage local = new LocalFileStorage();
        IFileStorage azure = new AzureFileStorage();
        IFileStorage aws = new AwsFileStorage();

        // Single file upload
        manager.Upload(local, "Document.pdf");

        // Multiple file upload
        string[] files = { "Image.jpg", "Report.docx", "Notes.txt" };

        manager.Upload(azure, files);

        // AWS upload
        manager.Upload(aws, "Backup.zip");

        // Delete file
        local.Delete("Document.pdf");
        azure.Delete("Image.jpg");
        aws.Delete("Backup.zip");
    }
}