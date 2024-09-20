public class Solution
{
    public int SumOfDigits(int[] nums) =>
        int.IsOddInteger(nums.Min().ToString().Sum(c => c - '0')) ? 0 : 1;
}