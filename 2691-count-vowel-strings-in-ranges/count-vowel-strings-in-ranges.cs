public class Solution
{
    public int[] VowelStrings(string[] words, int[][] queries)
    {
        var count = 0;
        var prefix = Array.ConvertAll(words, w => count += IsVowelString(w) ? 1 : 0);

        return Array.ConvertAll(queries, q =>
            prefix[q[1]] - prefix.ElementAtOrDefault(q[0] - 1));
    }

    bool IsVowel(char c) => "aeiou".Contains(c);

    bool IsVowelString(string s) => IsVowel(s[0]) && IsVowel(s[^1]);
}