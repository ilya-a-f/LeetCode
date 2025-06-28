using System.Buffers;

public class Solution
{
    public int[] MaxSubsequence(int[] nums, int k)
    {
        var n = nums.Length;
        var keys = ArrayPool<int>.Shared.Rent(n);
        for (var i = 0; i < n; i++)
            keys[i] = i;

        Array.Sort(nums, keys);
        Array.Sort(keys, nums, n - k, k);
        ArrayPool<int>.Shared.Return(keys);
        return nums[^k..];
    }
}