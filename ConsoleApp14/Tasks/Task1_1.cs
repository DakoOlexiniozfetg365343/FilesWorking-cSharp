namespace ConsoleApp14.Tasks;

public class Task1_1
{
    public static void Run()
    {
        Console.WriteLine("Hello,please,Enter your username: ");
        var username = Console.ReadLine();
        if(string.IsNullOrEmpty(username))
            throw new ArgumentNullException(nameof(username));
        File.AppendAllText("username.txt", $"User {username} entered last time: {DateTime.Now}\n");
    }
    //файл зявиться у bin → Debug → netX.X і так для всіх інших завдань
}