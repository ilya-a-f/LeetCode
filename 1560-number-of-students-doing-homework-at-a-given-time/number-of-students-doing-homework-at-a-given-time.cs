public class Solution
{
    public int BusyStudent(int[] startTime, int[] endTime, int queryTime) =>
        Enumerable.Range(0, startTime.Length)
            .Count(i => startTime[i] <= queryTime && queryTime <= endTime[i]);
}