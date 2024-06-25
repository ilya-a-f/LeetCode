public class Solution
{
    public int MinOperations(int[] nums) =>
        nums.Aggregate(0, (flips, num) => flips + num ^ ~flips & 1);
}