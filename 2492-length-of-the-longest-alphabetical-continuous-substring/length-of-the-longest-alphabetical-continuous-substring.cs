public class Solution
{
    public int LongestContinuousSubstring(string s)
    {
        var current = 1;
        return s.Skip(1).Zip(s).DefaultIfEmpty().Max(p => p.First == p.Second + 1 ? current += 1 : current = 1);
    }
}