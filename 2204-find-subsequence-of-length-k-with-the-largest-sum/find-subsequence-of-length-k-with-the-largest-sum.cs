public class Solution
{
    public int[] MaxSubsequence(int[] nums, int k)
    {
        var idxs = new int[nums.Length];
        for (var i = 0; i < nums.Length; i++)
            idxs[i] = i;
        
        Array.Sort(nums, idxs);
        Array.Sort(idxs, nums, nums.Length - k, k);
        return nums[^k..];
    }
}