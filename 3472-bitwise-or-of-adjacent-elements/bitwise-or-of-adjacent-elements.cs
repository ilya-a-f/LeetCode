public class Solution
{
    public int[] OrArray(int[] nums) =>
        nums.Skip(1).Zip(nums, (a, b) => a | b).ToArray();
}