public class Solution
{
    public int CountDays(int days, int[][] meetings)
    {
        var last = 0;
        var result = 0;
        Array.Sort(meetings, (a, b) => a[0] - b[0]);

        //Console.WriteLine(string.Join(",", meetings.Select(m => $"{m[0]}-{m[1]}")));

        foreach (var meeting in meetings)        
        {
            var start = meeting[0];
            var end = meeting[1];
            var len = Math.Max(0, start - last - 1);
            result += len;
            last = Math.Max(last, end);
        }

        return result + Math.Max(0, days - last);
    }
}