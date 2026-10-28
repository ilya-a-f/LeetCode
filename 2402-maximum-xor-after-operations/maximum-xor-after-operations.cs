public class Solution
{
    public int MaximumXOR(int[] nums) =>
        nums.Aggregate((acc, num) => acc | num);
}