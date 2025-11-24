using System;

public class ChecklistGoal : Goal
{
    private int _timesCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string name, string description, int points, int target, int bonus, int timesCompleted = 0)
        : base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
        _timesCompleted = timesCompleted;
    }

    public override int RecordEvent()
    {
        _timesCompleted++;

        if (_timesCompleted == _target)
        {
            Console.WriteLine($"Congrats! You finished '{_name}' and earned {_points + _bonus} points (including bonus)!");
            return _points + _bonus;
        }
        else if (_timesCompleted < _target)
        {
            Console.WriteLine($"Progress recorded! You earned {_points} points. ({_timesCompleted}/{_target}) completed.");
            return _points;
        }
        else
        {
            Console.WriteLine($"You already completed this goal!");
            return 0;
        }
    }

    public override bool IsComplete()
    {
        return _timesCompleted >= _target;
    }

    public override string GetStatusString()
    {
        string checkbox = IsComplete() ? "[X]" : "[ ]";
        return $"{checkbox} {_name} ({_description}) -- Completed {_timesCompleted}/{_target}";
    }

    public override string GetStringRepresentation()
    {
        return $"{base.GetStringRepresentation()},{_bonus},{_target},{_timesCompleted}";
    }
}
