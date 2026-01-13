public class Solution
{
    public int MinMoves(int[] nums) =>
        nums.Sum() - nums.Length * nums.Min();
}