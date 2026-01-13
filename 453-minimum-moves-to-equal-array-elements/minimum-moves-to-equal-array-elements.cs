public class Solution
{
    public int MinMoves(int[] nums) =>
        (int)(nums.Sum(n => 1L * n) - nums.Min() * nums.Length);
}