using Microsoft.Extensions.Options;
using System.IO;
class MoveFile(FileInfo file, bool isValid, IOptions<WatchOptions> options, IReadOnlyList<string> errors)
{
    public void Move()
    {
        string ValidFolder = Path.Combine(options.Value.ValidFolder, file.Name);
        string InvalidFolder = Path.Combine(options.Value.InvalidFolder, file.Name);

        Console.WriteLine("=========================================================");

        if (isValid)
        {
           Console.WriteLine($"{file.Name} size is: {file.Length}");
           File.Move(file.FullName, ValidFolder); 
        }
        else
        {
            Console.WriteLine($"{file.Name} is invalid:");
            foreach(var error in errors)
            {
               Console.WriteLine($"{error}") ;
            }
            File.Move(file.FullName, InvalidFolder);
        }

        Console.WriteLine("=========================================================");
    }
}