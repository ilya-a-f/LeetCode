public class Solution
{
    public string ShortestSuperstring(string s1, string s2)
    {
        var suffix1 = MaxSuffix(s1, s2);
        var suffix2 = MaxSuffix(s2, s1);

        if (s1.Contains(s2))
            return s1;
        
        if (s2.Contains(s1))
            return s2;
        
        if (suffix1 > suffix2)
            return s1 + s2.Substring(suffix1);
        else
            return s2 + s1.Substring(suffix2);
    }

    public int MaxSuffix(ReadOnlySpan<char> s1, ReadOnlySpan<char> s2)
    {
        var min = Math.Min(s1.Length, s2.Length);

        for (var length = min; length > 0; length--)
            if (s1[^length..].SequenceEqual(s2[..length]))
                return length;

        return 0;
    }
}