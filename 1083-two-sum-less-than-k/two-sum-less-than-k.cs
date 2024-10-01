public class Solution
{
    public int TwoSumLessThanK(Span<int> nums, int k)
    {
        nums.Sort();
        var result = -1;

        while (nums.Length > 1)
        {
            var sum = nums[0] + nums[^1];

            if (sum >= k)
            {
                nums = nums[..^1];
            }
            else
            {
                nums = nums[1..];
                result = Math.Max(sum, result);
            }
        }

        return result;
    }
}