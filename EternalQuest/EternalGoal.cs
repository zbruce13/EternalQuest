using System;

public class EternalGoal : Goal
{
    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override int RecordEvent()
    {
        Console.WriteLine($"Great job! You earned {_points} points!");
        return _points;
    }

    public override bool IsComplete()
    {
        return false; // Eternal goals never end
    }

    public override string GetStatusString()
    {
        return $"[∞] {_name} ({_description})";
    }

    public override string GetStringRepresentation()
    {
        return $"{base.GetStringRepresentation()}";
    }
}
