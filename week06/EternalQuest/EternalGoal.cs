public class EternalGoal : Goal
{
    private int _timesCompleted;

    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
        _timesCompleted = 0;
    }

    private EternalGoal(string name, string description, int points, int timesCompleted)
        : base(name, description, points)
    {
        _timesCompleted = timesCompleted;
    }

    public override int RecordEvent()
    {
        _timesCompleted++;
        return Points;
    }

    // Eternal goals are intentionally never marked complete.
    public override bool IsComplete() => false;

    public override string GetStatus() =>
        $"[∞] {Name} ({Description}) - Recorded {_timesCompleted} time(s)";

    public override string GetSaveString() =>
        $"Eternal|{Encode(Name)}|{Encode(Description)}|{Points}|{_timesCompleted}";

    public static EternalGoal FromParts(string[] parts) =>
        new EternalGoal(Decode(parts[1]), Decode(parts[2]),
            int.Parse(parts[3]), int.Parse(parts[4]));
}
