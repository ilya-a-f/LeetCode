public class Solution
{
    public double AverageWaitingTime(int[][] customers)
    {
        var finish = 0;
        var result = 0d;

//         trip time --> current trip time
// avg--> prev calculated avg
// cnt --> prev cnt of trips
// avg += (tripTime - avg) / (cnt + 1)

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