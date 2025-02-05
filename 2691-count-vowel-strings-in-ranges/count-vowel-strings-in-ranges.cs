public class Solution
{
    public int[] VowelStrings(string[] words, int[][] queries)
    {
        var count = 0;
        var prefix = Array.ConvertAll(words, PrefixVowelStrings);
        return Array.ConvertAll(queries, CountVowelStrings);

        int PrefixVowelStrings(string s) => IsVowel(s[0]) && IsVowel(s[^1]) ? ++count : count;

        int CountVowelStrings(int[] q) => prefix[q[1]] - prefix.ElementAtOrDefault(q[0] - 1);

        bool IsVowel(char c) => vowels.Contains(c);
    }

    static readonly HashSet<char> vowels = "aeiou".ToHashSet();
}