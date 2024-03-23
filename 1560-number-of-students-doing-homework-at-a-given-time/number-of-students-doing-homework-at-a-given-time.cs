public class Solution
{
    public int BusyStudent(int[] startTime, int[] endTime, int queryTime) => startTime
        .Zip(endTime)
        .Count(p => p.First <= queryTime && queryTime <= p.Second);
}