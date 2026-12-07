
using System;

public class Player
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Score { get; set; }
    public int Level { get; set; }

    public Player()
    {
    }

    public Player(int id, string name, int score, int level)
    {
        Id = id;
        Name = name;
        Score = score;
        Level = level;
    }

    public override string ToString()
    {
        return $"{Id,-6}{Name,-10}{Score,7}{Level,7}";
    }
}
