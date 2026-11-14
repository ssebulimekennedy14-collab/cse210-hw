using System;
using System.Collections.Generic;
using System.IO;

public class Journal
{
    private List<Entry> _entries;

    public Journal()
    {
        _entries = new List<Entry>();
    }

    public void AddEntry(Entry entry)
    {
        _entries.Add(entry);
    }

    public void DisplayAll()
    {
        if (_entries.Count == 0)
        {
            Console.WriteLine("Your journal is empty. Write your first entry!");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"Your journal has {_entries.Count} entr(y/ies).");
        Console.WriteLine(new string('=', 45));

        foreach (Entry entry in _entries)
        {
            entry.Display();
        }
    }

    public void SaveToFile(string filename)
    {
        List<string> lines = new List<string>();

        foreach (Entry entry in _entries)
        {
            lines.Add(entry.ToFileLine());
        }

        File.WriteAllLines(filename, lines);
    }

    public void LoadFromFile(string filename)
    {
        if (!File.Exists(filename))
        {
            throw new FileNotFoundException("The file could not be found.", filename);
        }

        List<Entry> loadedEntries = new List<Entry>();

        foreach (string line in File.ReadAllLines(filename))
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                loadedEntries.Add(Entry.FromFileLine(line));
            }
        }

        // Replace the current journal with the entries from the selected file.
        _entries = loadedEntries;
    }
}
