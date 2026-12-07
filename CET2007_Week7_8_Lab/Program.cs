
using System;

class Program
{
    static void Main(string[] args)
    {
        Logger.GetInstance().Log("Program started.");

        // Test player
        Player test = new Player(999, "Tester", 100, 1);

        Console.WriteLine(test);
    }
}
