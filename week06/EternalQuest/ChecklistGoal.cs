public class ChecklistGoal : Goal
{
    private int _targetCount;
    private int _completedCount;
    private int _bonusPoints;

    public ChecklistGoal(string name, string description, int points,
        int targetCount, int bonusPoints)
        : base(name, description, points)
    {
        _targetCount = targetCount;
        _completedCount = 0;
        _bonusPoints = bonusPoints;
    }

    private ChecklistGoal(string name, string description, int points,
        int targetCount, int completedCount, int bonusPoints)
        : base(name, description, points)
    {
        _targetCount = targetCount;
        _completedCount = completedCount;
        _bonusPoints = bonusPoints;
    }

    public override int RecordEvent()
    {
        if (IsComplete())
            return 0;

        _completedCount++;
        int earned = Points;

        if (_completedCount == _targetCount)
            earned += _bonusPoints;

        return earned;
    }

    public override bool IsComplete() => _completedCount >= _targetCount;

    public override string GetStatus() =>
        $"[{(IsComplete() ? "X" : " ")}] {Name} ({Description}) - " +
        $"Completed {_completedCount}/{_targetCount} times";

    public override string GetSaveString() =>
        $"Checklist|{Encode(Name)}|{Encode(Description)}|{Points}|" +
        $"{_targetCount}|{_completedCount}|{_bonusPoints}";

    public static ChecklistGoal FromParts(string[] parts) =>
        new ChecklistGoal(Decode(parts[1]), Decode(parts[2]),
            int.Parse(parts[3]), int.Parse(parts[4]),
            int.Parse(parts[5]), int.Parse(parts[6]));
}
