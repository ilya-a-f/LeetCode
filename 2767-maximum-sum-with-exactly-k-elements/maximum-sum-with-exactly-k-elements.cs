public class Solution
{
    public int MaximizeSum(int[] nums, int k) => (2 * nums.Max() + k - 1) * k / 2;
}