public class Solution
{
    public int SingleNumber(int[] nums) =>
        nums.Aggregate((x, n) => x ^ n);
}