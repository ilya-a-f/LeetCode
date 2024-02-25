public class Solution
{
    public int[] FindErrorNums(int[] nums) =>
    [
        nums.Sum() - nums.Distinct().Sum(),
        nums.Length * (nums.Length + 1) / 2 - nums.Distinct().Sum()
    ];
}