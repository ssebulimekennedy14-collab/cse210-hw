namespace ScriptureMemorizer;

/// <summary>
/// Stores a scripture reference, including either one verse or a verse range.
/// </summary>
public class Reference
{
    private string _book;
    private int _chapter;
    private int _startVerse;
    private int _endVerse;

    public Reference(string book, int chapter, int verse)
        : this(book, chapter, verse, verse)
    {
    }

    public Reference(string book, int chapter, int startVerse, int endVerse)
    {
        if (string.IsNullOrWhiteSpace(book))
            throw new ArgumentException("Book cannot be empty.", nameof(book));
        if (chapter < 1 || startVerse < 1 || endVerse < startVerse)
            throw new ArgumentOutOfRangeException(nameof(chapter), "Chapter and verses must be positive, and the ending verse cannot precede the starting verse.");

        _book = book;
        _chapter = chapter;
        _startVerse = startVerse;
        _endVerse = endVerse;
    }

    public string GetDisplayText()
    {
        string verseText = _startVerse == _endVerse
            ? _startVerse.ToString()
            : $"{_startVerse}-{_endVerse}";

        return $"{_book} {_chapter}:{verseText}";
    }
}
