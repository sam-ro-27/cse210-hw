public class EternalGoal : Goal
{
    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override void RecordEvent()
    {
        // Eternal goals do not have a completion state, so this method does nothing.
    }

    public override bool IsComplete()
    {
        // Eternal goals are never complete.
        return false;
    }

    public override string GetDetails()
    {
        return $"{base.GetDetails()} - Status: Eternal";
    }

    public override string GetStringRepresentation()
    {
        return $"{base.GetStringRepresentation()}|Eternal";
    }
}