namespace week10;

public class Character
{
    public string Name { get; set; }
    public string Class { get; set; }
    public int Level { get; set; }
    public int Health { get; set; }
    public int Gold { get; set; }
    public bool Status { get; set; }
    public Character(string name, string className, int level, int health, int gold, bool status)
    { 
        Name = name;
        Class = className;
        Level = level;
        Health = health;
        Gold = gold;
        Status = status;
    }
    
}