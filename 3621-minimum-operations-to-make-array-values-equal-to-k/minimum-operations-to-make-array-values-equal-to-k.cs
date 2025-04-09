public class Solution
{
    public int MinOperations(int[] nums, int k) =>
        nums.All(n => n >= k) ? nums.Distinct().Count(n => n > k) : -1;
}