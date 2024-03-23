public class Solution
{
    public int BusyStudent(int[] startTime, int[] endTime, int queryTime) => startTime
        .Zip(endTime, (a, b) => (Start: a, End: b))
        .Count(p => p.Start <= queryTime && queryTime <= p.End);
}