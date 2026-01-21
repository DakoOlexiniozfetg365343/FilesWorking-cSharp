namespace ConsoleApp14.Tasks;

public class Task3_3
{
    public static void Run()
    {
        LogProcessor.ExtractErrors("server.log", "errors_only.txt");
    }
}