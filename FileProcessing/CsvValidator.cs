using System.IO;
using Microsoft.VisualBasic.FileIO;
using System.Linq;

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
        return true;
    }

    private bool IsHeaderValid()
    {
        using(TextFieldParser parser = new TextFieldParser(file.FullName))
        {
            parser.TextFieldType = FieldType.Delimited;
            parser.SetDelimiters(",");

            string[] expectedHeader = {"Id", "Name", "Quantity", "Price"};
            string[] fileHeader = parser.ReadFields();

            return fileHeader.SequenceEqual(
                expectedHeader,
                StringComparer.OrdinalIgnoreCase
            );
        }
    }

    private bool AreIdsUnique()
    {
        return true;
    }
}