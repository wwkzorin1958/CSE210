using System.Globalization;
using System.Text;

public class Goal
{
    private readonly string _shortName;
    private readonly string _description;
    private readonly int _points;

    public Goal(string shortName, string description, int points)
    {
        if (string.IsNullOrWhiteSpace(shortName))
        {
            throw new ArgumentException("A goal name is required.", nameof(shortName));
        }

        if (points <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(points), "Points must be greater than zero.");
        }

        _shortName = shortName;
        _description = description;
        _points = points;
    }

    public string ShortName => _shortName;
    public string Description => _description;
    public int Points => _points;

    public virtual int RecordEvent() => _points;

    public virtual bool IsComplete() => false;

    public virtual string GetDetailsString()
    {
        string status = IsComplete() ? "[X]" : "[ ]";
        return $"{status} {_shortName} ({_description}) -- {_points} points";
    }


    // user CultureInfo.InvariantCulture to allow points to use standard computer format to save and display
    //      regardless of different countries formatting

    // employed Encode and Decode to allow "|" to be used as string separator.  Allow "|" to
    //      be used inside goal and goal detail
    public virtual string GetStringRepresentation()
    {
        return string.Join("|", GetTypeTag(), Encode(_shortName), Encode(_description),
            _points.ToString(CultureInfo.InvariantCulture));
    }

    public static Goal FromStringRepresentation(string representation)
    {
        string[] fields = representation.Split('|');
        if (fields.Length < 4)
        {
            throw new FormatException("A saved goal is missing required fields.");
        }

        string name = Decode(fields[1]);
        string description = Decode(fields[2]);
        int points = int.Parse(fields[3], CultureInfo.InvariantCulture);

        return fields[0] switch
        {
            "SimpleGoal" when fields.Length == 5 =>
                new SimpleGoal(name, description, points, bool.Parse(fields[4])),
            "EternalGoal" when fields.Length == 4 =>
                new EternalGoal(name, description, points),
            "ChecklistGoal" when fields.Length == 7 =>
                new ChecklistGoal(name, description, points,
                    int.Parse(fields[5], CultureInfo.InvariantCulture),
                    int.Parse(fields[6], CultureInfo.InvariantCulture),
                    int.Parse(fields[4], CultureInfo.InvariantCulture)),
            _ => throw new FormatException($"Unknown or malformed goal type '{fields[0]}'.")
        };
    }

    protected virtual string GetTypeTag() => nameof(Goal);

    protected static string Encode(string value) =>
        Convert.ToBase64String(Encoding.UTF8.GetBytes(value));

    protected static string Decode(string value) =>
        Encoding.UTF8.GetString(Convert.FromBase64String(value));
}
