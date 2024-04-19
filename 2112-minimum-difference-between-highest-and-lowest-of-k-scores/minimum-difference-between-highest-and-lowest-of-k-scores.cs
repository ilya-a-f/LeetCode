public class Solution
{
    public int MinimumDifference(int[] nums, int k)
    {
        Array.Sort(nums);
        var minimum = int.MaxValue;

        for (var i = 0; i <= nums.Length - k; i++)
        {
            var diff = nums[i + k - 1] - nums[i];
            minimum = Math.Min(minimum, diff);
        }

        return minimum;
    }
}