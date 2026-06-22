public class Solution
{
    public int CompareBitonicSums(int[] nums)
    {
        var peak = nums.PeakIndex();
        var ascendingSum = nums.AsSpan(0, peak + 1).Sum();
        var descendingSum = nums.AsSpan(peak).Sum();

        return (ascendingSum - descendingSum) switch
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