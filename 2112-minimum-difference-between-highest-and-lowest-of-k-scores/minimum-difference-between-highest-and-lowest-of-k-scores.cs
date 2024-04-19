public class Solution
{
    public int MinimumDifference(int[] nums, int k)
    {
        Array.Sort(nums);
        var minimum = int.MaxValue;

        for (var i = 0; i <= nums.Length - k; i++)
        {
            var dif = Math.Abs(nums[i] - nums[i + k - 1]);
            minimum = Math.Min(minimum, dif);
        }

        return minimum;
    }
}