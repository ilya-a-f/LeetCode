public class Solution
{
    public int NumPairsDivisibleBy60(int[] time)
    {
        var result = 0;

        Span<int> freq = stackalloc int[60];

        foreach (var duration in time)
        {
            var t = duration % 60;
            result += freq[(60 - t) % 60];
            freq[t] += 1;
        }

        return result;
    }
}