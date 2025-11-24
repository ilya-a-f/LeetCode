public class Solution
{
    public int MinMoves(int[] nums) =>
        nums.Max() * nums.Count() - nums.Sum();
}