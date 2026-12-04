public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private readonly int _target;
    private readonly int _bonus;

    // Use overload to create another method or constructor with the same name but a different parameter list
    // The five-argumnt constructor is for a new goal.  It passes 0 for completed items.
    // this(...,0): Use the other ChecklistGoal constructor, and start with zero when completed.
    public ChecklistGoal(string shortName, string description, int points, int target, int bonus)
        : this(shortName, description, points, target, bonus, 0)
    {
    }

    // The six-argment construct does the actual setup.  It's also used when Goal.cs load a saved goal and needs to restore its progress.
    internal ChecklistGoal(
        string shortName,
        string description,
        int points,
        int target,
        int bonus,
        int amountCompleted)
        : base(shortName, description, points)
    {
        if (target <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(target), "The target must be greater than zero.");
        }

        if (bonus < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bonus), "The bonus cannot be negative.");
        }

        if (amountCompleted < 0 || amountCompleted > target)
        {
            throw new ArgumentOutOfRangeException(nameof(amountCompleted), "Progress must be within the target.");
        }

        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;
    }

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            return 0;
        }

        _amountCompleted++;
        return Points + (_amountCompleted == _target ? _bonus : 0);
    }

    public override bool IsComplete() => _amountCompleted >= _target;

    public override string GetDetailsString()
    {
        string status = IsComplete() ? "[X]" : "[ ]";
        return $"{status} {ShortName} ({Description}) -- {Points} points each " +
               $"({_amountCompleted}/{_target} completed; {_bonus} point bonus)";
    }

    public override string GetStringRepresentation() =>
        $"{base.GetStringRepresentation()}|{_amountCompleted}|{_target}|{_bonus}";

    protected override string GetTypeTag() => nameof(ChecklistGoal);
}
