using System.IO;

class CsvValidator(FileInfo file)
{
    public bool validate()
    {
        Console.WriteLine("=========================================================");
        Console.WriteLine($"File is {file.Name} and the size is: {file.Length}");
        Console.WriteLine("=========================================================");
       return true;
    }
}