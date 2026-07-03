public class ValidWordAbbr
{
    Dictionary<string, int> dictWord = new();
    Dictionary<string, int> dictAbbr = new();

    public ValidWordAbbr(string[] dictionary)
    {
        foreach (var word in dictionary)
        {
            var abbr = GetAbbr(word);
            dictWord[word] = dictWord.GetValueOrDefault(word) + 1;
            dictAbbr[abbr] = dictAbbr.GetValueOrDefault(abbr) + 1;
        }
    }
    
    public bool IsUnique(string word)
    {
        var abbr = GetAbbr(word);
        var abbrCount = dictAbbr.GetValueOrDefault(abbr);
        var wordCount = dictWord.GetValueOrDefault(word);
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