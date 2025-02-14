public class Solution
{
    public bool HasMatch(string s, string p) =>
        p.Split('*') is [var beg, var end] &&
        s.IndexOf(beg) is int i && i >= 0 &&
        s.IndexOf(end, i + beg.Length) >= 0;
}