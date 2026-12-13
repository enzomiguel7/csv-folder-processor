using Microsoft.Extensions.Options;
using System.IO;
class MoveFile(FileInfo file, bool isValid, IOptions<WatchOptions> options)
{
    public void Move()
    {
        Console.WriteLine("=========================================================");

        if (isValid)
        {
           Console.WriteLine($"{file.Name} size is: {file.Length}");
        }
        else
        {
            Console.WriteLine($"{file.Name} is empty");
        }

        Console.WriteLine("=========================================================");
    }
}