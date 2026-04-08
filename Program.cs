using week10;
namespace  week10

{
    class Program
    {
        static void Main(string[] args)
        {
            Party party = new Party();
            party.Add(new Character("Hero 1", "Fighter", 10, 100, 10, true));
            party.Add(new Character("Hero 2", "Wizard", 9, 23, 103, true));
            party.Add(new Character("Hero 3", "Ranger", 12, 0, 34, false));
            party.Add(new Character("Hero 4", "Paladin", 10, 100, 10, true));
            
            EventLog log = new EventLog();
            log.Add(new Event(1, "chest oppened", Event.EventType.Loot, "Hero 1"));
            log.Add(new Event(2, "long rest taken", Event.EventType.Rest, "Hero 2"));
            log.Add(new Event(3, "mimic fight", Event.EventType.Fight, "Hero 4"));
            
            while (true)
            {
                Console.WriteLine("1. show all characters");
                Console.WriteLine("2. show active characters");
                Console.WriteLine("3. party statistic");
                Console.WriteLine("4. show event log");
                Console.WriteLine("0. exit");
                int choice =  int.Parse(Console.ReadLine());

                if (!(choice == 0 || choice == 1 || choice == 2 || choice == 3 || choice == 4))
                {
                    Console.WriteLine("invalid choice");
                }
                if (choice == 1)
                {
                    foreach (Character character in party)
                    {
                        Console.WriteLine($"{character.Name} is a {character.Class} that has {character.Level} levels, {character.Health} HP and {character.Gold} gold" );
                    }
                }

                if (choice == 2)
                {
                    foreach (Character character in party.ActiveCharacters())
                    {
                        Console.WriteLine($"{character.Name} is still alive");
                    }
                }

                if (choice == 3)
                {
                    var highLevel = party.Where(c => c.Level > 9);
                    int maxGold = party.Max(c => c.Gold);
                    int numberOfHurt = party.Count(c => c.Health < 100);
                    Console.WriteLine($"{numberOfHurt} characters are hurt\n {maxGold} is max gold\n {highLevel.Count()} characters are high level");
                }

                if (choice == 4)
                {
                    foreach (var e in log)
                    {
                        Console.WriteLine($"turn {e.Turn}, {e.Description} by {e.Char}");
                    }
                }

                if (choice == 0)
                {
                    break;
                }

            }
        }
    }
}