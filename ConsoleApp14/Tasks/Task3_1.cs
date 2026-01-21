namespace ConsoleApp14.Tasks;

public class Task3_1
{
    public static void Run()
    {
        var myPlayer = new Player("Sashko", 100, 100);
        var handler = new GameHandler();
        handler.SaveGame(myPlayer);
        var returningPlayer = handler.LoadGame();
        Console.WriteLine($"{returningPlayer.Name} {returningPlayer.Level} {returningPlayer.Health}");

    }
}