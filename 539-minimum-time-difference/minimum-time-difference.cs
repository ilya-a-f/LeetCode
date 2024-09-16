public class Solution
{
    public int FindMinDifference(IList<string> timePoints)
    {
        var result = int.MaxValue;
        var sorted = timePoints.Order().ToList();
        var prev = - (24 * 60 - Minutes(sorted[^1]));

        foreach (var time in sorted)
        {
            var minutes = Minutes(time);
            result = Math.Min(result, minutes - prev);            
            prev = minutes;
        }

        return result;

        int Minutes(string time) => int.Parse(time[0..2]) * 60 + int.Parse(time[3..5]);
    }
}