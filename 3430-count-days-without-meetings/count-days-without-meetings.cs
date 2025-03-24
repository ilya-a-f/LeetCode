public class Solution
{
    public int CountDays(int days, int[][] meetings)
    {
        var last = 0;
        var result = 0;

        foreach (var (start, end) in meetings.Select(m => (m[0], m[1])).Order())
        {
            result += Math.Max(0, start - last - 1);
            last = Math.Max(last, end);
        }

        result += Math.Max(0, days - last);
        return result;
    }
}