public class Solution
{
    public int MinStartValue(int[] nums, int sum = 0) =>
        1 - Math.Min(0, nums.Min(num => sum += num));
}