public class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string name, string description, int points)
        : base(name, description, points)
    {
        _isComplete = false;
    }

    private SimpleGoal(string name, string description, int points, bool isComplete)
        : base(name, description, points)
    {
        _isComplete = isComplete;
    }

    public override int RecordEvent()
    {
        if (_isComplete)
            return 0;

        _isComplete = true;
        return Points;
    }

    public override bool IsComplete() => _isComplete;

    public override string GetStatus() =>
        $"[{(_isComplete ? "X" : " ")}] {Name} ({Description})";

    public override string GetSaveString() =>
        $"Simple|{Encode(Name)}|{Encode(Description)}|{Points}|{_isComplete}";

    public static SimpleGoal FromParts(string[] parts) =>
        new SimpleGoal(Decode(parts[1]), Decode(parts[2]),
            int.Parse(parts[3]), bool.Parse(parts[4]));
}
