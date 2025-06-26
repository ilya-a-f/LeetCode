public class Solution
{
    public int LongestSubsequence(string s, int k)
    {
        if (s.Length < int.Log2(k))
            return s.Length;

        var binary = Convert.ToString(k, 2).AsSpan();
        var prefix = s.AsSpan(..^binary.Length);
        var suffix = s.AsSpan(^binary.Length..);
        var result = prefix.Count('0') + suffix.Length;
        
        if (binary.SequenceCompareTo(suffix) < 0)
            return result - 1;
        else
            return result;
    }
}