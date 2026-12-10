public class Running : Activity
{
    private double _distance; // in miles

    public Running(DateTime date, double length, double distance) : base(date, length)
    {
        _distance = distance;
    }

    public override double GetDistance()
    {
        return _distance;
    }

    public override double GetSpeed()
    {
        return (_distance / _length) * 60; // Convert to miles per hour
    }

    public override double GetPace()
    {
        return _length / _distance; // in minutes per mile
    }
}