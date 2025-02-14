public class Solution
{
    public bool HasMatch(string s, string p)
    {
        var mid = p.IndexOf('*');
        var beg = s.IndexOf(p[..mid]);
        var end = s.LastIndexOf(p[(mid + 1)..]);
        return beg >= 0 && end >= 0 && beg + mid <= end;
    }
}