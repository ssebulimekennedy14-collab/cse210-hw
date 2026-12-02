namespace ScriptureMemorizer;

public class Program
{
    public static void Main(string[] args)
    {
        // Creativity beyond the core requirements:
        // The program includes a small scripture library and randomly chooses a passage
        // each time it starts. It also selects only words that are still visible, so every
        // Enter press makes progress and the program never wastes a turn hiding a word twice.

        List<Scripture> scriptureLibrary = new List<Scripture>
        {
            new Scripture(
                new Reference("John", 3, 16),
                "For God so loved the world, that he gave his only begotten Son, that whosoever believeth in him should not perish, but have everlasting life."),
            new Scripture(
                new Reference("Proverbs", 3, 5, 6),
                "Trust in the LORD with all thine heart; and lean not unto thine own understanding. In all thy ways acknowledge him, and he shall direct thy paths."),
            new Scripture(
                new Reference("Psalm", 23, 1, 2),
                "The LORD is my shepherd; I shall not want. He maketh me to lie down in green pastures: he leadeth me beside the still waters.")
        };

        Random random = new Random();
        Scripture scripture = scriptureLibrary[random.Next(scriptureLibrary.Count)];

        Console.WriteLine("SCRIPTURE MEMORIZER");
        Console.WriteLine("A scripture has been selected from the library.");
        Console.WriteLine("Press Enter to hide three random words, or type 'quit' to exit.");
        Console.WriteLine();
        Console.WriteLine(scripture.GetDisplayText());

        while (!scripture.IsCompletelyHidden())
        {
            Console.WriteLine();
            Console.Write("Press Enter to continue or type quit: ");
            string? response = Console.ReadLine();

            if (response != null && response.Trim().Equals("quit", StringComparison.OrdinalIgnoreCase))
                return;

            if (!string.IsNullOrEmpty(response))
            {
                Console.WriteLine("Please press Enter without typing, or type quit.");
                continue;
            }

            scripture.HideRandomWords(3);

            // Clear the screen before redisplaying the updated scripture.
            try
            {
                Console.Clear();
            }
            catch (IOException)
            {
                // Some terminals do not support clearing; the updated display still works.
            }

            Console.WriteLine("SCRIPTURE MEMORIZER");
            Console.WriteLine(scripture.GetDisplayText());
        }

        Console.WriteLine();
        Console.WriteLine("Congratulations! You hid every word and completed the practice.");
    }
}
