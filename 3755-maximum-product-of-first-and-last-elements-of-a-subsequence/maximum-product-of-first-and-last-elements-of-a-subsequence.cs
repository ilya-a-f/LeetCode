public class Solution
{
    public long MaximumProduct(int[] nums, int m)
    {
        var min = int.MaxValue;
        var max = int.MinValue;
        var result = long.MinValue;

        for (var i = 0; i < nums.Length; i++)
        {
            min = Math.Min(nums[i], min);
            max = Math.Max(nums[i], max);

            var j = i + m - 1;

            if (j < nums.Length)
            {
                result = Math.Max(result, 1L * nums[j] * min);
                result = Math.Max(result, 1L * nums[j] * max);
            }
        }

        return result;
    }
}