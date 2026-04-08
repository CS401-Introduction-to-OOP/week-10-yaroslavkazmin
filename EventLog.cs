using System.Collections;

namespace week10;

public class EventLog : IEnumerable<Event>
{
    private List<Event> _events = new List<Event>();
    public void Add(Event e) => _events.Add(e);

    public IEnumerator<Event> GetEnumerator()
    {
        var sorted =  _events.OrderBy(e => e.Turn);
        foreach (var e in sorted)
        {yield return e;}
        }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public IEnumerable<Event> EventsByType(Event.EventType type)
    {
        foreach (var e in _events)
        {
            if (e.Type == type)
            {
                yield return e;
            }
        }
    }
    public IEnumerable<Event> LastEvents(int n)
    {
        var lastEv = _events.OrderByDescending(e => e.Turn).Take(n);
        foreach (var e in lastEv)
        {
            yield return e;
        }
    }
}