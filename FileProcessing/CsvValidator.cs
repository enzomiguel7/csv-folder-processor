using System.IO;
using Microsoft.VisualBasic.FileIO;
using System.Linq;
using System.Globalization;
using System.Collections.Generic;

class CsvValidator(FileInfo file)
{
    private readonly List<string> errors = new();
    public IReadOnlyList<string>  Errors => errors.AsReadOnly();

    public bool Validate()
    {
        if (!HasDataRows())
        {
            return false;
        }

        if (!IsHeaderValid())
        {
            return false;
        }

        AreIdsUnique();
        IsQuantityValid();
        IsPriceValid();

        return errors.Count == 0;
    }

    private bool HasDataRows()
    {
        bool hasRows = file.Exists && file.Length > 0 &&
            File.ReadLines(file.FullName)
                .Skip(1)
                .Any(line => !string.IsNullOrWhiteSpace(line));

        if (!hasRows)
            errors.Add("File is empty");

        return hasRows;
    }

    private bool IsHeaderValid()
    {
        using(TextFieldParser parser = new TextFieldParser(file.FullName))
        {
            parser.TextFieldType = FieldType.Delimited;
            parser.SetDelimiters(",");

            string[] expectedHeader = {"Id", "Name", "Quantity", "Price"};
            string[]? fileHeader = parser.ReadFields();

            bool isValid = fileHeader is not null && fileHeader.SequenceEqual(
                expectedHeader,
                StringComparer.OrdinalIgnoreCase
            );

            if (!isValid)
                errors.Add("Invalid Header: Contains missing, unexpected, or incorrectly named columns.");

            return isValid;
        }
    }

    //TODO
    private bool AreIdsUnique()
    {
        using (TextFieldParser parser = new TextFieldParser(file.FullName))
        {
            parser.TextFieldType = FieldType.Delimited;
            parser.SetDelimiters(",");

            parser.ReadFields(); // skips header

            while (!parser.EndOfData)
            {

            }

        }
    }

    private void IsQuantityValid()
    {
        using(TextFieldParser parser = new TextFieldParser(file.FullName))
        {
            parser.TextFieldType = FieldType.Delimited;
            parser.SetDelimiters(",");

            parser.ReadFields(); //skips header

            while (!parser.EndOfData)
            {
                long lineNumber = parser.LineNumber;
                string[]? fields = parser.ReadFields();
                if (fields is null || fields.Length < 3 || !decimal.TryParse(fields[2], NumberStyles.Number, CultureInfo.InvariantCulture,
                out decimal valor) || valor <= 0)
                {
                    errors.Add($"Invalid Quantity at line {lineNumber}: quantity must be a whole number greater than 0");
                }
            }
        }
    }

    private void IsPriceValid()
    {
        throw new NotImplementedException();
    }
}