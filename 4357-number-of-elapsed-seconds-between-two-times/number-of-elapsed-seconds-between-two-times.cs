public class Solution
{
    const string Format = "HH:mm:ss";

    public int SecondsBetweenTimes(string startTime, string endTime)
    {
        var end = TimeOnly.ParseExact(endTime, Format);
        var start = TimeOnly.ParseExact(startTime, Format);
        return (int)(end - start).TotalSeconds;
    }
}