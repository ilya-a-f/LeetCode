public class Solution
{
    public int NumPairsDivisibleBy60(int[] time, int target = 60)
    {
        var result = 0;

        Span<int> freq = stackalloc int[target];

        foreach (var duration in time)
        {
            var t = duration % target;
            result += freq[(target - t) % target];
            freq[t] += 1;
        }

        return result;
    }
}