using static System.StringComparison;

public class Solution
{
    public int LongestSubsequence(string s, int k)
    {
        var bin = Convert.ToString(k, 2).AsSpan();
        var len = bin.Length;

        if (s.Length < len)
            return s.Length;

        var prefix = s.AsSpan(..^len);
        var suffix = s.AsSpan(^len..);
        var result = prefix.Count('0') + len;

        if (suffix[0] == '1' && bin.CompareTo(suffix, Ordinal) < 0)
            result -= 1;

        return result;
    }
}