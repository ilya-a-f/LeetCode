public class ValidWordAbbr
{
    Dictionary<string, HashSet<string>> dict = new();

    public ValidWordAbbr(string[] dictionary)
    {
        foreach (var word in dictionary)
        {
            var abbr = GetAbbr(word);
            if (!dict.TryGetValue(abbr, out var set))
                dict[abbr] = set = new();
            set.Add(word);
        }
    }
    
    public bool IsUnique(string word)
    {
        var abbr = GetAbbr(word);

        if (!dict.TryGetValue(abbr, out var set))
            return true;

        return set.Count == 1 && set.First() == word;
    }

    public string GetAbbr(string word)
    {
        if (word.Length <= 2)
            return word;
        else
            return word[0] + (word.Length - 2).ToString() + word[^1];
    }
}

/**
 * Your ValidWordAbbr object will be instantiated and called as such:
 * ValidWordAbbr obj = new ValidWordAbbr(dictionary);
 * bool param_1 = obj.IsUnique(word);
 */