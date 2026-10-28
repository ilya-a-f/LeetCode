public class Solution
{
    public int MaximumXOR(int[] nums) =>
        nums.Aggregate((a, num) => a | num);
}