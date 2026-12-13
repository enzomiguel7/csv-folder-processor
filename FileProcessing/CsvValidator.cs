using System.IO;

class CsvValidator(FileInfo file)
{
    public bool Validate()
    {
        //Checks if the file is not empty
        if (file.Length <= 0)
        {
            return false;
        }

        return true;
    }
}