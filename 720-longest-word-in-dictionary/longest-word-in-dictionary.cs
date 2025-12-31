public class Solution
{
    public string LongestWord(string[] words)
    {
        var result = string.Empty;
        var set = new HashSet<string>();
        Array.Sort(words, StringComparer.Ordinal);

        foreach (var word in words)
        {
            var prefix = word[..^1];
            if (prefix.Length > 0 && !set.Contains(prefix))
                continue;

            set.Add(word);
            if (result.Length < word.Length)
                result = word;
        }

        return result;
    }
}