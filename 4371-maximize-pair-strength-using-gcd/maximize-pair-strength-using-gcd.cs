public class Solution
{
    public long MaxPairStrength(int[] nums)
    {
        var result = 0L;

        for (var i = 0; i < nums.Length - 1; i++)
        for (var j = i + 1; j < nums.Length; j++)
        {
            var gcd = GCD(nums[i], nums[j]);
            var denominator = 1L * gcd * gcd;
            var numerator = 1L * nums[i] * nums[j];
            var strength = numerator / denominator;
            result = Math.Max(result, strength);
        }

        return result;
    }

    static int GCD(int a, int b)
    {
        while (b != 0)
            (a, b) = (b, a % b);

        return a;
    }
}