public class Solution
{
    public int MinimumOperations(int[] nums) =>
        nums.Length - nums.Count(num => num % 3 == 0);
}