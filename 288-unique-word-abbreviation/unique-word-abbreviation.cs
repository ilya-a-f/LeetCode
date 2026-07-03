using static System.Runtime.InteropServices.CollectionsMarshal;

public class ValidWordAbbr
{
    Dictionary<string, int> wordDict = new();
    Dictionary<string, int> abbrDict = new();

    public ValidWordAbbr(string[] dictionary)
    {
        wordDict.EnsureCapacity(dictionary.Length);
        abbrDict.EnsureCapacity(dictionary.Length);

        foreach (var word in dictionary)
        {
            var abbr = GetAbbr(word);
            GetValueRefOrAddDefault(abbrDict, abbr, out _)++;
            GetValueRefOrAddDefault(wordDict, word, out _)++;
        }
    }

    public bool IsUnique(string word)
    {
        var abbr = GetAbbr(word);
        var abbrCount = abbrDict.GetValueOrDefault(abbr);
        var wordCount = wordDict.GetValueOrDefault(word);
        return abbrCount == wordCount;
    }

    public string GetAbbr(string word)
    {
        if (word.Length <= 2)
            return word;

        var digits = word.Length - 2;
        var length = (int)Math.Log10(digits) + 1;
        Span<char> buffer = stackalloc char[length + 2];
        buffer[0] = word[0];
        buffer[^1] = word[^1];
        digits.TryFormat(buffer[1..^1], out _);
        var abbr = new string(buffer);
        return abbr;
    }
}