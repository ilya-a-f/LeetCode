public class Solution
{
    public int NumIdenticalPairs(int[] nums) => nums
        .GroupBy(num => num)
        .Select(g => g.Count())
        .Sum(c => c * (c - 1) / 2);
}