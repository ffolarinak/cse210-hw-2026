
using System;

public class ChecklistGoal : Goal
{
    private int _targetCount;
    private int _completedCount;
    private int _bonus;

    public ChecklistGoal(string name, string description, int points, int targetCount, int bonus)
        : base(name, description, points)
    {
        _targetCount = targetCount;
        _completedCount = 0;
        _bonus = bonus;
    }

    public override int RecordEvent()
    {
        if (_completedCount >= _targetCount)
        {
            return 0;
        }

        _completedCount++;

        int earnedPoints = GetPoints();

        if (_completedCount == _targetCount)
        {
            earnedPoints += _bonus;
            Console.WriteLine($"Congratulations! You earned an extra {_bonus} bonus points!");
        }

        return earnedPoints;
    }

    public override bool IsComplete()
    {
        return _completedCount >= _targetCount;
    }

    public override string GetDetailsString()
    {
        string status = IsComplete() ? "[X]" : "[ ]";
        return $"{status} {GetName()} ({GetDescription()}) - Completed {_completedCount}/{_targetCount} times";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal|{GetName()}|{GetDescription()}|{GetPoints()}|{_targetCount}|{_completedCount}|{_bonus}";
    }
}
