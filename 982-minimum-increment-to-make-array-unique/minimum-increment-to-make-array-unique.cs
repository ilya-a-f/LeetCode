public class Solution
{
    public int MinIncrementForUnique(int[] nums, int prev = int.MinValue) =>
        nums.Order().Sum(num => (prev = Math.Max(num, prev + 1)) - num);
}