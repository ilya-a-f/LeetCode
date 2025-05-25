public class Solution
{
    public int LongestPalindrome(string[] words)
    {
        var pairs = 0;
        var hasMiddle = false;
        var freq = new Dictionary<string, int>();

        foreach (var word in words)
        {
            freq.TryAdd(word, 0);
            freq.TryAdd(word.Reversed(), 0);
            freq[word] += 1;
        }

        foreach (var word in freq.Keys)
        {
            var reversed = word.Reversed();
            var min = Math.Min(freq[word], freq[reversed]);
            if (word == reversed)
                min /= 2;

            pairs += min;
            freq[word] -= min;
            freq[reversed] -= min;
            hasMiddle |= freq[word] > 0 && word[0] == word[1];
        }

        return pairs * 4 + (hasMiddle ? 2 : 0);
    }
}

public static class Extensions
{
    public static string Reversed(this string s) => $"{s[1]}{s[0]}";
}