public class Solution
{
    public int FindMinimumOperations(string s1, string s2, string s3)
    {
        var span = s1.AsSpan();
        var len1 = span.CommonPrefixLength(s2);
        var len2 = span.Slice(0, len1).CommonPrefixLength(s3);
        if (len2 == 0)
            return -1;

        return s1.Length + s2.Length + s3.Length - 3 * len2;
    }
}