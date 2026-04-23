public class Solution
{
    public int TriangularSum(int[] nums)
    {
        var n = nums.Length;
        var coef = BigInteger.One;
        var result = BigInteger.Zero;

        for (var k = 0; k < n; k++)
        {
            result += coef * nums[k] % 10;
            result %= 10;

            coef *= n - k - 1;
            coef /= k + 1;
        }

        return (int)result;
    }
}