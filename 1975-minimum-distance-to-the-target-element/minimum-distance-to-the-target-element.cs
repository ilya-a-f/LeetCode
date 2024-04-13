public class Solution
{
    public int GetMinDistance(int[] nums, int target, int start) =>
        Enumerable.Range(0, nums.Length).First(i =>
            nums.ElementAtOrDefault(start + i) == target ||
            nums.ElementAtOrDefault(start - i) == target);
}