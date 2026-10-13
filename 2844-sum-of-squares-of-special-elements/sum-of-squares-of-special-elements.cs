public class Solution
{
    public int SumOfSquares(int[] nums)
    {
        var result = 0;
        var n = nums.Length;

        for (var i = 1; i * i <= n; i++)
        {
            var (j, rem) = int.DivRem(n, i);

            if (rem == 0 && i != j)
            {
                result += nums[i - 1] * nums[i - 1];
                result += nums[j - 1] * nums[j - 1];
            }

            if (rem == 0 && i == j)
            {
                result += nums[i - 1] * nums[i - 1];
            }
        }

        return result;
    }
}