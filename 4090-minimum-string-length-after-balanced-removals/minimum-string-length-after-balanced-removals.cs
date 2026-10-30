public class Solution
{
    public int MinLengthAfterRemovals(string s)
    {
        var n = s.Length;
        var a = s.Count('a');
        return n - 2 * Math.Min(a, n - a);
    }
}