public class Solution
{
    public int MaxProductDifference(int[] nums)
    {
        Array.Sort(nums);
        return nums[^2] * nums[^1] - nums[0] * nums[1];
    }
}