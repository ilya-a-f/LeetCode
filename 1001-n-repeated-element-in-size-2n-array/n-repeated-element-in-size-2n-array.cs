public class Solution
{
    public int RepeatedNTimes(int[] nums) =>
        (nums.Sum() - nums.Distinct().Sum()) / (nums.Length / 2 - 1);
}