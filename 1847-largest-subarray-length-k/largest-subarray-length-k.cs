public class Solution
{
    public int[] LargestSubarray(int[] nums, int k)
    {
        var start = 0;

        for (var i = 0; i <= nums.Length - k; i++)
            if (nums[start] < nums[i])
                start = i;

        var result = new int[k];
        Array.Copy(nums, start, result, 0, k);
        return result;
    }
}