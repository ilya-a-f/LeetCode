public class Solution
{
    public int NumIdenticalPairs(int[] nums)
    {
        return nums
            .GroupBy(n => n)
            .Select(g => g.Count())
            .Select(f => f * (f - 1) / 2)
            .Sum();
    }
}