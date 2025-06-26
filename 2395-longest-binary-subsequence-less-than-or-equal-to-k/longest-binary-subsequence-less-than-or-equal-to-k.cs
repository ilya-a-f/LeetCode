using static System.StringComparison;
public class Solution
{
    public int LongestSubsequence(string s, int k)
    {
        var kbin = Convert.ToString(k, 2).AsSpan();
        var klen = kbin.Length;

        if (s.Length < klen)
            return s.Length;
        
        var prefix = s.AsSpan(..^klen);
        var suffix = s.AsSpan(^klen..);
        var result = prefix.Count('0') + klen;

        if (suffix[0] == '1' && kbin.CompareTo(suffix, Ordinal) < 0)
            result -= 1;

        return result;
    }
}