public class Solution
{
    public int MaxDistinct(string s) =>
        int.PopCount(s.Aggregate(0, (a, c) => a | 1 << c));
}