public class Solution
{
    public long MaximumProduct(int[] nums, int m)
    {
        var min = long.MaxValue;
        var max = long.MinValue;
        var result = long.MinValue;

        for (var i = 0; i < nums.Length; i++)
        {
            long num = nums[i];

            if (i - m + 1 >= 0)
            {
                min = Math.Min(nums[i - m + 1], min);
                max = Math.Max(nums[i - m + 1], max);

                result = Math.Max(result, num * min);
                result = Math.Max(result, num * max);
            }
        }

        return result;
    }
}