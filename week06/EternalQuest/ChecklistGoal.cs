
public class ChecklistGoal : Goal
{
    private readonly int _targetCount;
    private int _currentCount;
    private readonly int _bonus;

    public ChecklistGoal(string name, string description, int points, int targetCount)
        : this(name, description, points, targetCount, 0)
    {
    }

    public ChecklistGoal(string name, string description, int points, int targetCount, int bonus)
        : base(name, description, points)
    {
        _targetCount = targetCount;
        _bonus = bonus;
        _currentCount = 0;
    }

    public override void RecordEvent()
    {
        if (_currentCount < _targetCount)
        {
            _currentCount++;
        }
    }

    public override bool IsComplete()
    {
        return _currentCount >= _targetCount;
    }

    public override string GetDetails()
    {
        string status = IsComplete()
            ? "Completed"
            : $"Progress: {_currentCount}/{_targetCount}";
        return $"{base.GetDetails()} - Status: {status}";
    }

    public override string GetStringRepresentation()
    {
        return $"{base.GetStringRepresentation()}|{_bonus}|{_targetCount}|{_currentCount}";
    }

    public int GetBonus()
    {
        return _bonus;
    }
}