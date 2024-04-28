public class Solution
{
    public int FindGCD(int[] nums) => GCD(nums.Min(), nums.Max());

    public int GCD(int a, int b) => b == 0 ? a : GCD(b, a % b);
}