public class Solution
{
    public int MinOperations(int[] nums) =>
        nums.All(num => nums[0] == num) ? 0 : 1;
}