namespace ConsoleApp14.Tasks;

public class Task3_2
{
    public static void Run()
    {
        string downloadsPath = @"D:\Programming\C#\less2\ConsoleApp14\ConsoleApp14\bin\Debug\net10.0";
        FileOrganizer.Organize(downloadsPath);
    }
}