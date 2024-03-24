public class Solution
{
    public int MaxSubArray(int[] nums) => nums
        .Aggregate((max: int.MinValue, sum: 0), (a, num) =>
            (Math.Max(a.max, a.sum + num), Math.Max(0, a.sum + num))).max;
}