public class Solution
{
    public int FindMinimumOperations(ReadOnlySpan<char> s1, string s2, string s3) =>
        s1.Slice(0, s1.CommonPrefixLength(s2)).CommonPrefixLength(s3) switch
        {
            0 => -1,
            var len => s1.Length + s2.Length + s3.Length - 3 * len,
        };
}