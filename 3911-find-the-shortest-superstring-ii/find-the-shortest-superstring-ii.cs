public class Solution
{
    public string ShortestSuperstring(string s1, string s2)
    {
        var res1 = Combine(s1, s2);
        var res2 = Combine(s2, s1);
        return res1.Length > res2.Length ? res2 : res1;
    }

    public string Combine(string s1, string s2)
    {
        if (s1.Contains(s2))
            return s1;

        var span1 = s1.AsSpan();
        var span2 = s2.AsSpan();
        var min = Math.Min(s1.Length, s2.Length);

        for (var length = min; length > 0; length--)
            if (span1[^length..].SequenceEqual(span2[..length]))
                return s1 + s2.Substring(length);

        return s1 + s2;
    }
}