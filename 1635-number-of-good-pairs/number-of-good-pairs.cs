public class Solution
{
    public int NumIdenticalPairs(int[] nums) => nums
        .GroupBy(num => num)
        .Select(g => g.Count())
        .Sum(f => f * (f - 1) / 2);
}