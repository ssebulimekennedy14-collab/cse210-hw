using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;

public class ListingActivity : Activity
{
    private readonly List<string> _prompts = new()
    {
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt peace or guidance this month?",
        "Who are some of your personal heroes?"
    };

    private readonly Random _random = new();
    private readonly List<string> _usedPrompts = new();

    public ListingActivity()
        : base("Listing Activity",
            "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
    }

    public override void Run()
    {
        StartActivity();

        string prompt = GetUnusedPrompt();
        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine();
        Console.WriteLine($"--- {prompt} ---");
        Console.WriteLine();
        Console.Write("You may begin in: ");
        ShowCountdown(5);
        Console.WriteLine();
        Console.WriteLine("Start listing. Press Enter after each item.");
        Console.WriteLine("(The activity ends automatically when the time is up.)");

        List<string> items = CollectItems(Duration);

        Console.WriteLine();
        Console.WriteLine($"You listed {items.Count} item(s):");
        foreach (string item in items)
        {
            Console.WriteLine($"- {item}");
        }

        EndActivity();
    }

    private string GetUnusedPrompt()
    {
        if (_usedPrompts.Count == _prompts.Count) _usedPrompts.Clear();
        List<string> available = _prompts.FindAll(p => !_usedPrompts.Contains(p));
        string selected = available[_random.Next(available.Count)];
        _usedPrompts.Add(selected);
        return selected;
    }

    private List<string> CollectItems(int seconds)
    {
        List<string> items = new();
        StringBuilder current = new();
        Stopwatch timer = Stopwatch.StartNew();

        while (timer.Elapsed.TotalSeconds < seconds)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    string item = current.ToString().Trim();
                    if (item.Length > 0) items.Add(item);
                    current.Clear();
                    Console.WriteLine();
                }
                else if (key.Key == ConsoleKey.Backspace)
                {
                    if (current.Length > 0)
                    {
                        current.Length--;
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    current.Append(key.KeyChar);
                    Console.Write(key.KeyChar);
                }
            }
            else
            {
                Thread.Sleep(50);
            }
        }

        string lastItem = current.ToString().Trim();
        if (lastItem.Length > 0) items.Add(lastItem);
        Console.WriteLine();
        return items;
    }
}
