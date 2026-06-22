public class Solution
{
    public int CompareBitonicSums(int[] nums)
    {
        var peak = nums.PeakIndex();
        var ascSum = nums.AsSpan(0, peak).Sum();
        var dscSum = nums.AsSpan(peak + 1).Sum();

        return (ascSum - dscSum) switch
        {
            > 0 =>  0,
            < 0 =>  1,
              0 => -1,
        };
    }
}

public static class SpanExtensions
{
    public static int PeakIndex(this ReadOnlySpan<int> span)
    {
        var left = 0;
        var right = span.Length - 1;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (span[mid] < span[mid + 1])
                left = mid + 1;
            else
                right = mid;
        }

        return left;
    }

    public static long Sum(this ReadOnlySpan<int> span)
    {
        var sum = 0L;

        foreach (var val in span)
            sum += val;

        return sum;
    }
}