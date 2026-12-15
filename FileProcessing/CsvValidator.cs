using System.IO;

class CsvValidator(FileInfo file)
{
    private IEnumerable<string> lines = File.ReadLines(file.FullName);
    public bool Validate()
    {
        if (!HasDataRows())
            return false;

       return true;
    }

    private bool HasDataRows()
    {
        if (!file.Exists || file.Length <= 0)
        {
           return false;
        }

        return lines.Skip(1).Any(line => !string.IsNullOrWhiteSpace(line));
    }

    private bool IsHeaderValid()
    {

        return true;
    }
}