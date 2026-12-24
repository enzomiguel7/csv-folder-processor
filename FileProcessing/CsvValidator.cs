using System.IO;

class CsvValidator(FileInfo file)
{
    private IEnumerable<string> lines = File.ReadLines(file.FullName);
    private readonly List<string> errors = new();
    public IReadOnlyList<string>  Errors => errors.AsReadOnly();
    
    public bool Validate()
    {
        CheckForErrors();

        return errors.Count == 0;
    }

    private void CheckForErrors()
    {
       if (!HasDataRows())
            errors.Add("File is empty");

       if (!AreValuesValid())
            errors.Add("Invalid values: Quantity must be a whole number and Price must be a positive decimal"); 
       
       if(!IsHeaderValid())
            errors.Add("Invalid Header: Contains missing, unexpected, or incorrectly named columns.");
       
       if(!AreIdsUnique())
           errors.Add("Duplicate IDs: Every row must contain a unique id");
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
        bool result = Random.Shared.Next(2) == 0;
        return result;
    }

    private bool IsHeaderValid()
    {
        bool result = Random.Shared.Next(2) == 0;
        return result;
    }

    private bool AreIdsUnique()
    {
        bool result = Random.Shared.Next(2) == 0;
        return result;
    }
}