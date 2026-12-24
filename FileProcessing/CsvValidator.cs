using System.IO;
using Microsoft.VisualBasic.FileIO;
using System.Linq;
using System.Globalization;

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

       if(!IsHeaderValid())
            errors.Add("Invalid Header: Contains missing, unexpected, or incorrectly named columns.");

       if (!IsQuantityValid())
            errors.Add("Invalid Quantity: Quantity must be greater than 0");
       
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

    private bool IsQuantityValid()
    {
        using(TextFieldParser parser = new TextFieldParser(file.FullName))
        {
            parser.TextFieldType = FieldType.Delimited;
            parser.SetDelimiters(",");
            parser.ReadFields();

            while (!parser.EndOfData)
            {
                string[] fields = parser.ReadFields();
                if (fields.Length < 3 || !decimal.TryParse(fields[2], NumberStyles.Number, CultureInfo.InvariantCulture,
                out decimal valor) || valor <= 0)
                {
                    return false;
                }
            }
            return true;
        }
    }

    private bool IsHeaderValid()
    {
        using(TextFieldParser parser = new TextFieldParser(file.FullName))
        {
            parser.TextFieldType = FieldType.Delimited;
            parser.SetDelimiters(",");

            string[] expectedHeader = {"Id", "Name", "Quantity", "Price"};
            string[] fileHeader = parser.ReadFields();

            return fileHeader is not null && fileHeader.SequenceEqual(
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