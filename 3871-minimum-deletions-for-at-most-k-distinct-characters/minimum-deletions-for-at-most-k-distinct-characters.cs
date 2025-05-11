public class Solution
{
    public int MinDeletion(string s, int k) => s
        .GroupBy(c => c)
        .Select(g => g.Count())
        .Order()
        .Take(s.Distinct().Count() - k)
        .Sum();
}