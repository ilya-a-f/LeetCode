public class Solution
{
    public int TripletCount(params int[][] arrs)
    {
        var odd = 0;
        var even = 1;

        foreach (var arr in arrs)
        {
            var a_odd = 0;
            var a_even = 0;

            foreach (var num in arr)
            {
                if (int.PopCount(num) % 2 == 1)
                {
                    a_even += odd;
                    a_odd += even;
                }
                else
                {
                    a_odd += odd;
                    a_even += even;
                }
            }

            odd = a_odd;
            even = a_even;

            // (odd, even) = (odd * a_even + even * a_odd, odd * a_odd + even * a_even);
        }

        return even;
    }
}