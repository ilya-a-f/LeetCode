public class Solution
{
    public string ShortestSuperstring(string s1, string s2)
    {
        if (s1.Contains(s2))
            return s1;
        
        if (s2.Contains(s1))
            return s2;

        var sp1 = s1.AsSpan();
        var sp2 = s2.AsSpan();
        var min = Math.Min(s1.Length, s2.Length);

        for (var len = min; len > 0; len--)
        {
            if (sp1[^len..].SequenceEqual(sp2[..len]))
                return s1 + s2[len..];

            if (sp2[^len..].SequenceEqual(sp1[..len]))
                return s2 + s1[len..];
        }

        return s1 + s2;
    }
}