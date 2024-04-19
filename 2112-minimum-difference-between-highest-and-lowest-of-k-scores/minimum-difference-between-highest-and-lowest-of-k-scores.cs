public class Solution
{
    public int MinimumDifference(int[] nums, int k)
    {
        Array.Sort(nums);
        var result = int.MaxValue;

        for (var i = k - 1; i < nums.Length; i++)
        {
            result = Math.Min(result, nums[i] - nums[i - k + 1]);
        }

        return result;
    }
}