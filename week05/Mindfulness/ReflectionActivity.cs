using System;
using System.Collections.Generic;
using System.Diagnostics;

public class ReflectionActivity : Activity
{
    private readonly List<string> _prompts = new()
    {
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something really difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you did something truly selfless."
    };

    private readonly List<string> _questions = new()
    {
        "Why was this experience meaningful to you?",
        "Have you ever done anything like this before?",
        "How did you get started?",
        "How did you feel when it was complete?",
        "What made this time different than other times when you were not as successful?",
        "What is your favorite thing about this experience?",
        "What could you learn from this experience that applies to other situations?",
        "What did you learn about yourself through this experience?",
        "How can you keep this experience in mind in the future?"
    };

    private readonly Random _random = new();
    private readonly List<string> _usedPrompts = new();
    private readonly List<string> _usedQuestions = new();

    public ReflectionActivity()
        : base("Reflection Activity",
            "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.")
    {
    }

    public override void Run()
    {
        StartActivity();

        string prompt = GetUnusedRandom(_prompts, _usedPrompts);
        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine();
        Console.WriteLine($"--- {prompt} ---");
        Console.WriteLine();
        Console.Write("When you have something in mind, press Enter to continue.");
        Console.ReadLine();

        Stopwatch timer = Stopwatch.StartNew();
        while (timer.Elapsed.TotalSeconds < Duration)
        {
            string question = GetUnusedRandom(_questions, _usedQuestions);
            Console.WriteLine();
            Console.WriteLine(question);
            PauseFor(Math.Min(8, Math.Max(1, Duration - (int)timer.Elapsed.TotalSeconds)));
        }

        EndActivity();
    }

    private string GetUnusedRandom(List<string> choices, List<string> used)
    {
        if (used.Count == choices.Count) used.Clear();
        List<string> available = choices.FindAll(item => !used.Contains(item));
        string selected = available[_random.Next(available.Count)];
        used.Add(selected);
        return selected;
    }
}
