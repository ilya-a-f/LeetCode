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
            {
                lenInc = 0;
                sumInc = 0;
            }

            if (i == 0 || nums[i] - nums[i - 1] != -1)
            {
                lenDec = 0;
                sumDec = 0;
            }

            sumInc += ++lenInc * nums[i];
            sumInc %= Modulo;

            sumDec += ++lenDec * nums[i];
            sumDec %= Modulo;

            result += (int)sumDec;
            result %= Modulo;

            result += (int)sumInc;
            result %= Modulo;

            result -= nums[i];
            result %= Modulo;
        }

        return result;
    }
}