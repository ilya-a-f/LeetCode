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

        var min = Math.Min(s1.Length, s2.Length);

        for (var len = min; len > 0; len--)
            if (s1[^len..].SequenceEqual(s2[..len]))
                return s1 + s2.Substring(len);

        return s1 + s2;
    }
}