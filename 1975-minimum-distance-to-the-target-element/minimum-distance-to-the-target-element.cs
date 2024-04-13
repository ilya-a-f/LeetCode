public class Solution
{
    public int GetMinDistance(int[] nums, int target, int start) =>
        Enumerable.Range(0, nums.Length)
            .Where(i => nums[i] == target)
            .Min(i => Math.Abs(i - start));
}