public class Solution
{
    public int CountDays(int days, int[][] meetings)
    {
        var result = 0;
        var prevEnd = 0;
        Array.Sort(meetings, (a, b) => a[0] - b[0]);

        foreach (var meeting in meetings)
        {
            if (meeting is not [var start, var end])
                return int.MinValue;
            
            result += Math.Max(0, start - prevEnd - 1);
            prevEnd = Math.Max(end, prevEnd);
        }

        result += Math.Max(0, days - prevEnd);
        return result;
    }
}