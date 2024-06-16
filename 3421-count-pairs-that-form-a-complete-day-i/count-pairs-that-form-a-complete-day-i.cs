public class Solution
{
    public int CountCompleteDayPairs(int[] hours)
    {
        var result = 0;

        Span<int> dict = stackalloc int[24];

        foreach (var hour in hours)
        {
            var h = hour % 24;
            result += dict[(24 - h) % 24];
            dict[h] += 1;
        }

        return result;
    }
}