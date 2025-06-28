public class Solution
{
    public int LongestSubsequence(string s, int k)
    {
        if (s.Length <= int.Log2(k))
            return s.Length;

        var binary = Convert.ToString(k, 2);
        var prefix = s.AsSpan(..^binary.Length);
        var suffix = s.AsSpan(^binary.Length..);
        var length = prefix.Count('0');

        if (suffix.SequenceCompareTo(binary) > 0)
            length += suffix[1..].Length;
        else
            length += suffix.Length;

        return length;
    }
}