public class Solution
{
    public int SecondsBetweenTimes(string startTime, string endTime)
    {
        var end = TimeOnly.ParseExact(endTime, "HH:mm:ss");
        var start = TimeOnly.ParseExact(startTime, "HH:mm:ss");
        return (int)(end - start).TotalSeconds;
    }
}