public class Solution
{
    public int FindMinDifference(IList<string> timePoints)
    {
        var result = int.MaxValue;
        var sorted = timePoints
            .Select(time => int.Parse(time[0..2]) * 60 + int.Parse(time[3..5]))
            .Order()
            .ToList();

        var prev = - (24 * 60 - sorted[^1]);

        foreach (var time in sorted)
        {
            result = Math.Min(result, time - prev);
            prev = time;
        }

        return result;
    }
}