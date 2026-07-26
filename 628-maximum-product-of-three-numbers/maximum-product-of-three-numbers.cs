public class Solution
{
    public int MaximumProduct(int[] nums)
    {
        Array.Sort(nums);
        var len = nums.Length;
        var first = nums[0]*nums[1]*nums[len-1];
        var last = nums[len-3]*nums[len-2]*nums[len-1];        
        return Math.Max(first, last);
    }
}