public class Solution
{
    public int MinimumSum(int[] nums)
    {
        var left = nums.ToArray();
        var right = nums.ToArray();
        var result = int.MaxValue;

        for (var i = 1; i < nums.Length; i++)
        {
            var j = nums.Length - i - 1;
            left[i] = Math.Min(left[i], left[i - 1]);
            right[j] = Math.Min(right[j], right[j + 1]);
        }

        for (var i = 1; i < nums.Length - 1; i++)
        {
            if (left[i - 1] < nums[i] && nums[i] > right[i + 1])
                result = Math.Min(result, left[i - 1] + nums[i] + right[i + 1]);
        }

        return result == int.MaxValue ? -1 : result;
    }
}