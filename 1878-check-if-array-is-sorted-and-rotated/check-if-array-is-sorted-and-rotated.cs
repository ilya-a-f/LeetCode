public class Solution
{
    public bool Check(int[] nums)
    {
        var count = 0;
        var prev = nums[^1];
        return nums.Count(curr => prev > (prev = curr)) < 2;
    }
}