namespace ScriptureMemorizer;

/// <summary>
/// Represents one word and controls whether its text is visible.
/// </summary>
public class Word
{
    private string _text;
    private bool _isHidden;

    public Word(string text)
    {
        _text = text;
        _isHidden = false;
    }

    public bool IsHidden()
    {
        return _isHidden;
    }

    public void Hide()
    {
        _isHidden = true;
    }

    public string GetDisplayText()
    {
        if (!_isHidden)
            return _text;

        // Replace letters and digits with underscores while retaining punctuation.
        return string.Concat(_text.Select(character =>
            char.IsLetterOrDigit(character) ? '_' : character));
    }
}
