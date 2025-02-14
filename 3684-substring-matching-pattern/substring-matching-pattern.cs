public class Solution
{
    public bool HasMatch(string s, string p)
    {
        var mid = p.IndexOf('*');
        var beg = s.IndexOf(p[..mid]);
        var end = s.LastIndexOf(p[(mid + 1)..]);
        //Console.WriteLine($"{beg} {end}");
        return beg != -1 && end != -1 && beg + mid - 1 < end ||
            mid == 0 && end != -1 ||
            mid == p.Length - 1 && beg != -1;
    }
}