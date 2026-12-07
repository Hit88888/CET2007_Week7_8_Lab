
using System;
using System.Collections.Generic;

class Program
{
    static List<Player> SeedPlayers()
    {
        return new List<Player>
        {
            new Player(104, "Aarav", 2450, 12),
            new Player(101, "Sita", 3100, 15),
            new Player(108, "Bikash", 1980, 9),
            new Player(102, "Maya", 2875, 14),
            new Player(107, "Rohan", 3320, 16),
            new Player(103, "Priya", 1540, 7),
            new Player(106, "Kiran", 2690, 13),
            new Player(105, "Anisha", 3005, 15)
        };
    }

    static void Main(string[] args)
    {
        Logger.GetInstance().Log("Program started.");

        PlayerStore store = new PlayerStore("players.json");

        List<Player> players = store.Load();

        if (players.Count == 0)
        {
            players = SeedPlayers();
            store.Save(players);
        }

        Console.WriteLine("\n=== Player List ===");

        Console.WriteLine("ID    Name       Score  Level");

        foreach (Player player in players)
        {
            Console.WriteLine(player);
        }

        Logger.GetInstance().Log("Program finished.");
    }
}
