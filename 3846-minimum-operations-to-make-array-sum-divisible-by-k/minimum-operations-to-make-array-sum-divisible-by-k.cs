public class Solution
{
    public int MinOperations(int[] nums, int k) =>
        nums.Sum() - nums.Sum() / k * k;
}