public class Solution
{
    public int FindMinDifference(IList<string> timePoints)
    {
        var result = int.MaxValue;
        var sorted = timePoints.Select(Minutes).Order().ToList();
        var prev = sorted[^1] - 24 * 60;

        foreach (var time in sorted)
        {
            result = Math.Min(result, time - prev);
            prev = time;
        }

        return result;

        int Minutes(string t)
        {
            var s = t.AsSpan();
            return int.Parse(s[0..2]) * 60 + int.Parse(s[3..5]);
        }
    }
}