public class Solution
{
    public int MinDeletion(string s, int k) => s
        .GroupBy(c => c, (_, gr) => gr.Count())
        .OrderDescending()
        .Skip(k)
        .Sum();
}