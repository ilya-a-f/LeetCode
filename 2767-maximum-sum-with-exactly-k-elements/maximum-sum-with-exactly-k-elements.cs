public class Solution
{
    public int MaximizeSum(int[] nums, int k) => nums.Max() * k + (k - 1) * k / 2;
}