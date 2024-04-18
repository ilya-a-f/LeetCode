public class Solution
{
    public int[] MaxSubsequence(int[] nums, int k)
    {
        var list = nums.ToList();
        Array.Sort(nums, (a, b) => b - a);

        for (var i = k; i < nums.Length; i++)
            list.Remove(nums[i]);

        return list.ToArray();
    }
}