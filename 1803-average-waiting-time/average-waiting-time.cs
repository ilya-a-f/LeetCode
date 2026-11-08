public class Solution
{
    public double AverageWaitingTime(int[][] customers)
    {
        var finish = 0;
        var result = 0d;

        for (var i = 0; i < customers.Length; i++)
        {
            var arrival = customers[i][0];
            var time    = customers[i][1];
            finish = Math.Max(finish, arrival) + time;
            result += (finish - arrival - result) / (i + 1);
        }

        return result;
    }
}