class MoveFile(FileInfo file, bool isValid)
{
    public void Move()
    {
        Console.WriteLine("=========================================================");
        Console.WriteLine($"File is {file.Name} and the size is: {file.Length}");

        if (isValid)
        {
           Console.WriteLine("File is ok");
           
        }
        else
        {
            Console.WriteLine("File is too big");
        }

        Console.WriteLine("=========================================================");
    }
}