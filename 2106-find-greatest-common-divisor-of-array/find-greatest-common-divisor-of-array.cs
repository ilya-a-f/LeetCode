public class Solution
{
    public int FindGCD(int[] nums) => GCD(nums.Max(), nums.Min());

    public int GCD(int a, int b) => b == 0 ? a : GCD(b, a % b);
}