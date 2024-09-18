public class Solution
{
    public int[] LargestSubarray(int[] nums, int k)
    {        
        var start = Enumerable.Range(0, nums.Length - k + 1).MaxBy(i => nums[i]);
        var result = new int[k];
        Array.Copy(nums, start, result, 0, k);
        return result;
    }
}