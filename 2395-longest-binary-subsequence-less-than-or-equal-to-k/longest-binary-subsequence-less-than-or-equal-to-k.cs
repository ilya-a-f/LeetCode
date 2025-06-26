public class Solution
{
    public int LongestSubsequence(string s, int k)
    {
        if (s.Length < int.Log2(k))
            return s.Length;

        var bin = Convert.ToString(k, 2);
        var prefix = s[..^bin.Length];
        var suffix = s[^bin.Length..];
        var delta = string.Compare(bin, suffix) < 0 ? -1 : 0;
        return prefix.AsSpan().Count('0') + suffix.Length + delta;
    }
}