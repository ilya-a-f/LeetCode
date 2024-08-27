public class Solution
{
    public int[] GetFinalState(int[] nums, int k, int multiplier)
    {
        for (var i = 0; i < k; i++)
        {
            var min = nums.Min();
            var index = Array.IndexOf(nums, min);
            nums[index] = min * multiplier;
        }

        return nums;
    }
}