using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public int Score => _score;
    public IReadOnlyList<Goal> Goals => _goals.AsReadOnly();

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void AddGoal(Goal goal) => _goals.Add(goal);

    public bool RecordGoal(int index)
    {
        if (index < 0 || index >= _goals.Count)
            return false;

        int earned = _goals[index].RecordEvent();
        _score += earned;
        Console.WriteLine(earned > 0
            ? $"Congratulations! You earned {earned} points."
            : "This goal has already been completed. No additional points were awarded.");
        return true;
    }

    public void DisplayGoals()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have not created any goals yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
            Console.WriteLine($"{i + 1}. {_goals[i].GetStatus()}");
    }

    public int GetLevel() => (_score / 500) + 1;

    public string GetRank()
    {
        int level = GetLevel();
        if (level >= 10) return "Eternal Legend";
        if (level >= 7) return "Quest Champion";
        if (level >= 4) return "Faithful Adventurer";
        if (level >= 2) return "Rising Seeker";
        return "Beginner";
    }

    public List<string> GetBadges()
    {
        List<string> badges = new List<string>();
        if (_score >= 100) badges.Add("🌟 First 100 Points");
        if (_score >= 500) badges.Add("🏅 Halfway to 1,000");
        if (_score >= 1000) badges.Add("🏆 1,000 Point Milestone");
        if (_goals.Count(g => g.IsComplete()) >= 3) badges.Add("🎯 Three Goals Completed");
        if (_goals.OfType<EternalGoal>().Any()) badges.Add("📖 Eternal Commitment");
        return badges;
    }

    public void Save(string filename)
    {
        using StreamWriter output = new StreamWriter(filename);
        output.WriteLine(_score);
        foreach (Goal goal in _goals)
            output.WriteLine(goal.GetSaveString());

        Console.WriteLine($"Your quest was saved to {filename}.");
    }

    public void Load(string filename)
    {
        if (!File.Exists(filename))
        {
            Console.WriteLine("Save file was not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        if (lines.Length == 0)
        {
            Console.WriteLine("The save file is empty.");
            return;
        }

        int loadedScore = int.Parse(lines[0]);
        List<Goal> loadedGoals = new List<Goal>();

        for (int i = 1; i < lines.Length; i++)
        {
            if (!string.IsNullOrWhiteSpace(lines[i]))
                loadedGoals.Add(Goal.FromSaveString(lines[i]));
        }

        _score = loadedScore;
        _goals = loadedGoals;
        Console.WriteLine("Your quest and progress have been loaded.");
    }
}
