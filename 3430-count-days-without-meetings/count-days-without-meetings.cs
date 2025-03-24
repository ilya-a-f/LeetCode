public class Solution
{
    public int CountDays(int days, int[][] meetings)
    {
        var last = 0;
        var result = 0;
        Array.Sort(meetings, (a, b) => (a[0], b[1]).CompareTo((b[0], b[1])));

        foreach (var meeting in meetings)        
        {
            var start = meeting[0];
            var end = meeting[1];
            result += Math.Max(0, start - last - 1);            
            last = Math.Max(last, end);
        }

        result += Math.Max(0, days - last);
        return result;
    }
}