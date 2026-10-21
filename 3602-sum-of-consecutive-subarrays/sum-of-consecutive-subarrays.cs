public class Solution
{
    const int Modulo = 1_000_000_007;

    public int GetSum(int[] nums)
    {
        var result = 0L;
        var (sumInc, lenInc) = (0L, 0L);
        var (sumDec, lenDec) = (0L, 0L);

        for (var i = 0; i < nums.Length; i++)
        {
            if (i == 0 || nums[i] - nums[i - 1] != +1)
                (sumInc, lenInc) = (0, 0);

            if (i == 0 || nums[i] - nums[i - 1] != -1)
                (sumDec, lenDec) = (0, 0);

            // cumulative sum of increasing subarrays
            sumInc = (sumInc + nums[i] * ++lenInc) % Modulo;

            // cumulative sum of decreasing subarrays
            sumDec = (sumDec + nums[i] * ++lenDec) % Modulo;

            // summation without double counting of 1-length arrs
            result = (result + sumInc + sumDec - nums[i]) % Modulo;

            // fix possible negative result
            result += result < 0 ? Modulo : 0;
        }

        return (int)result;
    }
}