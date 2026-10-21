public class Solution
{
    const int Modulo = 1_000_000_007;

    public int GetSum(int[] nums)
    {
        var result = 0;
        var (sumInc, lenInc) = (0L, 0L);
        var (sumDec, lenDec) = (0L, 0L);

        for (var i = 0; i < nums.Length; i++)
        {
            if (i == 0 || nums[i] - nums[i - 1] != +1)
                (sumInc, lenInc) = (0, 0);

            if (i == 0 || nums[i] - nums[i - 1] != -1)
                (sumDec, lenDec) = (0, 0);

            sumInc += nums[i] * (lenInc += 1);
            sumInc %= Modulo;

            result += (int)sumInc;
            result %= Modulo;

            sumDec += nums[i] * (lenDec += 1);
            sumDec %= Modulo;

            result += (int)sumDec;
            result %= Modulo;

            result -= nums[i];
            result %= Modulo;
        }

        return result;
    }
}