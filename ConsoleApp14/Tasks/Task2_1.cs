namespace ConsoleApp14.Tasks;

public class Task2_1
{
    public static void Run()
    {
        string[] lines = File.ReadAllLines("sales.csv");

        var total = 0;
        foreach (var line in lines)
        {
            string[] parts =  line.Split(',');
            int count = int.Parse(parts[1]);
            total += count;
        }

        Console.WriteLine("Total sales: {0}", total);

        
    }
}