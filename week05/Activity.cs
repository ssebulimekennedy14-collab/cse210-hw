using System;
using System.Diagnostics;
using System.Threading;

public abstract class Activity
{
    private string _activityName;
    private string _description;
    private int _duration;

    protected Activity(string activityName, string description)
    {
        _activityName = activityName;
        _description = description;
        _duration = 0;
    }

    protected string ActivityName => _activityName;
    protected string Description => _description;
    protected int Duration => _duration;

    protected void StartActivity()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_activityName}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        while (true)
        {
            Console.Write("How long, in seconds, would you like for your session? ");
            string? answer = Console.ReadLine();
            if (int.TryParse(answer, out int seconds) && seconds > 0)
            {
                _duration = seconds;
                break;
            }

            Console.WriteLine("Please enter a whole number greater than zero.");
        }

        Console.WriteLine();
        Console.WriteLine("Prepare to begin...");
        ShowSpinner(3);
        Console.WriteLine();
    }

    protected void EndActivity()
    {
        Console.WriteLine();
        Console.WriteLine("Well done!! You have done a great job.");
        ShowSpinner(2);
        Console.WriteLine();
        Console.WriteLine($"You have completed the {_activityName} for {_duration} seconds.");
        ShowSpinner(3);
        Console.WriteLine();
    }

    protected void ShowSpinner(int seconds)
    {
        char[] frames = { '|', '/', '-', '\\' };
        Stopwatch timer = Stopwatch.StartNew();
        int index = 0;

        while (timer.Elapsed.TotalSeconds < seconds)
        {
            Console.Write(frames[index % frames.Length]);
            Thread.Sleep(150);
            Console.Write("\b \b");
            index++;
        }
    }

    protected void ShowCountdown(int seconds)
    {
        for (int remaining = seconds; remaining > 0; remaining--)
        {
            Console.Write(remaining);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }

    protected void PauseFor(int seconds)
    {
        ShowSpinner(seconds);
    }

    public abstract void Run();
}
