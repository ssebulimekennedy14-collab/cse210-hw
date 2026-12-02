using System;

public class Entry
{
    private string _date;
    private string _prompt;
    private string _response;
    private string _mood;

    public Entry(string prompt, string response, string mood)
    {
        _date = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        _prompt = prompt;
        _response = response;
        _mood = mood;
    }

    // This constructor is used when an entry is loaded from a saved file.
    public Entry(string date, string prompt, string response, string mood)
    {
        _date = date;
        _prompt = prompt;
        _response = response;
        _mood = mood;
    }

    public string GetDate() => _date;
    public string GetPrompt() => _prompt;
    public string GetResponse() => _response;
    public string GetMood() => _mood;

    public void Display()
    {
        Console.WriteLine($"Date: {_date}");
        Console.WriteLine($"Prompt: {_prompt}");
        Console.WriteLine($"Response: {_response}");
        Console.WriteLine($"Mood: {_mood}");
        Console.WriteLine(new string('-', 45));
    }

    // Base64 keeps separator characters in a response from damaging the save file.
    public string ToFileLine()
    {
        return string.Join("|",
            Encode(_date), Encode(_prompt), Encode(_response), Encode(_mood));
    }

    public static Entry FromFileLine(string line)
    {
        string[] parts = line.Split('|');
        if (parts.Length != 4)
        {
            throw new FormatException("This journal entry has an invalid format.");
        }

        return new Entry(
            Decode(parts[0]),
            Decode(parts[1]),
            Decode(parts[2]),
            Decode(parts[3]));
    }

    private static string Encode(string value) =>
        Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(value));

    private static string Decode(string value) =>
        System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(value));
}