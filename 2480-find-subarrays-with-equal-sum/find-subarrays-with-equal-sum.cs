public class Solution
{
    public bool FindSubarrays(int[] nums) => nums
        .Skip(1)
        .Zip(nums, (a, b) => a + b)
        .GroupBy(s => s)
        .Any(g => g.Count() >= 2);
}