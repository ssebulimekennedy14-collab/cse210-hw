using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        bool running = true;

        Console.WriteLine("=================================");
        Console.WriteLine("       ETERNAL QUEST");
        Console.WriteLine("=================================");

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine($"Score: {manager.Score} | Level: {manager.GetLevel()} | Rank: {manager.GetRank()}");
            Console.WriteLine("1. Display goals");
            Console.WriteLine("2. Create a new goal");
            Console.WriteLine("3. Record goal progress");
            Console.WriteLine("4. Show score and achievements");
            Console.WriteLine("5. Save goals");
            Console.WriteLine("6. Load goals");
            Console.WriteLine("7. Quit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    manager.DisplayGoals();
                    break;
                case "2":
                    CreateGoal(manager);
                    break;
                case "3":
                    RecordGoal(manager);
                    break;
                case "4":
                    DisplayAchievements(manager);
                    break;
                case "5":
                    manager.Save(AskFilename());
                    break;
                case "6":
                    manager.Load(AskFilename());
                    break;
                case "7":
                    running = false;
                    Console.WriteLine("Keep going on your Eternal Quest. Goodbye!");
                    break;
                default:
                    Console.WriteLine("Please choose a number from 1 to 7.");
                    break;
            }
        }
    }

    private static void CreateGoal(GoalManager manager)
    {
        Console.WriteLine("\nChoose a goal type:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        Console.Write("Type: ");
        string type = Console.ReadLine() ?? "";

        Console.Write("Goal name: ");
        string name = ReadRequiredText();

        Console.Write("Goal description: ");
        string description = ReadRequiredText();

        int points = ReadPositiveInt("Points to earn: ");

        switch (type)
        {
            case "1":
                manager.AddGoal(new SimpleGoal(name, description, points));
                break;
            case "2":
                manager.AddGoal(new EternalGoal(name, description, points));
                break;
            case "3":
                int target = ReadPositiveInt("How many times must you complete it? ");
                int bonus = ReadNonNegativeInt("Bonus points when finished: ");
                manager.AddGoal(new ChecklistGoal(name, description, points, target, bonus));
                break;
            default:
                Console.WriteLine("Invalid goal type. No goal was created.");
                return;
        }

        Console.WriteLine("Goal created successfully!");
    }

    private static void RecordGoal(GoalManager manager)
    {
        if (manager.Goals.Count == 0)
        {
            Console.WriteLine("Create a goal before recording progress.");
            return;
        }

        manager.DisplayGoals();
        int choice = ReadPositiveInt("Enter the goal number to record: ");

        if (!manager.RecordGoal(choice - 1))
            Console.WriteLine("That goal number does not exist.");
    }

    private static void DisplayAchievements(GoalManager manager)
    {
        Console.WriteLine("\n========== YOUR QUEST ==========");
        Console.WriteLine($"Total points: {manager.Score}");
        Console.WriteLine($"Level: {manager.GetLevel()}");
        Console.WriteLine($"Rank: {manager.GetRank()}");
        Console.WriteLine("\nBadges earned:");

        var badges = manager.GetBadges();
        if (badges.Count == 0)
            Console.WriteLine("No badges yet. Keep recording your progress!");
        else
            foreach (string badge in badges)
                Console.WriteLine(badge);

        Console.WriteLine("================================");
    }

    private static string AskFilename()
    {
        Console.Write("Enter filename (press Enter for eternalquest.txt): ");
        string filename = Console.ReadLine() ?? "";
        return string.IsNullOrWhiteSpace(filename) ? "eternalquest.txt" : filename;
    }

    private static string ReadRequiredText()
    {
        while (true)
        {
            string value = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(value))
                return value.Trim();

            Console.Write("Please enter a value: ");
        }
    }

    private static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                return value;

            Console.WriteLine("Enter a whole number greater than zero.");
        }
    }

    private static int ReadNonNegativeInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= 0)
                return value;

            Console.WriteLine("Enter zero or a positive whole number.");
        }
    }
}

/*
CREATIVITY / EXCEEDING REQUIREMENTS:
This program goes beyond the basic assignment by adding a level and rank system.
Every 500 points increases the user's level, and the rank changes as the user
progresses. It also awards achievement badges for reaching point milestones,
completing multiple goals, and creating an eternal goal. These game elements
make progress more exciting and encourage the user to keep working toward goals.

The program also prevents a completed Simple Goal or Checklist Goal from
awarding points again, while Eternal Goals can be recorded repeatedly.
*/
