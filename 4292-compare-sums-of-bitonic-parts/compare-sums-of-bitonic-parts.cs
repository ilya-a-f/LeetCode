public class Solution
{
    public int CompareBitonicSums(int[] nums)
    {
        var max = nums.Max();
        var peak = nums.IndexOf(max);
        var inc = nums.AsSpan(0, peak).Sum();
        var dec = nums.AsSpan(peak + 1).Sum();

        return (inc - dec) switch
        {
            > 0 =>  0,
            < 0 =>  1,
              0 => -1,
        };
    }
}

public static class SpanExtensions
{
    public static long Sum(this ReadOnlySpan<int> span)
    {
        var sum = 0L;

        foreach (var num in span)
            sum += num;

        return sum;
    }
}