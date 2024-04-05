public class Solution
{
    public int MinOperations(int[] nums, int k) => nums.Count(num => num < k);
}