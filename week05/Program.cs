using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("Mindfulness Program");
            Console.WriteLine("-------------------");
            Console.WriteLine("1. Start breathing activity");
            Console.WriteLine("2. Start reflection activity");
            Console.WriteLine("3. Start listing activity");
            Console.WriteLine("4. View session log");
            Console.WriteLine("5. Quit");
            Console.Write("Select a choice from the menu: ");

            string? choice = Console.ReadLine();
            Activity? activity = null;

            switch (choice)
            {
                case "1":
                    activity = new BreathingActivity();
                    break;
                case "2":
                    activity = new ReflectionActivity();
                    break;
                case "3":
                    activity = new ListingActivity();
                    break;
                case "4":
                    ShowLog();
                    continue;
                case "5":
                    running = false;
                    continue;
                default:
                    Console.WriteLine("Please choose a number from 1 to 5.");
                    PauseToContinue();
                    continue;
            }

            activity.Run();
            SaveSession(activity.GetType().Name);
            Console.WriteLine("Press Enter to return to the menu.");
            Console.ReadLine();
        }

        Console.WriteLine("Thank you for taking time to be mindful. Goodbye!");
    }

    private static void SaveSession(string activityName)
    {
        // Creativity beyond the core requirements: save a simple history of completed sessions
        // so the user can review their mindfulness practice after closing the program.
        string logPath = "mindfulness_log.txt";
        string entry = $"{DateTime.Now:yyyy-MM-dd HH:mm} - {activityName}";
        File.AppendAllText(logPath, entry + Environment.NewLine);
    }

    private static void ShowLog()
    {
        Console.Clear();
        Console.WriteLine("Your completed sessions");
        Console.WriteLine("------------------------");
        if (File.Exists("mindfulness_log.txt"))
            Console.WriteLine(File.ReadAllText("mindfulness_log.txt"));
        else
            Console.WriteLine("No completed sessions have been logged yet.");

        PauseToContinue();
    }

    private static void PauseToContinue()
    {
        Console.WriteLine();
        Console.WriteLine("Press Enter to continue.");
        Console.ReadLine();
    }
}
