public class Solution
{
    public bool FindSubarrays(int[] nums) =>
        Enumerable.Range(0, nums.Length - 1)
            .GroupBy(i => nums[i] + nums[i + 1])
            .Any(g => g.Count() >= 2);
}