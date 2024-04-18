public class Solution
{
    public int[] MaxSubsequence(int[] nums, int k)
    {
        var list = nums.ToList();
        Array.Sort(nums);

        for (var i = 0; i < nums.Length - k; i++)
            list.Remove(nums[i]);

        return list.ToArray();
    }
}