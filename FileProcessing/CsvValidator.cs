using System.IO;

class CsvValidator(FileInfo file)
{
    public bool Validate()
    {
       if (!file.Exists || file.Length == 0)
            return false;
        
        var lines = File.ReadLines(file.FullName);

        return lines.Skip(1).Any(line => !string.IsNullOrWhiteSpace(line));
    }
}