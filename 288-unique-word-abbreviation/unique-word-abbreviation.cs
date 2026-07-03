using static System.Runtime.InteropServices.CollectionsMarshal;

public class ValidWordAbbr
{
    Dictionary<string, int> wordDict = new();
    Dictionary<string, int> abbrDict = new();

    public ValidWordAbbr(string[] dictionary)
    {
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
        else
            return word[0] + (word.Length - 2).ToString() + word[^1];
    }
}