public class Solution
{
    public double AverageWaitingTime(int[][] customers)
    {
        var finish = 0;
        var totalWaiting = 0L;

        foreach (var customer in customers)
        {
            var (arrival, time) = (customer[0], customer[1]);
            finish = Math.Max(finish, arrival) + time;
            totalWaiting += finish - arrival;
        }

        return 1d * totalWaiting / customers.Length;
    }
}