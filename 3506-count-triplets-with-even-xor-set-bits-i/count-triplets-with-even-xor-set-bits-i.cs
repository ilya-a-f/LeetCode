public class Solution
{
    public int TripletCount(params int[][] arrs)
    {
        var resOdd = 0;
        var resEvn = 1;

        foreach (var arr in arrs)
        {
            int odd = 0, evn = 0;

            foreach (var num in arr)
            {
                if (int.IsEvenInteger(int.PopCount(num)))
                {
                    odd += resOdd;
                    evn += resEvn;
                }

                if (int.IsOddInteger(int.PopCount(num)))
                {
                    evn += resOdd;
                    odd += resEvn;
                }
            }

            (resEvn, resOdd) = (evn, odd);
        }

        return resEvn;
    }
}