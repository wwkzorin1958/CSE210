public abstract class Activity
{
    private string _date;
    private int _minutes;
    private string _name;

    public Activity(string date, int minutes, string name)
    {
        _date = date;
        _minutes = minutes;
        _name = name;
    }

    protected int GetMinutes()
    {
        return _minutes;
    }

    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();

    public string GetSummary()
    {
        return $"{_date} {_name} ({_minutes} min): " +
               $"Distance {GetDistance():F1} km, " +
               $"Speed {GetSpeed():F1} kph, " +
               $"Pace {GetPace():F1} min per km";
    }
}
