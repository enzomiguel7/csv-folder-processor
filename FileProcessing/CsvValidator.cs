using System.IO;

class CsvValidator(FileInfo file)
{
    private IEnumerable<string> lines = File.ReadLines(file.FullName);
    public bool Validate()
    {
       if (!HasDataRows())
            return false;

       if (!IsHeaderValid())
            return false;

       if (!AreValuesValid())
           return false;

       if (!AreIdsUnique())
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
    private bool AreValuesValid()
    {
        throw new NotImplementedException();
    }

    private bool IsHeaderValid()
    {

        return true;
    }

    private bool AreIdsUnique()
    {
        throw new NotImplementedException();
    }
}