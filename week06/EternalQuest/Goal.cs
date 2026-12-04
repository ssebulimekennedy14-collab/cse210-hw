using System;

public abstract class Goal
{
    private string _name;
    private string _description;
    private int _points;

    public string Name => _name;
    public string Description => _description;
    public int Points => _points;

    protected Goal(string name, string description, int points)
    {
        _name = name;
        _description = description;
        _points = points;
    }

    public abstract int RecordEvent();
    public abstract bool IsComplete();
    public abstract string GetStatus();
    public abstract string GetSaveString();

    protected static string Encode(string value) =>
        Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(value));

    protected static string Decode(string value) =>
        System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(value));

    public static Goal FromSaveString(string line)
    {
        string[] parts = line.Split('|');

        return parts[0] switch
        {
            "Simple" => SimpleGoal.FromParts(parts),
            "Eternal" => EternalGoal.FromParts(parts),
            "Checklist" => ChecklistGoal.FromParts(parts),
            _ => throw new FormatException("Unknown goal type in save file.")
        };
    }
}
