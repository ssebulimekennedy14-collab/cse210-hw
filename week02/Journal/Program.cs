using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Journal journal = new Journal();

        List<string> prompts = new List<string>
        {
            "What was the best part of your day?",
            "Who helped you today, and how?",
            "What is one thing you learned today?",
            "How did you see the hand of the Lord in your life today?",
            "What is one thing you would like to improve tomorrow?",
            "What made you smile today?",
            "What challenge did you face, and how did you respond?"
        };

        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("===== MY JOURNAL =====");
            Console.WriteLine("1. Write a new entry");
            Console.WriteLine("2. Display the journal");
            Console.WriteLine("3. Save the journal");
            Console.WriteLine("4. Load the journal");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option (1-5): ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    WriteEntry(journal, prompts);
                    break;
                case "2":
                    journal.DisplayAll();
                    break;
                case "3":
                    SaveJournal(journal);
                    break;
                case "4":
                    LoadJournal(journal);
                    break;
                case "5":
                    running = false;
                    Console.WriteLine("Thank you for journaling. Goodbye!");
                    break;
                default:
                    Console.WriteLine("Please enter a number from 1 to 5.");
                    break;
            }
        }
    }

    static void WriteEntry(Journal journal, List<string> prompts)
    {
        Random random = new Random();
        string prompt = prompts[random.Next(prompts.Count)];

        Console.WriteLine();
        Console.WriteLine($"Prompt: {prompt}");
        Console.Write("Your response: ");
        string response = Console.ReadLine() ?? "";

        while (string.IsNullOrWhiteSpace(response))
        {
            Console.Write("Please enter a response: ");
            response = Console.ReadLine() ?? "";
        }

        Console.Write("How would you describe your mood? ");
        string mood = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(mood))
        {
            mood = "Not specified";
        }

        Entry entry = new Entry(prompt, response, mood);
        journal.AddEntry(entry);
        Console.WriteLine("Your entry has been added.");
    }

    static void SaveJournal(Journal journal)
    {
        Console.Write("Enter a filename (for example, myJournal.txt): ");
        string filename = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("A filename is required.");
            return;
        }

        try
        {
            journal.SaveToFile(filename);
            Console.WriteLine($"Your journal was saved to {filename}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Could not save the journal: {ex.Message}");
        }
    }

    static void LoadJournal(Journal journal)
    {
        Console.Write("Enter the filename to load: ");
        string filename = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("A filename is required.");
            return;
        }

        try
        {
            journal.LoadFromFile(filename);
            Console.WriteLine("Your journal was loaded successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Could not load the journal: {ex.Message}");
        }
    }
}

/*
 * Creativity beyond the core requirements:
 * Each entry also records the writer's mood. The mood is displayed and saved
 * with the date, prompt, and response. The program includes extra prompts and
 * checks that the user enters a response before saving an entry.
 *
 * The save format encodes each field so separators typed by the user do not
 * corrupt the file.
 *
 * Assignment guidance: https://byui-cse.github.io/cse210-ww-course/week02/develop.html
 */
