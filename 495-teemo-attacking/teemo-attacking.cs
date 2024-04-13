public class Solution
{
    public int FindPoisonedDuration(int[] timeSeries, int duration)
    {
        var endTime = 0;

        return timeSeries.Sum(time => 
        {
            var sum = endTime < time ? duration : time + duration - endTime;
            endTime = time + duration;
            return sum;
        });
        /*
        var endTime = int.MinValue;

        return timeSeries.Sum(curTime => 
            endTime < curTime ? duration : -endTime + (endTime = (curTime + duration)));
            */
    }
}