namespace ConsoleApp14.Tasks;

public class Task1_3
{
    public static void Run()
    {
        while (true)
        {
            Console.WriteLine("Hi enter a message(type exit if finish)");
            var message = Console.ReadLine();
            if(message == "exit") return;
            if (string.IsNullOrWhiteSpace(message))
            {
                Console.WriteLine("Message cannot be empty!");
                continue;
            }
            File.AppendAllText("log.txt", $"{message}\n");
        }
    }
}