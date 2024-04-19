public class Solution
{
    public int MinimumOperations(int[] nums) =>
        nums.Distinct().Count(num => num != 0);
}