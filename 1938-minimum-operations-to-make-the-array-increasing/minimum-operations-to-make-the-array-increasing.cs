public class Solution
{
    public int MinOperations(int[] nums, int prev = int.MinValue) =>
        nums.Sum(num => (prev = Math.Max(prev + 1, num)) - num);
}