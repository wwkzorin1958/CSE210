public class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string shortName, string description, int points)
        : this(shortName, description, points, false)
    {
    }

    internal SimpleGoal(string shortName, string description, int points, bool isComplete)
        : base(shortName, description, points)
    {
        _isComplete = isComplete;
    }

    public override int RecordEvent()
    {
        if (_isComplete)
        {
            return 0;
        }

        _isComplete = true;
        return Points;
    }

    public override bool IsComplete() => _isComplete;

    public override string GetStringRepresentation() =>
        $"{base.GetStringRepresentation()}|{_isComplete}";

    protected override string GetTypeTag() => nameof(SimpleGoal);
}
