public class Solution
{
    public int CompareBitonicSums(int[] nums)
    {
        var n = nums.Length;
        var peak = FindPeakIndex(nums);
        var (sumInc, sumDec) = (0L, 0L);

        for (var i = 0; i <= peak; i++)
            sumInc += nums[i];

        for (var i = peak; i < n; i++)
            sumDec += nums[i];

        return (sumInc - sumDec) switch
        {
            > 0 =>  0,
            < 0 =>  1,
              _ => -1,
        };
    }

    public static int FindPeakIndex(int[] nums)
    {
        var left = 0;
        var right = nums.Length;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (mid + 1 == nums.Length || nums[mid] > nums[mid + 1])
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left;
    }
}