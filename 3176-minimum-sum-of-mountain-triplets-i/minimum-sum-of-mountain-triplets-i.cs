public class Solution
{
    public int MinimumSum(int[] nums)
    {
        var prefix = new int[nums.Length];
        var suffix = new int[nums.Length];

        prefix[0] = nums[0];
        suffix[^1] = nums[^1];

        for (var i = 1; i < nums.Length; i++)
        {
            var j = nums.Length - i - 1;
            prefix[i] = Math.Min(nums[i], prefix[i - 1]);
            suffix[j] = Math.Min(nums[j], suffix[j + 1]);
        }

        var result = int.MaxValue;

        for (var i = 1; i < nums.Length - 1; i++)
        {
            if (prefix[i - 1] < nums[i] && suffix[i + 1] < nums[i])
                result = Math.Min(result, prefix[i - 1] + nums[i] + suffix[i + 1]);
        }

        return result == int.MaxValue ? -1 : result;
    }
}