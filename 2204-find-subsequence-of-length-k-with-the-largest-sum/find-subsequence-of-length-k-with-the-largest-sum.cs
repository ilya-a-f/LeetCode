public class Solution
{
    public int[] MaxSubsequence(int[] nums, int k)
    {
        var list = nums.ToList();
        Array.Sort(nums);

        foreach (var num in nums.Take(nums.Length - k))
            list.Remove(num);

        return list.ToArray();
    }
}