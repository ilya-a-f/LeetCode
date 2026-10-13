public class Solution
{
    public int SumOfSquares(int[] nums)
    {
        var result = 0;
        var k = (int)Math.Sqrt(nums.Length);

        if (k * k == nums.Length)
            result += nums[k - 1] * nums[k - 1];

        for (var i = 1; i * i < nums.Length; i++)
        {
            var (j, rem) = int.DivRem(nums.Length, i);

            if (rem == 0)
            {
                result += nums[i - 1] * nums[i - 1];
                result += nums[j - 1] * nums[j - 1];
            }
        }

        return result;
    }
}