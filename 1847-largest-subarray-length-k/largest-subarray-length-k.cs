public class Solution
{
    public int[] LargestSubarray(int[] nums, int k)
    {
        var index = 0;

        for (var i = 0; i <= nums.Length - k; i++)
            if (nums[i] > nums[index])
                index = i;

        var result = new int[k];
        Array.Copy(nums, index, result, 0, k);
        return result;
    }
}