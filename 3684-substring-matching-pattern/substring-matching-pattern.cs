public class Solution
{
    public bool HasMatch(string s, string p) =>
        p.Split('*') is [var a, var b] &&
        s.IndexOf(a) is var i && i >= 0 &&
        s.IndexOf(b, i + a.Length) >= 0;
}