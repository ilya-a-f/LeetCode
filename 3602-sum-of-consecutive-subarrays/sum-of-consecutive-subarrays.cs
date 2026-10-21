public class Solution
{
    public int GetSum(int[] nums)
    {
        var result = 0L;
        var (sumInc, lenInc) = (0L, 0L);
        var (sumDec, lenDec) = (0L, 0L);

        for (var i = 0; i < nums.Length; i++)
        {
            if (i == 0 || nums[i] - nums[i - 1] == +1)
                lenInc += 1;
            else
            {
                lenInc = 1;
                sumInc = 0;
            }

            if (i == 0 || nums[i] - nums[i - 1] == -1)
                lenDec += 1;
            else
            {
                lenDec = 1;
                sumDec = 0;
            }                

            var addInc = (lenInc * nums[i]) % 1_000_000_007;
            sumInc = (sumInc + addInc) % 1_000_000_007;
            result = (result + sumInc) % 1_000_000_007;

            var addDec = (lenDec * nums[i]) % 1_000_000_007;
            sumDec = (sumDec + addDec) % 1_000_000_007;
            result = (result + sumDec) % 1_000_000_007;

            result = (result - nums[i]) % 1_000_000_007;
        }

        return (int)result;
    }
}