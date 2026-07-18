public class Solution
{
    public int FindGCD(int[] nums)
    {
        var max = nums.Max();
        var min = nums.Min();
        return GCD(max, min);
    }

    int GCD(int a, int b) => b == 0 ? a : GCD(b, a % b);
}