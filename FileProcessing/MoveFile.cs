using Microsoft.Extensions.Options;
using System.IO;
class MoveFile(FileInfo file, bool isValid, IOptions<WatchOptions> options, IReadOnlyList<string> errors)
{
    public void Move()
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(options.Value.InvalidFolder);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(options.Value.ValidFolder);

        string ValidFolder = Path.Combine(options.Value.ValidFolder, file.Name);
        string InvalidFolder = Path.Combine(options.Value.InvalidFolder, file.Name);

        if (isValid)
        {
           Console.WriteLine($"{file.Name} is valid ✅");
           Console.WriteLine($"Moved to {ValidFolder}");
           File.Move(file.FullName, ValidFolder);
        }
        else
        {
            Console.WriteLine($"{file.Name} is invalid ❌");
            foreach(var error in errors)
            {
               Console.WriteLine($"{error}") ;
            }
            Console.WriteLine($"Moved to {InvalidFolder}");
            File.Move(file.FullName, InvalidFolder);
        }

        Console.WriteLine("==============================================================================");
    }
}