public class Solution
{
    public bool Check(int[] nums)
    {
        var pre = nums[^1];
        return nums.Count(cur => pre > (pre = cur)) <= 1;
    }
}