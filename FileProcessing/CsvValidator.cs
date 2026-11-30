using System.IO;

class CsvValidator(FileInfo file)
{
    public bool isValid{get; private set;}
    public bool Validate()
    {
        if (file.Length > 100)
        {
           return isValid = false;
        }
        else
        {
            return isValid = true;
        }
    }
}