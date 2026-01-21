namespace ConsoleApp14.Tasks;

public class GameHandler
{
    public void SaveGame(Player player)
    {
        using var file = new StreamWriter("savegame.dat");
        file.WriteLine($"{player.Name}|{player.Level}|{player.Health}");
    }

    public Player LoadGame()
    {
        using var file = new StreamReader("savegame.dat");
        string?[]? text = file.ReadLine()?.Split("|");
        var player = new Player(text?[0], int.Parse(text?[1] ?? string.Empty), 
            int.Parse(text?[2] ?? string.Empty));
        return player;
    }
}