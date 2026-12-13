abstract class Activity
{
    private string _date;
    private int _length;

    public Activity(string date, int length)
    {
        _date = date;
        _length = length;
    }

    public abstract double GetDistance();

    public abstract double GetSpeed();

    public abstract double GetPace();

    public string GetSummary()
    {
        return _date + " " +
               GetActivityName() +
               " (" + _length + " min) " +
               "Distance " + GetDistance().ToString("0.0") +
               " miles Speed " + GetSpeed().ToString("0.0") +
               " mph Pace " + GetPace().ToString("0.0") +
               " min per mile";
    }

    public abstract string GetActivityName();

    protected int GetLength()
    {
        return _length;
    }
}