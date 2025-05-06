public class Solution
{
    public int[] BuildArray(int[] nums) =>
        Array.ConvertAll(nums, num => nums[num]);
}