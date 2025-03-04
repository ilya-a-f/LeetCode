public class Solution
{
    public int TripletCount(params int[][] arrs)
    {
        var res = new int[2];
        res[0] = 1;

        foreach (var arr in arrs)
        {
            int odd = 0, evn = 0;

            foreach (var num in arr)
            {
                if (int.IsEvenInteger(int.PopCount(num)))
                {
                    odd += res[1];
                    evn += res[0];
                }

                if (int.IsOddInteger(int.PopCount(num)))
                {
                    evn += res[1];
                    odd += res[0];
                }
            }

            (res[0], res[1]) = (evn, odd);
        }

        return res[0];
    }
}