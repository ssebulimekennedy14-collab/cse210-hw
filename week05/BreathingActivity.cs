using System;
using System.Diagnostics;
using System.Threading;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base("Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public override void Run()
    {
        StartActivity();

        Stopwatch timer = Stopwatch.StartNew();
        bool breatheIn = true;

        while (timer.Elapsed.TotalSeconds < Duration)
        {
            int remaining = Duration - (int)timer.Elapsed.TotalSeconds;
            if (remaining <= 0) break;

            Console.Write(breatheIn ? "Breathe in..." : "Breathe out...");
            int phaseSeconds = Math.Min(4, remaining);
            ShowCountdown(phaseSeconds);
            Console.WriteLine();
            breatheIn = !breatheIn;
        }

        EndActivity();
    }
}
