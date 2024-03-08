public class Solution
{
    public int MaxFrequencyElements(int[] nums) => nums
        .GroupBy(num => num)
        .GroupBy(gr => gr.Count())
        .MaxBy(gr => gr.Key)
        .Sum(gr => gr.Count());
}