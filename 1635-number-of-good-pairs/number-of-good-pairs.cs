public class Solution
{
    public int NumIdenticalPairs(int[] nums) => nums
        .GroupBy(n => n)
        .Select(g => g.Count())
        .Select(f => f * (f - 1) / 2)
        .Sum();
}