public class Cycling : Activity
{
    private double _speed; // in miles per hour

    public Cycling(DateTime date, double length, double speed) : base(date, length)
    {
        _speed = speed;
    }

    public override double GetDistance()
    {
        return (_speed * _length) / 60; // Convert to miles
    }

    public override double GetSpeed()
    {
        return _speed;
    }

    public override double GetPace()
    {
        return 60 / _speed; // in minutes per mile
    }
}