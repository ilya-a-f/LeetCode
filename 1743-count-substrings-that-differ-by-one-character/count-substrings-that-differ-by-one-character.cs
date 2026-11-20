public class Solution
{
    public int CountSubstrings(string s, string t)
    {
        var pairCount = 0;

        // prefix[i, j]: length of the matching run ending at s[i - 1] / t[j - 1]
        var prefix = new int[s.Length + 1, t.Length + 1];
        // suffix[i, j]: length of the matching run starting at s[i] / t[j]
        var suffix = new int[s.Length + 2, t.Length + 2];

        for (var i = 0; i < s.Length; i++)
        for (var j = 0; j < t.Length; j++)
            prefix[i + 1, j + 1] = s[i] == t[j] ? prefix[i, j] + 1 : 0;

        for (var i = s.Length - 1; i >= 0; i--)
        for (var j = t.Length - 1; j >= 0; j--)
        {
            if (s[i] == t[j])
            {
                suffix[i, j] = suffix[i + 1, j + 1] + 1;
                continue;
            }

            // Each (i, j) mismatch is the single differing position:
            // choose any left extension (0..prefix) and right extension (0..suffix)
            pairCount += (prefix[i, j] + 1) * (suffix[i + 1, j + 1] + 1);
        }

        return pairCount;
    }
}