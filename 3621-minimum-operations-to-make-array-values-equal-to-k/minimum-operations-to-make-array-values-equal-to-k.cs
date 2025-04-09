public class Solution
{
    public int MinOperations(int[] nums, int k) =>
        nums.Any(n => n < k) ? -1 : nums.Distinct().Count(n => n > k);
}