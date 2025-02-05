public class Solution
{
    public int[] VowelStrings(string[] words, int[][] queries)
    {
        var count = 0;
        var vowels = "aeiou".ToHashSet();
        var strings = Array.ConvertAll(words, CountVowelStrings);
        return Array.ConvertAll(queries, QueryVowelStrings);

        int CountVowelStrings(string s) =>
            vowels.Contains(s[0]) && vowels.Contains(s[^1]) ? ++count : count;

        int QueryVowelStrings(int[] q) =>
            strings[q[1]] - (q[0] > 0 ? strings[q[0] - 1] : 0);
    }
}