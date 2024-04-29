public class Solution
{
    public int MinOperations(int[] nums, int k) =>
        int.PopCount(k ^ nums.Aggregate((a, n) => a ^ n));
}