public class Solution
{
    public int BusyStudent(int[] startTime, int[] endTime, int queryTime) => startTime
        .Zip(endTime, (s, e) => (Start: s, End: e))
        .Count(p => p.Start <= queryTime && queryTime <= p.End);
}