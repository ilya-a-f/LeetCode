public class Solution
{
    public int MaxFrequencyElements(int[] nums) => nums
        .GroupBy(n => n)
        .GroupBy(g => g.Count())
        .MaxBy(g => g.Key)
        .Sum(g => g.Count());
}