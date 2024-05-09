public class Solution
{
    public int MinStartValue(int[] nums, int val = 0) =>
        1 - nums.Prepend(0).Min(num => val += num);
}