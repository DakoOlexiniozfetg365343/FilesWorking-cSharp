namespace ConsoleApp14.Tasks;

public class Player
{
    private string _name;
    private int _level;
    private int _health;

    public string Name
    {
        get => _name;

        set
        {
            if(string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name can't be empty");
            _name = value;    
        }
    }
    public int Level
    {
        get => _level;
        
        set
        {
            if(value < 0)
                throw new ArgumentException("Level can't be negative");
            _level = value;
        }
    }
    public int Health
    {
        get => _health;
        
        set
        {
            if(value < 0)
                throw new ArgumentException("Health can't be negative");
            _health = value;
        }
    }


    public Player(string? name, int level, int health)
    {
        Name = name;
        Level = level;
        Health = health;
    }
    
}