using System.Collections;

namespace week10;

public class Party : IEnumerable<Character>
{
    private List<Character> _characters = new List<Character>();
    public void Add(Character character) => _characters.Add(character);
    
    public IEnumerator<Character> GetEnumerator(){
        foreach (var c in _characters)
        {
            yield return c;
        }
    }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public IEnumerable<Character> ActiveCharacters()
    {
        foreach (var c in _characters)
        {
            if (c.Health > 0)
            {
                yield return c;
            }
        }
    }
    
}