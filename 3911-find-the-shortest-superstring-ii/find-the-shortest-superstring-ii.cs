public class Solution
{
    public string ShortestSuperstring(string s1, string s2)
    {
        var suf1 = MaxCommonLen(s1, s2);
        var suf2 = MaxCommonLen(s2, s1);

        return s1.Length + suf1.Length < s2.Length + suf2.Length ?
            string.Concat(s1, suf1) :
            string.Concat(s2, suf2) ;
    }

    public ReadOnlySpan<char> MaxCommonLen(ReadOnlySpan<char> s1, ReadOnlySpan<char> s2)
    {
        if (s1.Contains(s2, StringComparison.Ordinal))
            return Span<char>.Empty;

        var min = Math.Min(s1.Length, s2.Length);

        for (var len = min; len > 0; len--)
            if (s1[^len..].SequenceEqual(s2[..len]))
                return s2[len..];

        return s2;
    }
}