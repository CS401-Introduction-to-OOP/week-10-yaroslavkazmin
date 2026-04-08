namespace week10;

public class Event
{
    public enum EventType {Loot, Rest, Fight}
    public int Turn{get; set;}
    public string Description{get; set;}
    public EventType Type{get; set;}
    public string Char{get; set;}

    public Event(int turn, string description, EventType type, string chars)
    {
        Turn = turn;
        Description = description;
        Type = type;
        Char = chars;
    }
}