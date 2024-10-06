public class Solution
{
    public int SumOfDigits(int[] nums) =>
        nums.Min().ToString().Aggregate(1, (a, c) => a ^ c & 1);
}