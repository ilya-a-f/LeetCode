public class Solution
{
    public int[] MaxSubsequence(int[] nums, int k)
    {
        var list = nums.ToList();

        foreach (var num in nums.Order().Take(nums.Length - k))
            list.Remove(num);

        return list.ToArray();
    }
}