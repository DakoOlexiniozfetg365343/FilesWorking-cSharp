namespace ConsoleApp14.Tasks;

public class Task1_2
{
    public static void Run()
    {
            if (!File.Exists("config.txt"))
            {
                Console.WriteLine("File was not found,creating new one....");
                File.WriteAllText("newConfig.txt", "DarkMode=False");
            }
            var text = File.ReadAllText("config.txt");
            Console.WriteLine(text);
   
        
    }
}