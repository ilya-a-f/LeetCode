public class Solution
{
    public string LongestWord(string[] words)
    {
        Array.Sort(words);
        var result = string.Empty;
        var set = new HashSet<string>();

        foreach (var word in words)
        {
            if (word.Length != 1 && !set.Contains(word[..^1]))
                continue;

            set.Add(word);

            if (result.Length < word.Length)
                result = word;
        }

        return result;
    }
}