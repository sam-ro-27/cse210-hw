public class Swimming : Activity
{
    private double _laps; // in laps

    public Swimming(DateTime date, double length, double laps) : base(date, length)
    {
        _laps = laps;
    }

    public override double GetDistance()
    {
        return _laps * 50 / 1000 * 0.62; // Convert laps to miles (assuming 1 lap = 0.04 miles)
    }

    public override double GetSpeed()
    {
        return (GetDistance() / _length) * 60; // Convert to miles per hour
    }

    public override double GetPace()
    {
        return _length / GetDistance(); // in minutes per mile
    }
}