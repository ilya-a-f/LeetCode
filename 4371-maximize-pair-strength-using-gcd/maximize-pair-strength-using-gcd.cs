public class Solution
{
    public long MaxPairStrength(int[] nums)
    {
        var result = 0L;

        for (var i = 0; i < nums.Length - 1; i++)
        for (var j = i + 1; j < nums.Length; j++)
        {
            var gcd = GCD(nums[i], nums[j]);
            var a = nums[i] / gcd;
            var b = nums[j] / gcd;
            var strength = 1L * a * b;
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