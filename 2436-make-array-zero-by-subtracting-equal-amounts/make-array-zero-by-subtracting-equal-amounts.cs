public class Solution
{
    public int MinimumOperations(int[] nums) =>
        nums.ToHashSet().Count(num => num != 0);
}