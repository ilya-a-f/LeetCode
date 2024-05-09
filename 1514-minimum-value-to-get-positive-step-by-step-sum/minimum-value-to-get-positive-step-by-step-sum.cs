public class Solution
{
    public int MinStartValue(int[] nums, int sum = 0) =>
        1 - nums.Prepend(0).Min(num => sum += num);
}