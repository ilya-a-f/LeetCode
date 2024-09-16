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

        int Minutes(string t) =>
            + (t[0] - '0') * 600
            + (t[1] - '0') * 60
            + (t[3] - '0') * 10
            + (t[4] - '0');
    }
}