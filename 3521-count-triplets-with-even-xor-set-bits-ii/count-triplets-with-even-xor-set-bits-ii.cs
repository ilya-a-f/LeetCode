public class Solution
{
    public long TripletCount(int[] a, int[] b, int[] c)
    {
        var resOdd = 0L;
        var resEven = 1L;

        foreach (var arr in new[] { a, b, c })
        {
            var odd = 0L;
            var even = 0L;

            foreach (var num in arr)
            {
                if (int.IsEvenInteger(int.PopCount(num)))
                {
                    odd += resOdd;
                    even += resEven;
                }
                else
                {
                    odd += resEven;
                    even += resOdd;
                }
            }

            (resOdd, resEven) = (odd, even);
        }

        return resEven;
    }
}