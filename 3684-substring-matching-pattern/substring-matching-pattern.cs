public class Solution
{
    public bool HasMatch(string s, string p)
    {
        var split = p.Split('*');
        if (s.IndexOf(split[0]) is int i && i < 0)
            return false;

        return s.IndexOf(split[1], i + split[0].Length) >= 0;
    }
}