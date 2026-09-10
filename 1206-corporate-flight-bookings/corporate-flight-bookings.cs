public class Solution
{
    public int[] CorpFlightBookings(int[][] bookings, int n)
    {
        var flights = new int[n];

        foreach (var booking in bookings)
        {
            var first = booking[0];
            var last  = booking[1];
            var seats = booking[2];

            flights[first - 1] += seats;

            if (last < n)
                flights[last] -= seats;
        }

        for (var i = 1; i < n; i++)
            flights[i] += flights[i - 1];

        return flights;
    }
}