public class Solution
{
    public int MaxFreeTime(int eventTime, int k, int[] startTime, int[] endTime)
    {
        var n = startTime.Length;
        var current = 0;
        var result = 0;

        for (var i = 0; i < n; i++)
        {
            var start = i - k >= 0 ? endTime[i - k] : 0;
            var end = i + 1 < n ? startTime[i + 1] : eventTime;
            current += endTime[i] - startTime[i];

            if (i - k >= 0)
            {
                current -= endTime[i - k] - startTime[i - k];
            }

            result = Math.Max(result, end - start - current);
        }

        return result;
    }
}