public class Solution
{
    public int FindMinDifference(IList<string> timePoints)
    {
        var sorted = timePoints.Select(Minutes).Order().ToList();
        var before = sorted[^1] - 24 * 60;
        var result = int.MaxValue;

        foreach (var now in sorted)
        {
            result = Math.Min(result, now - before);
            before = now;
        }

        return result;

        int Minutes(string t) =>
            + (t[0] - '0') * 600
            + (t[1] - '0') * 60
            + (t[3] - '0') * 10
            + (t[4] - '0');
    }
}