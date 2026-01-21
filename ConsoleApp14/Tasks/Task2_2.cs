namespace ConsoleApp14.Tasks;

public class Task2_2
{
    public static void Run()
    {
        string[] files = Directory.GetFiles("MyDocuments");
        foreach (var file in files)
        {
            Console.WriteLine(file);
            
            FileInfo fileInfo = new FileInfo(file);
            Console.WriteLine("Size in bytes: " + fileInfo.Length);
        }
}
}