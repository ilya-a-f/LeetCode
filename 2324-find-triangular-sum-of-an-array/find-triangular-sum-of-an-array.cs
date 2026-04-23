public class Solution
{
    public int TriangularSum(int[] nums)
    {
        var result = 0;
        var n = nums.Length;
        var coef = BigInteger.One;

        for (var k = 0; k < n; k++)
        {
            result += (int)(coef % 10) * nums[k];
            coef *= n - k - 1;
            coef /= k + 1;
        }

        return (int)(result % 10);
    }
}