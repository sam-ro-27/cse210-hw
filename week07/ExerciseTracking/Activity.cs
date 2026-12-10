public abstract class Activity
{
    protected DateTime _date;
    protected double _length; // in minutes

    public Activity(DateTime date, double length)
    {
        _date = date;
        _length = length;
    }

    public abstract double GetDistance(); // in miles
    public abstract double GetSpeed(); // in miles per hour
    public abstract double GetPace(); // in minutes per mile

    public string GetSummary()
    {
        return $"{_date.ToShortDateString()} - {GetType().Name}: Length: {_length} min, Distance: {GetDistance():F2} mi, Speed: {GetSpeed():F2} mph, Pace: {GetPace():F2} min/mi";
    }
}