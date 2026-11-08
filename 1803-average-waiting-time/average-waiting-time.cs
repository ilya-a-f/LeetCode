public class Solution
{
    public double AverageWaitingTime(int[][] customers)
    {
        var curTime = 0;
        var totalTime = 0d;
        var n = customers.Length;

        foreach (var customer in customers)
        {
            var arrival = customer[0];
            var time = customer[1];

            var startTime = Math.Max(curTime, arrival);
            var endTime = startTime + time;
            totalTime += endTime - arrival;            
            curTime = endTime;
        }

        return totalTime / n;
    }
}