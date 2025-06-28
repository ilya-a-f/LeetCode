using System.Buffers;

public class Solution
{
    public int[] MaxSubsequence(int[] nums, int k)
    {
        var n = nums.Length;
        var keys = new int[n];
        for (var i = 0; i < n; i++)
            keys[i] = i;

        Array.Sort(nums, keys);
        Array.Sort(keys, nums, n - k, k);
        return nums[^k..];
    }
}