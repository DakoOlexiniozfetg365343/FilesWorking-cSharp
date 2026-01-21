namespace ConsoleApp14.Tasks;

public class Task2_3
{
    public static void Run()
    {
        var text = File.ReadAllText("comment.txt");
        var newText = text.Replace("bug","\\*\\*\\*");
        File.WriteAllText("clean_comment.txt", newText);
    }
}