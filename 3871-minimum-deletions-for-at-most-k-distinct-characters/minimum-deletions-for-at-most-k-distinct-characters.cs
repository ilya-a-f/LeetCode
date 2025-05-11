public class Solution
{
    public int MinDeletion(string s, int k) => s
        .GroupBy(c => c)
        .Select(gr => gr.Count())
        .Order()
        .Take(s.ToHashSet().Count - k)
        .Sum();
}