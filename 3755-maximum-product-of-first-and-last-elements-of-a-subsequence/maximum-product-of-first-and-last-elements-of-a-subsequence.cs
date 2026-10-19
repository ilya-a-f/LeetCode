public class Solution
{
    public long MaximumProduct(int[] nums, int m)
    {
        var res = long.MinValue;
        var min = long.MaxValue;
        var max = long.MinValue;

        for (var i = m - 1; i < nums.Length; i++)
        {
            min = Math.Min(nums[i - m + 1], min);
            max = Math.Max(nums[i - m + 1], max);

            res = Math.Max(nums[i] * min, res);
            res = Math.Max(nums[i] * max, res);
        }

        return res;
    }
}