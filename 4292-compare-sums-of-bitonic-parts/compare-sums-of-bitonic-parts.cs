public class Solution
{
    public int CompareBitonicSums(int[] nums)
    {
        var difference = 0L;
        var peak = FindPeakIndex(nums);

        for (var i = 0; i < nums.Length; i++)
        {
            var slope = Math.Sign(peak - i);
            difference += slope * nums[i];
        }

        return difference switch
        {
            > 0 =>  0,
            < 0 =>  1,
              _ => -1,
        };
    }

    public static int FindPeakIndex(int[] nums)
    {
        var left = 1;
        var right = nums.Length - 2;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (nums[mid] > nums[mid + 1])
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left;
    }
}