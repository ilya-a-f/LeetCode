public class Solution
{
    public int MaxFreeTime(int eventTime, int k, int[] startTime, int[] endTime)
    {
        var result = 0;
        var rescheduled = 0;
        var n = startTime.Length;

        for (var i = 0; i < n; i++)
        {
            rescheduled += endTime[i];
            rescheduled -= startTime[i];

            if (i >= k)
            {
                rescheduled -= endTime[i - k];
                rescheduled += startTime[i - k];
            }

            var winStart = i - k >= 0 ? endTime[i - k] : 0;
            var winEnd = i + 1 < n ? startTime[i + 1] : eventTime;
            result = Math.Max(result, winEnd - winStart - rescheduled);
        }

        return result;
    }
}