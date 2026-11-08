public class Solution
{
    public double AverageWaitingTime(int[][] customers)
    {
        double finish = 0;
        double totalWaiting = 0;

        foreach (var customer in customers)
        {
            var (arrival, time) = (customer[0], customer[1]);
            finish = Math.Max(finish, arrival) + time;
            totalWaiting += finish - arrival;
        }

        return totalWaiting / customers.Length;
    }
}