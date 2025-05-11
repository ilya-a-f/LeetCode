public class Solution
{
    public int MinDeletion(string s, int k) => s
        .GroupBy(c => c, (c, g) => g.Count())
        .OrderDescending()
        .Skip(k)
        .Sum();
}