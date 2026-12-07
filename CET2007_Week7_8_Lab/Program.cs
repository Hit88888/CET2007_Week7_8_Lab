
using System;
using System.Collections.Generic;

class Program
{
    // Exercise 2: Create starter players
    static List<Player> SeedPlayers()
    {
        List<Player> players = new List<Player>();

        players.Add(new Player(104, "Aarav", 2450, 12));
        players.Add(new Player(101, "Sita", 3100, 15));
        players.Add(new Player(108, "Bikash", 1980, 9));
        players.Add(new Player(102, "Maya", 2875, 14));
        players.Add(new Player(107, "Rohan", 3320, 16));
        players.Add(new Player(103, "Priya", 1540, 7));
        players.Add(new Player(106, "Kiran", 2690, 13));
        players.Add(new Player(105, "Anisha", 3005, 15));

        return players;
    }

    // Display players
    static void ShowPlayers(string title, List<Player> players)
    {
        Console.WriteLine();
        Console.WriteLine("=== " + title + " ===");

        Console.WriteLine(
            $"{"Id",-6}{"Name",-10}{"Score",7}{"Level",7}");

        foreach (Player p in players)
        {
            Console.WriteLine(p);
        }
    }

    // Exercise 3: Linear Search by Name
    static int LinearSearchByName(
        List<Player> players, string name, out int checks)
    {
        checks = 0;

        for (int i = 0; i < players.Count; i++)
        {
            checks++;

            if (players[i].Name.Equals(
                name, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }

    static void Main(string[] args)
    {
        Logger.GetInstance().Log("Program started.");

        // Exercise 2: Load players from JSON
        PlayerStore store = new PlayerStore("players.json");

        List<Player> players = store.Load();

        if (players.Count == 0)
        {
            Logger.GetInstance().Log(
                "No players found. Adding 8 starter players.");

            players = SeedPlayers();
            store.Save(players);
        }

        ShowPlayers("All players (file order)", players);

        // Exercise 3: Linear Search
        Console.Write("\nEnter a player name to find: ");

        string name = Console.ReadLine();

        int checks;

        int index = LinearSearchByName(
            players, name, out checks);

        if (index != -1)
        {
            Console.WriteLine(
                "Found " + players[index].Name +
                " at index " + index +
                " after " + checks + " checks.");
        }
        else
        {
            Console.WriteLine(
                name + " not found after " +
                checks + " checks.");
        }

        Logger.GetInstance().Log(
            "Linear search for '" + name +
            "': " + checks + " checks.");
    }
}
