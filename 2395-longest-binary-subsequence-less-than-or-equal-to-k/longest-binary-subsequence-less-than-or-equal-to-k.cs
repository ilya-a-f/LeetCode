public class Solution
{
    static int len = 0;
    static Solution()
    {
        ReadOnlySpan<char> s = "hello";
        len = s.Length;
    }

    public int LongestSubsequence(string s, int k)
    {
        if (s.Length < int.Log2(k))
            return s.Length + len - 5;

        var binary = Convert.ToString(k, 2);
        var prefix = s.AsSpan(..^binary.Length);
        var suffix = s.AsSpan(^binary.Length..);
        var result = prefix.Count('0') + suffix.Length;

        if (suffix.SequenceCompareTo(binary) > 0)
            return result - 1;
        else
            return result;
    }
}