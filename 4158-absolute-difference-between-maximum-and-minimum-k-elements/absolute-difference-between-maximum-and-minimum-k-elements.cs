public class Solution
{
    public int AbsDifference(int[] nums, int k)
    {
        Array.Sort(nums);
        return nums[^k..].Sum() - nums[..k].Sum();
    }
}