public class Solution
{
    public long CountCompleteDayPairs(int[] hours)
    {
        var result = 0L;

        Span<int> freq = stackalloc int[24];

        foreach (var hour in hours)
        {
            var h = hour % 24;
            result += freq[(24 - h) % 24];
            freq[h] += 1;
        }

        return result;
    }
}