public class Solution
{
    public string ShortestSuperstring(string s1, string s2)
    {
        var len1 = CommonLen(s1, s2);
        var len2 = CommonLen(s2, s1);
        return len1 < len2 ?
            s2 + s1[len2..] :
            s1 + s2[len1..];
    }

    public int CommonLen(ReadOnlySpan<char> s1, ReadOnlySpan<char> s2)
    {
        if (s1.Length >= s2.Length &&
            s1.Contains(s2, StringComparison.Ordinal))
            return s2.Length;

        var min = Math.Min(s1.Length, s2.Length);

        for (var len = min; len > 0; len--)
            if (s1[^len..].SequenceEqual(s2[..len]))
                return len;

        return 0;
    }
}