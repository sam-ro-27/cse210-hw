public class GoalManager
{
    private readonly List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = [];
        _score = 0;
    }

    public void AddGoal(Goal goal)
    {
        _goals.Add(goal);
    }

    public void RecordEvent(int goalIndex)
    {
        if (goalIndex >= 0 && goalIndex < _goals.Count)
        {
            _goals[goalIndex].RecordEvent();
            _score += _goals[goalIndex].GetPoints();
            if (_goals[goalIndex] is ChecklistGoal checklistGoal && checklistGoal.IsComplete())
            {
                _score += checklistGoal.GetBonus();
            }
        }
        else
        {
            Console.WriteLine("Invalid goal index.");
        }
    }

    public void DisplayGoals()
    {
        Console.WriteLine($"Score: {_score}");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetails()}");
        }
    }

    public void SaveGoals(string filePath)
    {
        using StreamWriter writer = new(filePath);
        writer.WriteLine(_score);
        foreach (var goal in _goals)
        {
            writer.WriteLine(goal.GetStringRepresentation());
        }
    }

    public void LoadGoals(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine("File not found.");
            return;
        }

        _goals.Clear();

        string[] lines = File.ReadAllLines(filePath);
        _score = int.Parse(lines[0]);
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            string[] parts = line.Split('|');
            if (parts.Length > 0)
            {
                if (parts.Length == 4 && bool.TryParse(parts[3], out bool isComplete))
                {
                    SimpleGoal goal = new SimpleGoal(parts[0], parts[1], int.Parse(parts[2]));
                    if (isComplete)
                    {
                        goal.RecordEvent();
                    }
                    _goals.Add(goal);
                }
                else if (parts.Length == 4 && parts[3] == "Eternal")
                {
                    _goals.Add(new EternalGoal(parts[0], parts[1], int.Parse(parts[2])));
                }
                else if (parts.Length == 6)
                {
                    int points = int.Parse(parts[2]);
                    int bonus = int.Parse(parts[3]);
                    int target = int.Parse(parts[4]);
                    int current = int.Parse(parts[5]);
                    ChecklistGoal goal = new ChecklistGoal(parts[0], parts[1], points, target, bonus);
                    for (int j = 0; j < current; j++)
                    {
                        goal.RecordEvent();
                    }
                    _goals.Add(goal);
                }
            }
        }
    }
}