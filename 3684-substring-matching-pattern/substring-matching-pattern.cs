public class Solution
{
    public bool HasMatch(string s, string p)
    {
        var mid = p.IndexOf('*');
        var beg = s.IndexOf(p[..mid]);
        if (beg < 0)
            return false;
        var end = s.IndexOf(p[(mid + 1)..], beg + mid);
        return end >= 0;
    }
}