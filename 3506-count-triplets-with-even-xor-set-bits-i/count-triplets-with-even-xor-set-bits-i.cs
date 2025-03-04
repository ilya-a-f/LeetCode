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
                if (int.IsEvenInteger(int.PopCount(num)))
                {
                    a_odd += odd;
                    a_even += even;
                }
                else
                {
                    a_even += odd;
                    a_odd += even;
                }
            }

            odd = a_odd;
            even = a_even;
        }

        return even;
    }
}