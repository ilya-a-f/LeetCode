public class Solution
{
    public int MinOperations(string s)
    {
        var count = s.Where((c, i) => c - '0' == i % 2).Count();
        return Math.Min(count, s.Length - count);
    }
}