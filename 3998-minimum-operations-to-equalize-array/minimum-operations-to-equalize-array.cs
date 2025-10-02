public class Solution
{
    public int MinOperations(int[] nums) =>
        nums.All(num => num == nums[0]) ? 0 : 1;
}