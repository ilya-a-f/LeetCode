public class Solution
{
    static readonly int vowels = "aeiou".Aggregate(0, (a, c) => a | 1 << c);

    public int[] VowelStrings(string[] words, int[][] queries)
    {
        var count = 0;
        var prefix = Array.ConvertAll(words, PrefixVowelStrings);
        return Array.ConvertAll(queries, CountVowelStrings);

        bool IsVowel(char c) => (vowels & 1 << c) != 0;

        int PrefixVowelStrings(string s) => IsVowel(s[0]) && IsVowel(s[^1]) ? ++count : count;

        int CountVowelStrings(int[] q) => prefix[q[1]] - prefix.ElementAtOrDefault(q[0] - 1);
    }
}