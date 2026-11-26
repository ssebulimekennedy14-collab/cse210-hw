namespace ScriptureMemorizer;

/// <summary>
/// Owns the scripture reference and words, and provides scripture-specific behavior.
/// </summary>
public class Scripture
{
    private Reference _reference;
    private List<Word> _words;
    private Random _random;

    public Scripture(Reference reference, string text)
    {
        _reference = reference;
        _words = text.Split(' ', StringSplitOptions.None)
            .Select(word => new Word(word))
            .ToList();
        _random = new Random();
    }

    public string GetDisplayText()
    {
        string displayedWords = string.Join(" ", _words.Select(word => word.GetDisplayText()));
        return $"{_reference.GetDisplayText()}\n{displayedWords}";
    }

    public bool IsCompletelyHidden()
    {
        return _words.All(word => word.IsHidden());
    }

    /// <summary>
    /// Hides up to the requested number of words that are not already hidden.
    /// Returns the number of words hidden during this call.
    /// </summary>
    public int HideRandomWords(int numberToHide)
    {
        List<Word> visibleWords = _words.Where(word => !word.IsHidden()).ToList();
        int wordsToHide = Math.Min(Math.Max(numberToHide, 0), visibleWords.Count);

        for (int index = 0; index < wordsToHide; index++)
        {
            int randomIndex = _random.Next(visibleWords.Count);
            visibleWords[randomIndex].Hide();
            visibleWords.RemoveAt(randomIndex);
        }

        return wordsToHide;
    }
}
